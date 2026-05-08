#!/usr/bin/env python3
"""
backup_auto_watch.py — Sao lưu TỰ ĐỘNG theo lịch + giám sát audit trail
=========================================================================
Cách hoạt động:
  • Backup định kỳ theo lịch (mặc định mỗi 1 giờ): chạy M1 SQL Dump
    → tạo file .sql SẠCH trước khi sự cố xảy ra, dùng cho Strategy B.
  • Đồng thời quét DBA_FGA_AUDIT_TRAIL mỗi 60s để phát hiện sự cố.
  • Khi phát hiện sự kiện audit → CHỈ CẢNH BÁO, không backup.
    (Backup SAU sự cố = dữ liệu đã bị sửa → không dùng restore được.)
  • Restore: admin chủ động chạy recover_from_audit.py

Chạy:
  python backup_auto_watch.py                     # backup mỗi 1 giờ
  python backup_auto_watch.py --interval 300      # backup mỗi 5 phút
  python backup_auto_watch.py --once              # chạy 1 lần (test)
  kill $(cat backup_watch.pid)                    # dừng watcher
"""

import os
import sys
import time
import signal
import argparse
import traceback
from pathlib import Path
from datetime import datetime

sys.path.insert(0, str(Path(__file__).parent))
from backup_common import (
    Logger, SCHEMA_OWNER, DEFAULT_PASSWORD,
    load_config, connect_oracle,
)
import backup_m1_sqldump as m1

PID_FILE = Path(__file__).parent / "backup_watch.pid"


# ═══════════════════════════════════════════════════════════════════════════════
# PHÁT HIỆN SỰ KIỆN TỪ AUDIT TRAIL
# ═══════════════════════════════════════════════════════════════════════════════

def find_new_events(conn, minutes_back: int, logger: Logger) -> list[dict]:
    """Đọc FGA audit trail trong N phút gần nhất."""
    events = []
    try:
        cur = conn.cursor()
        cur.execute("""
            SELECT
                DB_USER,
                POLICY_NAME,
                OBJECT_NAME,
                STATEMENT_TYPE,
                TO_CHAR(TIMESTAMP, 'YYYY-MM-DD HH24:MI:SS') AS TS
            FROM DBA_FGA_AUDIT_TRAIL
            WHERE OBJECT_SCHEMA = :schema
              AND TIMESTAMP >= SYSDATE - :mins/1440
            ORDER BY TIMESTAMP DESC
        """, schema=SCHEMA_OWNER, mins=minutes_back)

        for row in cur.fetchall():
            db_user, policy, obj, stmt, ts = row
            severity = "HIGH" if policy in (
                "AUDIT_INVALID_UPDATE_HSBA",
                "AUDIT_INVALID_DML_HSBA_DV",
            ) else "MEDIUM"
            events.append({
                "user":     db_user or "?",
                "policy":   policy or "?",
                "table":    obj or "?",
                "action":   stmt or "?",
                "time":     ts or "?",
                "severity": severity,
            })
        cur.close()
    except Exception as exc:
        logger.debug(f"FGA query lỗi: {exc}")
    return events


# ═══════════════════════════════════════════════════════════════════════════════
# BACKUP ĐỊNH KỲ — M1 SQL DUMP
# ═══════════════════════════════════════════════════════════════════════════════

def trigger_scheduled_backup(logger: Logger, args) -> bool:
    """
    Chạy M1 SQL Dump định kỳ để tạo bản backup SẠCH.
    File .sql này là nguồn dữ liệu cho Strategy B trong recover_from_audit.py.
    """
    logger.section("AUTO-BACKUP — Lịch định kỳ (SQL Dump M1)")
    argv = ["--user", args.user, "--password", args.password]
    try:
        code = m1.main(argv)
        ok = (code == 0)
        logger.info(f"Backup M1 {'THÀNH CÔNG' if ok else 'THẤT BẠI'}")
        return ok
    except Exception as exc:
        logger.error(f"Backup lỗi: {exc}")
        return False


# ═══════════════════════════════════════════════════════════════════════════════
# VÒNG LẶP CHÍNH
# ═══════════════════════════════════════════════════════════════════════════════

