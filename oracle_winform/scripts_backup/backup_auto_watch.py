#!/usr/bin/env python3
"""
backup_auto_watch.py — Sao lưu TỰ ĐỘNG theo lịch + giám sát audit trail
=========================================================================
Cách hoạt động:
  • Backup định kỳ theo lịch (mặc định mỗi 1 giờ): Chạy Data Pump (M2) 
    đảm bảo luôn có bản backup SẠCH trước khi sự cố có thể xảy ra.
  • Đồng thời quét DBA_FGA_AUDIT_TRAIL để phát hiện sự cố và ghi cảnh báo
  • Khi phát hiện sự kiện audit → KÍCH HOẠT BACKUP KHẨN CẤP:
    - Tạo ngay Flashback Restore Point (M4) chưa tới 1s để chốt chặn.
    - Chạy Data Pump (M2) để xuất file làm bằng chứng.
  • Restore: admin chủ động chạy sau khi xem xét audit log

Chạy:
  python backup_auto_watch.py                     # backup mỗi 1 giờ
  python backup_auto_watch.py --interval 1800     # backup mỗi 30 phút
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
from datetime import datetime, timedelta

sys.path.insert(0, str(Path(__file__).parent))
from backup_common import (
    Logger, SCHEMA_OWNER, DEFAULT_PASSWORD,
    load_config, connect_oracle, check_audit_anomalies,
    write_manifest,
)
import backup_m2_datapump as m2
import backup_m4_flashback as m4

PID_FILE = Path(__file__).parent / "backup_watch.pid"


# ═══════════════════════════════════════════════════════════════════════════════
# PHÁT HIỆN SỰ KIỆN CỤ THỂ TỪ AUDIT TRAIL
# ═══════════════════════════════════════════════════════════════════════════════

def find_critical_events(conn, minutes_back: int, logger: Logger) -> list[dict]:
    """
    Tìm các sự kiện nghiêm trọng trong audit trail:
      - DELETE nhiều bản ghi (có thể xóa dữ liệu hàng loạt)
      - UPDATE trái phép (sai POLICY của FGA)
      - DML trái phép trên HSBA_DV, HSBA

    Trả về list các event dict.
    """
    events = []

    # ── FGA Audit Trail ────────────────────────────────────────────────────────
    try:
        cur = conn.cursor()
        cur.execute("""
            SELECT
                DB_USER,
                POLICY_NAME,
                OBJECT_NAME,
                STATEMENT_TYPE,
                TO_CHAR(TIMESTAMP,'YYYY-MM-DD HH24:MI:SS') AS TS,
                SQL_TEXT
            FROM DBA_FGA_AUDIT_TRAIL
            WHERE OBJECT_SCHEMA = :schema
              AND TIMESTAMP >= SYSDATE - :mins/1440
            ORDER BY TIMESTAMP DESC
        """, schema=SCHEMA_OWNER, mins=minutes_back)

        for row in cur.fetchall():
            db_user, policy, obj, stmt, ts, sql = row
            severity = "MEDIUM"
            if stmt == "DELETE":
                severity = "HIGH"
            elif policy in ("AUDIT_INVALID_UPDATE_HSBA", "AUDIT_INVALID_DML_HSBA_DV"):
                severity = "HIGH"

            events.append({
                "source":   "FGA",
                "user":     db_user or "?",
                "policy":   policy or "?",
                "table":    obj or "?",
                "action":   stmt or "?",
                "time":     ts or "?",
                "sql":      (sql or "")[:200],
                "severity": severity,
            })
        cur.close()
    except Exception as exc:
        logger.debug(f"FGA query: {exc}")

    # ── Standard Audit Trail — thao tác thất bại ──────────────────────────────
    try:
        cur = conn.cursor()
        cur.execute("""
            SELECT
                USERNAME,
                ACTION_NAME,
                TO_CHAR(TIMESTAMP,'YYYY-MM-DD HH24:MI:SS') AS TS,
                RETURNCODE,
                OBJ_NAME
            FROM DBA_AUDIT_TRAIL
            WHERE OWNER = :schema
              AND TIMESTAMP >= SYSDATE - :mins/1440
              AND RETURNCODE != 0
            ORDER BY TIMESTAMP DESC
            FETCH FIRST 20 ROWS ONLY
        """, schema=SCHEMA_OWNER, mins=minutes_back)

        for row in cur.fetchall():
            user, action, ts, rc, obj = row
            events.append({
                "source":   "STANDARD",
                "user":     user or "?",
                "policy":   f"RETURNCODE={rc}",
                "table":    obj or "?",
                "action":   action or "?",
                "time":     ts or "?",
                "sql":      "",
                "severity": "MEDIUM",
            })
        cur.close()
    except Exception as exc:
        logger.debug(f"Standard audit query: {exc}")

    return events


def compute_risk(events: list[dict]) -> str:
    """HIGH nếu có DELETE hoặc policy bất hợp pháp, MEDIUM nếu có sự kiện khác."""
    if not events:
        return "LOW"
    if any(e["severity"] == "HIGH" for e in events):
        return "HIGH"
    return "MEDIUM"


# ═══════════════════════════════════════════════════════════════════════════════
# KÍCH HOẠT BACKUP TỰ ĐỘNG
# ═══════════════════════════════════════════════════════════════════════════════

def trigger_scheduled_backup(logger: Logger, args) -> bool:
    """
    Chạy định kỳ Data Pump (M2) để lưu bản sạch.
    """
    logger.section("AUTO-BACKUP — Lịch định kỳ (Data Pump M2)")

    argv = ["--skip-audit", "--user", args.user, "--password", args.password]

    try:
        code = m2.main(argv)
        ok = (code == 0)
        logger.info(f"Backup M2 {'THÀNH CÔNG' if ok else 'THẤT BẠI'}")
        return ok
    except Exception as exc:
        logger.error(f"Backup exception: {exc}")
        return False

def trigger_incident_backup(reason: str, logger: Logger, args) -> bool:
    """
    Khi phát hiện sự cố: Lập tức gọi M4 để chốt chặn thời gian, sau đó gọi M2.
    """
    logger.section(f"INCIDENT BACKUP — {reason}")
    argv = ["--skip-audit", "--user", args.user, "--password", args.password]

    try:
        logger.info("1. Đang tạo Flashback Restore Point (M4) khẩn cấp...")
        m4.main(argv)
        
        logger.info("2. Đang xuất Data Pump (M2) để lưu trữ...")
        code = m2.main(argv)
        
        ok = (code == 0)
        logger.info(f"Incident Backup (M4 + M2) {'THÀNH CÔNG' if ok else 'THẤT BẠI'}")
        return ok
    except Exception as exc:
        logger.error(f"Backup exception: {exc}")
        return False


# ═══════════════════════════════════════════════════════════════════════════════
# VÒNG LẶP CHÍNH
# ═══════════════════════════════════════════════════════════════════════════════

def watch_loop(args, logger: Logger):
    """
    Vòng lặp chính:
      1. Backup định kỳ theo lịch (bản sạch để restore về sau)
      2. Giám sát audit trail — kích hoạt M4 + M2 khẩn cấp khi phát hiện sự kiện
    """
    cfg, dsn = load_config(logger)

    last_backup_time    = datetime.min
    last_seen_event_ids: set = set()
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

            # ── 1. Backup định kỳ ─────────────────────────────────────────────
            elapsed = (now - last_backup_time).total_seconds()
            if elapsed >= args.interval:
                logger.info(f"Thực hiện backup định kỳ (đã {elapsed:.0f}s từ lần trước)")
                trigger_scheduled_backup(logger, args)
                last_backup_time = now

            # ── 2. Đọc audit trail — phản ứng khẩn cấp ────────────────────
            events     = find_critical_events(conn, args.audit_window, logger)
            new_events = [e for e in events if e["time"] not in last_seen_event_ids]

            if new_events:
                risk = compute_risk(new_events)
                logger.warn(
                    f"Phát hiện {len(new_events)} sự kiện mới trong audit trail "
                    f"(Risk: {risk})"
                )
                for e in new_events[:5]:
                    logger.warn(
                        f"  [{e['severity']}] {e['time']}  user={e['user']}  "
                        f"{e['action']} on {e['table']}  policy={e['policy']}"
                    )
                
                logger.warn("=> KÍCH HOẠT BACKUP KHẨN CẤP (M4 + M2)")
                trigger_incident_backup("Phát hiện sự cố từ Audit", logger, args)
                
                logger.warn(
                    "→ Nếu cần phục hồi, admin chạy:\n"
                    "     python recover_from_audit.py --list-incidents\n"
                    "     python recover_from_audit.py"
                )
                last_seen_event_ids.update(e["time"] for e in new_events)
            else:
                logger.info("Audit trail: không có sự kiện mới.")

            conn.close()

        except Exception as exc:
            logger.error(f"Scan error: {exc}")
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
        description="Auto Watch — Sao lưu tự động dựa trên audit trail"
    )
    parser.add_argument("--interval",      type=int, default=3600,
                        help="Backup định kỳ mỗi N giây (mặc định: 3600 = 1 giờ)")
    parser.add_argument("--scan-interval", type=int, default=60,
                        help="Quét audit trail mỗi N giây (mặc định: 60)")
    parser.add_argument("--audit-window",  type=int, default=10,
                        help="Quét N phút gần nhất trong audit trail (mặc định: 10)")
    parser.add_argument("--once", action="store_true",
                        help="Chạy 1 lần rồi thoát (test)")
    parser.add_argument("--user",     default=SCHEMA_OWNER)
    parser.add_argument("--password", default=DEFAULT_PASSWORD)
    args = parser.parse_args()

    project_dir = Path(__file__).resolve().parent.parent
    log_dir     = project_dir / "backup_logs"
    ts          = datetime.now().strftime("%Y%m%d_%H%M%S")
    log_file    = log_dir / f"auto_watch_{ts}.log"

    logger = Logger(log_file, label="AUTO-WATCH")
    logger.info(f"PID: {os.getpid()}")
    logger.info(f"Log: {log_file}")

    # Ghi PID file để dễ kill
    PID_FILE.write_text(str(os.getpid()))

    def _on_signal(sig, frame):
        logger.info(f"Nhận signal {sig} — dừng watcher.")
        PID_FILE.unlink(missing_ok=True)
        logger.close()
        sys.exit(0)

    signal.signal(signal.SIGINT,  _on_signal)
    signal.signal(signal.SIGTERM, _on_signal)

    try:
        watch_loop(args, logger)
    finally:
        PID_FILE.unlink(missing_ok=True)
        logger.close()


if __name__ == "__main__":
    main()
