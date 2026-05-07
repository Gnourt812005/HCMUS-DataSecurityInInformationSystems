#!/usr/bin/env python3
"""
recover_from_audit.py — Phục hồi dựa vào nhật ký kiểm toán
============================================================
Đáp ứng yêu cầu: "khôi phục dữ liệu dựa vào nhật ký kiểm toán
                  ở Yêu cầu 3 (sau khi có sự cố)"

Quy trình:
  1. Đọc DBA_FGA_AUDIT_TRAIL + DBA_AUDIT_TRAIL
  2. Tìm sự kiện nghi ngờ gần nhất (DELETE hàng loạt, UPDATE trái phép, v.v.)
  3. Xác định THỜI ĐIỂM SỰ CỐ (incident timestamp)
  4. Phục hồi về trạng thái TRƯỚC sự cố bằng 2 chiến lược:
       - Chiến lược A: Flashback Table (nếu trong undo_retention window)
                       → FLASHBACK TABLE ... AS OF TIMESTAMP (incident_time - N giây)
       - Chiến lược B: Restore từ file backup M1 (SQL Dump) được tạo TRƯỚC sự cố
  5. Ghi report chi tiết

Chạy:
  # Phục hồi tự động (tự tìm sự cố và phục hồi)
  python recover_from_audit.py

  # Xem danh sách sự cố trong audit trail (không phục hồi)
  python recover_from_audit.py --list-incidents

  # Phục hồi từ sự cố tại thời điểm cụ thể
  python recover_from_audit.py --incident-time "2026-05-07 14:30:00"

  # Chỉ dùng flashback (không dùng SQL backup)
  python recover_from_audit.py --strategy flashback

  # Chỉ dùng SQL backup restore
  python recover_from_audit.py --strategy sqldump
"""

import sys
import json
import argparse
import traceback
from pathlib import Path
from datetime import datetime

sys.path.insert(0, str(Path(__file__).parent))
from backup_common import (
    Logger, SCHEMA_OWNER, DEFAULT_PASSWORD, TABLES_ORDERED,
    load_config, connect_oracle, write_manifest,
)
import backup_m1_sqldump as m1

try:
    import oracledb
except ImportError:
    print("[ERROR] pip install oracledb")
    sys.exit(1)


# ═══════════════════════════════════════════════════════════════════════════════
# ĐỌC AUDIT TRAIL — TÌM SỰ CỐ
# ═══════════════════════════════════════════════════════════════════════════════