def watch_loop(args, logger: Logger):
    cfg, dsn = load_config(logger)

    last_backup_time    = datetime.min
    seen_event_ids: set = set()
    scan_count = 0

    logger.info("Watcher khởi động.")
    logger.info(f"Backup định kỳ mỗi: {args.interval}s")
    logger.info(f"Scan audit mỗi:     {args.scan_interval}s")
    logger.info(f"Cửa sổ audit:       {args.audit_window} phút gần nhất")

    while True:
        scan_count += 1
        now = datetime.now()
        logger.section(f"SCAN #{scan_count}  [{now.strftime('%H:%M:%S')}]")

        try:
            conn = connect_oracle(dsn, args.user, args.password, logger)

            # ── 1. Backup định kỳ (M1 SQL Dump) ──────────────────────────────
            elapsed = (now - last_backup_time).total_seconds()
            if elapsed >= args.interval:
                logger.info(f"Đã {elapsed:.0f}s từ lần backup trước → chạy backup")
                trigger_scheduled_backup(logger, args)
                last_backup_time = now

            # ── 2. Giám sát audit trail — CHỈ CẢNH BÁO ───────────────────────
            events     = find_new_events(conn, args.audit_window, logger)
            new_events = [e for e in events if e["time"] not in seen_event_ids]

            if new_events:
                high = [e for e in new_events if e["severity"] == "HIGH"]
                logger.warn(
                    f"Phát hiện {len(new_events)} sự kiện audit mới "
                    f"({len(high)} HIGH, {len(new_events)-len(high)} MEDIUM)"
                )
                for e in new_events[:5]:
                    logger.warn(
                        f"  [{e['severity']}] {e['time']}  "
                        f"user={e['user']}  {e['action']} on {e['table']}  "
                        f"policy={e['policy']}"
                    )
                logger.warn(
                    "→ Nếu cần phục hồi, admin chạy:\n"
                    "     python recover_from_audit.py --list-incidents\n"
                    "     python recover_from_audit.py"
                )
                seen_event_ids.update(e["time"] for e in new_events)
            else:
                logger.info("Audit trail: không có sự kiện mới.")

            conn.close()

        except Exception as exc:
            logger.error(f"Scan lỗi: {exc}")
            logger.error(traceback.format_exc())

        if args.once:
            logger.info("Chế độ --once: dừng sau 1 vòng.")
            break

        logger.info(f"Nghỉ {args.scan_interval}s đến lần scan tiếp theo…")
        time.sleep(args.scan_interval)


# ═══════════════════════════════════════════════════════════════════════════════
# MAIN
# ═══════════════════════════════════════════════════════════════════════════════

def main():
    parser = argparse.ArgumentParser(
        description="Auto Watch — Backup định kỳ M1 + giám sát audit trail"
    )
    parser.add_argument("--interval",      type=int, default=3600,
                        help="Backup định kỳ mỗi N giây (mặc định: 3600)")
    parser.add_argument("--scan-interval", type=int, default=60,
                        help="Quét audit trail mỗi N giây (mặc định: 60)")
    parser.add_argument("--audit-window",  type=int, default=10,
                        help="Quét N phút gần nhất trong audit trail (mặc định: 10)")
    parser.add_argument("--once",          action="store_true",
                        help="Chạy 1 lần rồi thoát (test)")
    parser.add_argument("--user",          default=SCHEMA_OWNER)
    parser.add_argument("--password",      default=DEFAULT_PASSWORD)
    args = parser.parse_args()

    project_dir = Path(__file__).resolve().parent.parent
    log_dir     = project_dir / "backup_logs"
    ts          = datetime.now().strftime("%Y%m%d_%H%M%S")
    log_file    = log_dir / f"auto_watch_{ts}.log"

    logger = Logger(log_file, label="AUTO-WATCH")
    logger.info(f"PID: {os.getpid()}")
    logger.info(f"Log: {log_file}")

    PID_FILE.write_text(str(os.getpid()))

    def _on_signal(sig, frame):
        logger.info(f"Nhận signal {sig} — dừng watcher.")
        PID_FILE.unlink(missing_ok=True)
        logger.close()
        sys.exit(0)

    signal.signal(signal.SIGINT, _on_signal)
    if hasattr(signal, "SIGTERM"):   # không có trên Windows
        signal.signal(signal.SIGTERM, _on_signal)

    try:
        watch_loop(args, logger)
    finally:
        PID_FILE.unlink(missing_ok=True)
        logger.close()


if __name__ == "__main__":
    main()