def list_incidents(conn, logger: Logger, hours_back: int = 24) -> list[dict]:
    """
    Lấy danh sách sự kiện đáng ngờ từ audit trail.
    Bao gồm cả FGA (Fine-Grained) và Standard audit.
    Sắp xếp theo thời gian MỚI NHẤT trước.
    """
    logger.section("ĐỌC NHẬT KÝ KIỂM TOÁN (AUDIT TRAIL)")
    incidents = []

    # ── 1. FGA Audit Trail ────────────────────────────────────────────────────
    # Team đã cấu hình FGA policies tại: bao.sql
    #   AUDIT_UPDATE_DON_THUOC        : UPDATE trên DON_THUOC
    #   AUDIT_VALID_UPDATE_HSBA       : UPDATE hợp lệ trên HSBA (bác sĩ đúng)
    #   AUDIT_INVALID_UPDATE_HSBA     : UPDATE TRÁI PHÉP trên HSBA
    #   AUDIT_INVALID_DML_HSBA_DV     : DML trái phép trên HSBA_DV
    try:
        cur = conn.cursor()
        cur.execute("""
            SELECT
                DB_USER,
                POLICY_NAME,
                OBJECT_SCHEMA,
                OBJECT_NAME,
                STATEMENT_TYPE,
                TO_CHAR(TIMESTAMP,'YYYY-MM-DD HH24:MI:SS') AS TS,
                SQL_TEXT
            FROM DBA_FGA_AUDIT_TRAIL
            WHERE OBJECT_SCHEMA = :schema
              AND TIMESTAMP >= SYSDATE - :hrs/24
            ORDER BY TIMESTAMP DESC
        """, schema=SCHEMA_OWNER, hrs=hours_back)

        for row in cur.fetchall():
            user, policy, schema, obj, stmt, ts, sql = row

            # Phân loại mức nghiêm trọng theo policy
            if policy in ("AUDIT_INVALID_UPDATE_HSBA", "AUDIT_INVALID_DML_HSBA_DV"):
                severity = "HIGH"
                reason   = "Thao tác TRÁI PHÉP"
            elif stmt == "DELETE":
                severity = "HIGH"
                reason   = "Xóa dữ liệu"
            else:
                severity = "MEDIUM"
                reason   = "Thao tác cần giám sát"

            incidents.append({
                "source":    "FGA",
                "user":      user or "?",
                "policy":    policy or "?",
                "schema":    schema or SCHEMA_OWNER,
                "table":     obj or "?",
                "action":    stmt or "?",
                "timestamp": ts or "?",
                "sql":       (sql or "")[:300],
                "severity":  severity,
                "reason":    reason,
            })
        cur.close()
        logger.info(f"FGA audit: {len(incidents)} sự kiện")
    except Exception as exc:
        logger.warn(f"Không đọc được DBA_FGA_AUDIT_TRAIL: {exc}")

    # ── 2. Standard Audit Trail — lỗi truy cập ───────────────────────────────
    std_count = 0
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
              AND TIMESTAMP >= SYSDATE - :hrs/24
              AND RETURNCODE != 0
            ORDER BY TIMESTAMP DESC
            FETCH FIRST 50 ROWS ONLY
        """, schema=SCHEMA_OWNER, hrs=hours_back)

        for row in cur.fetchall():
            user, action, ts, rc, obj = row
            incidents.append({
                "source":    "STANDARD",
                "user":      user or "?",
                "policy":    f"ORA-{rc}",
                "schema":    SCHEMA_OWNER,
                "table":     obj or "?",
                "action":    action or "?",
                "timestamp": ts or "?",
                "sql":       "",
                "severity":  "MEDIUM",
                "reason":    f"Thao tác thất bại (error {rc})",
            })
            std_count += 1
        cur.close()
        logger.info(f"Standard audit: {std_count} lỗi")
    except Exception as exc:
        logger.warn(f"Không đọc được DBA_AUDIT_TRAIL: {exc}")

    # Sắp xếp theo thời gian (mới nhất trước)
    incidents.sort(key=lambda x: x["timestamp"], reverse=True)
    logger.info(f"Tổng sự cố: {len(incidents)}")
    return incidents


def find_latest_critical_incident(incidents: list[dict]) -> dict | None:
    """Trả về sự cố HIGH severity mới nhất, hoặc None nếu không có."""
    for inc in incidents:   # đã sắp xếp mới nhất trước
        if inc["severity"] == "HIGH":
            return inc
    # Nếu không có HIGH, lấy MEDIUM đầu tiên
    for inc in incidents:
        if inc["severity"] == "MEDIUM":
            return inc
    return None


def print_incidents(incidents: list[dict], logger: Logger):
    """In bảng danh sách sự cố."""
    if not incidents:
        logger.info("Không có sự cố nào trong audit trail.")
        return

    logger.info(
        f"\n{'SEV':<8} {'THỜI GIAN':<22} {'USER':<20} "
        f"{'ACTION':<10} {'BẢNG':<15} POLICY/LÝ DO"
    )
    logger.info("─" * 100)
    for inc in incidents[:30]:
        sev_color = "\033[31m" if inc["severity"] == "HIGH" else "\033[33m"
        reset     = "\033[0m"
        logger.info(
            f"{sev_color}{inc['severity']:<8}{reset} "
            f"{inc['timestamp']:<22} {inc['user']:<20} "
            f"{inc['action']:<10} {inc['table']:<15} "
            f"{inc['policy']} — {inc['reason']}"
        )


# ═══════════════════════════════════════════════════════════════════════════════
# CHIẾN LƯỢC A: FLASHBACK TABLE
# ═══════════════════════════════════════════════════════════════════════════════

def recover_via_flashback(conn, incident_time: str, logger: Logger) -> bool:
    """
    Phục hồi bảng về thời điểm TRƯỚC sự cố bằng FLASHBACK TABLE ... AS OF TIMESTAMP.

    Oracle sẽ dùng Undo data để rewind các thay đổi.
    Giới hạn: chỉ hoạt động trong undo_retention window (thường 900s = 15 phút).
    """
    logger.section(f"CHIẾN LƯỢC A: FLASHBACK TABLE — trước {incident_time}")

    # Kiểm tra undo retention có đủ không
    recovery_ts = None
    try:
        cur = conn.cursor()
        # Thời điểm phục hồi = 10 giây trước sự cố
        cur.execute("""
            SELECT TO_CHAR(
                TO_TIMESTAMP(:ts,'YYYY-MM-DD HH24:MI:SS') - 10/86400,
                'YYYY-MM-DD HH24:MI:SS'
            ) FROM DUAL
        """, ts=incident_time)
        recovery_ts = cur.fetchone()[0]
        cur.close()
        logger.info(f"Phục hồi về thời điểm: {recovery_ts} (10s trước sự cố)")
    except Exception as exc:
        logger.error(f"Không tính được thời điểm phục hồi: {exc}")
        return False

    # Kiểm tra xem timestamp có trong undo window không
    try:
        cur = conn.cursor()
        cur.execute("""
            SELECT COUNT(*) FROM ADMIN_HOSPITAL.BENH_NHAN
            AS OF TIMESTAMP TO_TIMESTAMP(:ts, 'YYYY-MM-DD HH24:MI:SS')
        """, ts=recovery_ts)
        cur.fetchone()
        cur.close()
        logger.info("Undo data còn khả dụng cho thời điểm này.")
    except oracledb.DatabaseError as exc:
        if "ORA-01555" in str(exc) or "ORA-08180" in str(exc) or "ORA-08186" in str(exc):
            logger.error(
                f"Undo data không còn cho thời điểm {recovery_ts}.\n"
                f"  → Undo đã bị ghi đè (undo_retention quá ngắn hoặc sự cố quá cũ).\n"
                f"  → Chuyển sang Chiến lược B (SQL Dump restore)."
            )
            return False
        raise

    # FLASHBACK TABLE cho từng bảng (thứ tự ngược để tránh FK)
    errors = 0
    cur = conn.cursor()
    for table in reversed(TABLES_ORDERED):
        try:
            cur.execute(
                f"FLASHBACK TABLE {SCHEMA_OWNER}.{table} "
                f"TO TIMESTAMP TO_TIMESTAMP(:ts,'YYYY-MM-DD HH24:MI:SS')",
                ts=recovery_ts,
            )
            logger.info(f"  OK  FLASHBACK TABLE {SCHEMA_OWNER}.{table}")
        except oracledb.DatabaseError as exc:
            err = str(exc)
            if "ORA-08189" in err:
                logger.warn(f"  SKIP {table}: ROW MOVEMENT chưa bật — đang bật...")
                try:
                    cur.execute(f"ALTER TABLE {SCHEMA_OWNER}.{table} ENABLE ROW MOVEMENT")
                    cur.execute(
                        f"FLASHBACK TABLE {SCHEMA_OWNER}.{table} "
                        f"TO TIMESTAMP TO_TIMESTAMP(:ts,'YYYY-MM-DD HH24:MI:SS')",
                        ts=recovery_ts,
                    )
                    logger.info(f"  OK  FLASHBACK TABLE {SCHEMA_OWNER}.{table} (sau khi bật ROW MOVEMENT)")
                except Exception as exc2:
                    logger.error(f"  FAIL {table}: {exc2}")
                    errors += 1
            else:
                logger.error(f"  FAIL {table}: {err}")
                errors += 1

    if errors == 0:
        conn.commit()
        logger.info(f"Flashback thành công cho tất cả bảng về {recovery_ts}")
        return True
    else:
        conn.rollback()
        logger.error(f"{errors} bảng thất bại.")
        return False


# ═══════════════════════════════════════════════════════════════════════════════
# CHIẾN LƯỢC B: RESTORE TỪ SQL DUMP TRƯỚC SỰ CỐ
# ═══════════════════════════════════════════════════════════════════════════════

def find_backup_before_incident(backup_dir: Path, incident_time: str,
                                 logger: Logger) -> Path | None:
    """
    Tìm file backup SQL được tạo TRƯỚC thời điểm sự cố.
    """
    try:
        inc_dt = datetime.strptime(incident_time, "%Y-%m-%d %H:%M:%S")
    except ValueError:
        logger.error(f"Định dạng thời gian sai: {incident_time}")
        return None

    # Liệt kê tất cả backup theo manifest
    candidates = []
    for meta_file in sorted(backup_dir.glob("backup_*.json"), reverse=True):
        try:
            with open(meta_file, encoding="utf-8") as f:
                meta = json.load(f)
            ts_str = meta.get("timestamp", "")
            if not ts_str:
                continue
            backup_dt = datetime.fromisoformat(ts_str)
            if backup_dt < inc_dt:
                sql_file = Path(meta.get("backup_file", ""))
                if sql_file.exists():
                    candidates.append((backup_dt, sql_file, meta))
        except Exception:
            continue

    if not candidates:
        logger.error(f"Không tìm thấy backup nào trước {incident_time}")
        return None

    # Lấy backup gần nhất TRƯỚC sự cố
    candidates.sort(key=lambda x: x[0], reverse=True)
    best_dt, best_file, best_meta = candidates[0]
    logger.info(f"Backup phù hợp: {best_file.name}")
    logger.info(f"  Tạo lúc:  {best_dt.strftime('%Y-%m-%d %H:%M:%S')}")
    logger.info(f"  Trước sự cố: {incident_time}")
    logger.info(f"  Delta:    {(inc_dt - best_dt).total_seconds():.0f} giây trước")
    return best_file


def recover_via_sqldump(conn, incident_time: str, backup_dir: Path,
                         logger: Logger) -> bool:
    """
    Chiến lược B: tìm file SQL backup tạo trước sự cố → restore.
    """
    logger.section(f"CHIẾN LƯỢC B: SQL DUMP RESTORE — trước {incident_time}")

    sql_file = find_backup_before_incident(backup_dir, incident_time, logger)
    if not sql_file:
        logger.error("Không có backup phù hợp.")
        return False

    return m1.run_restore(conn, sql_file, logger)


# ═══════════════════════════════════════════════════════════════════════════════
# PHỤC HỒI CHÍNH
# ═══════════════════════════════════════════════════════════════════════════════

def run_recovery(conn, incident_time: str, strategy: str,
                  backup_dir: Path, logger: Logger) -> bool:
    """
    Thực hiện phục hồi theo chiến lược:
      auto     : thử Flashback trước, nếu fail thì dùng SQL Dump
      flashback: chỉ dùng Flashback
      sqldump  : chỉ dùng SQL Dump restore
    """
    logger.section(f"BẮT ĐẦU PHỤC HỒI")
    logger.info(f"Thời điểm sự cố: {incident_time}")
    logger.info(f"Chiến lược:      {strategy}")

    if strategy == "flashback":
        return recover_via_flashback(conn, incident_time, logger)

    if strategy == "sqldump":
        return recover_via_sqldump(conn, incident_time, backup_dir, logger)

    # auto: thử Flashback → fallback SQL Dump
    logger.info("Thử Chiến lược A (Flashback) trước…")
    ok = recover_via_flashback(conn, incident_time, logger)
    if ok:
        return True

    logger.warn("Flashback thất bại → thử Chiến lược B (SQL Dump)…")
    return recover_via_sqldump(conn, incident_time, backup_dir, logger)


# ═══════════════════════════════════════════════════════════════════════════════
# MAIN
# ═══════════════════════════════════════════════════════════════════════════════

def main():
    parser = argparse.ArgumentParser(
        description="Phục hồi dựa vào nhật ký kiểm toán (sau sự cố)"
    )
    parser.add_argument("--list-incidents", action="store_true",
                        help="Chỉ liệt kê sự cố, không phục hồi")
    parser.add_argument("--incident-time",  default=None,
                        metavar="TIMESTAMP",
                        help="Chỉ định thời điểm sự cố (vd: '2026-05-07 14:30:00'). "
                             "Mặc định: tự tìm sự cố mới nhất trong audit trail.")
    parser.add_argument("--strategy",
                        choices=["auto", "flashback", "sqldump"],
                        default="auto",
                        help="Chiến lược phục hồi (mặc định: auto)")
    parser.add_argument("--hours-back", type=int, default=24,
                        help="Nhìn lại N giờ trong audit trail (mặc định: 24)")
    parser.add_argument("--user",       default=SCHEMA_OWNER)
    parser.add_argument("--password",   default=DEFAULT_PASSWORD)
    args = parser.parse_args()

    project_dir = Path(__file__).resolve().parent.parent
    backup_dir  = project_dir / "backups" / "m1_sqldump"
    log_dir     = project_dir / "backup_logs"
    ts          = datetime.now().strftime("%Y%m%d_%H%M%S")
    log_file    = log_dir / f"recovery_{ts}.log"

    logger = Logger(log_file, label="RECOVERY")
    logger.info(f"Backup dir: {backup_dir}")
    exit_code = 0

    try:
        cfg, dsn = load_config(logger)
        conn     = connect_oracle(dsn, args.user, args.password, logger)

        # Đọc audit trail
        incidents = list_incidents(conn, logger, hours_back=args.hours_back)
        print_incidents(incidents, logger)

        # Chỉ liệt kê, không phục hồi
        if args.list_incidents:
            conn.close()
            return

        # Xác định thời điểm sự cố
        if args.incident_time:
            incident_time = args.incident_time
            logger.info(f"Sử dụng thời điểm sự cố chỉ định: {incident_time}")
        else:
            inc = find_latest_critical_incident(incidents)
            if not inc:
                logger.info("Không phát hiện sự cố nào trong audit trail.")
                logger.info("Không cần phục hồi.")
                conn.close()
                return
            incident_time = inc["timestamp"]
            logger.warn(
                f"\nSự cố được chọn để phục hồi:\n"
                f"  Thời điểm : {inc['timestamp']}\n"
                f"  User      : {inc['user']}\n"
                f"  Hành động : {inc['action']} trên {inc['table']}\n"
                f"  Policy    : {inc['policy']}\n"
                f"  Mức độ    : {inc['severity']}\n"
                f"  Lý do     : {inc['reason']}"
            )

        # Thực hiện phục hồi
        ok = run_recovery(conn, incident_time, args.strategy, backup_dir, logger)

        # Ghi report
        report = {
            "recovery_time":  datetime.now().isoformat(),
            "incident_time":  incident_time,
            "strategy":       args.strategy,
            "success":        ok,
            "incidents_found": len(incidents),
            "log_file":       str(log_file),
        }
        report_file = log_dir / f"recovery_report_{ts}.json"
        write_manifest(report_file, report)

        # Kiểm tra sau phục hồi
        if ok:
            logger.section("XÁC NHẬN SAU PHỤC HỒI")
            for table in TABLES_ORDERED:
                cur = conn.cursor()
                cur.execute(f"SELECT COUNT(*) FROM {SCHEMA_OWNER}.{table}")
                cnt = cur.fetchone()[0]
                cur.close()
                logger.info(f"  {table}: {cnt} dòng")

        conn.close()
        exit_code = 0 if ok else 1

    except Exception as exc:
        logger.error(f"Lỗi: {exc}")
        logger.error(traceback.format_exc())
        exit_code = 1
    finally:
        logger.section("KẾT THÚC PHỤC HỒI")
        logger.info(f"Trạng thái: {'THÀNH CÔNG' if exit_code == 0 else 'THẤT BẠI'}")
        logger.info(f"Log: {log_file}")
        logger.close()

    sys.exit(exit_code)


if __name__ == "__main__":
    main()
