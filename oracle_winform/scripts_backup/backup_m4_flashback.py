#!/usr/bin/env python3
"""
backup_m4_flashback.py — Phương pháp 4: Oracle Flashback
=========================================================
Cách hoạt động:
  • Kiểm tra Oracle Flashback mode (LOG_MODE, FLASHBACK_ON từ V$DATABASE)
  • Tạo RESTORE POINT được đảm bảo (GUARANTEE FLASHBACK DATABASE)
  • Export snapshot "AS OF" qua SQL Query để lưu trạng thái theo thời điểm
  • Restore: FLASHBACK TABLE ... TO RESTORE POINT (không cần dừng DB)
  • Tích hợp Oracle FGA Audit Trail để phát hiện thao tác bất thường

Ưu điểm : Restore không cần dừng DB, granular đến từng bảng,
          hoạt động tốt với Oracle XE, không cần tool ngoài
Nhược điểm: Flashback Database cần ARCHIVELOG mode + đủ Undo/Flashback space,
            chỉ hoạt động trong undo_retention window (mặc định 15 phút)

Các chế độ Flashback:
  1. Flashback Query    : SELECT ... AS OF TIMESTAMP → đọc dữ liệu tại thời điểm T
  2. Flashback Table    : FLASHBACK TABLE ... TO TIMESTAMP → restore 1 bảng
  3. Flashback Database : FLASHBACK DATABASE TO RESTORE POINT → restore toàn DB

Chạy:
  python backup_m4_flashback.py
  python backup_m4_flashback.py --restore
  python backup_m4_flashback.py --list-points
  python backup_m4_flashback.py --query-as-of "2024-01-15 10:30:00"
"""

import sys
import time
import json
import argparse
import traceback
from pathlib import Path
from datetime import datetime, timedelta

sys.path.insert(0, str(Path(__file__).parent))
from backup_common import (
    Logger, SCHEMA_OWNER, DEFAULT_PASSWORD, TABLES_ORDERED,
    load_config, connect_oracle, check_audit_anomalies,
    get_table_row_count, write_manifest,
)

try:
    import oracledb
except ImportError:
    print("[ERROR] pip install oracledb")
    sys.exit(1)

METHOD_NAME  = "M4_Flashback"
RP_PREFIX    = "BACKUP_RP"       # Prefix tên restore point


# ═══════════════════════════════════════════════════════════════════════════════
# KIỂM TRA HỖ TRỢ FLASHBACK
# ═══════════════════════════════════════════════════════════════════════════════

def check_flashback_support(conn, logger: Logger) -> dict:
    """
    Kiểm tra các tính năng Flashback có sẵn trên instance hiện tại.
    Trả về dict mô tả capabilities.
    """
    logger.section("KIỂM TRA FLASHBACK CAPABILITIES")
    caps = {
        "log_mode":          "UNKNOWN",
        "flashback_on":      False,
        "flashback_db":      False,    # Flashback Database
        "flashback_table":   False,    # Flashback Table (cần ROW MOVEMENT)
        "flashback_query":   True,     # Luôn có nếu undo còn
        "undo_retention":    0,
        "fra_size_gb":       0,
        "fra_used_pct":      0,
    }

    # ── V$DATABASE ─────────────────────────────────────────────────────────────
    try:
        cur = conn.cursor()
        cur.execute("SELECT LOG_MODE, FLASHBACK_ON FROM V$DATABASE")
        row = cur.fetchone()
        cur.close()
        if row:
            caps["log_mode"]     = row[0]
            caps["flashback_on"] = row[1] == "YES"
            caps["flashback_db"] = caps["log_mode"] == "ARCHIVELOG" and caps["flashback_on"]
    except Exception as exc:
        logger.warn(f"Không đọc được V$DATABASE: {exc}")

    # ── UNDO RETENTION ────────────────────────────────────────────────────────
    try:
        cur = conn.cursor()
        cur.execute("SELECT VALUE FROM V$PARAMETER WHERE NAME='undo_retention'")
        row = cur.fetchone()
        cur.close()
        if row:
            caps["undo_retention"] = int(row[0])
    except Exception:
        pass

    # ── FAST RECOVERY AREA ────────────────────────────────────────────────────
    try:
        cur = conn.cursor()
        cur.execute("""
            SELECT SPACE_LIMIT/1073741824 AS SIZE_GB,
                   ROUND(SPACE_USED*100/NULLIF(SPACE_LIMIT,0),1) AS USED_PCT
            FROM V$RECOVERY_FILE_DEST
        """)
        row = cur.fetchone()
        cur.close()
        if row:
            caps["fra_size_gb"]  = round(row[0], 2)
            caps["fra_used_pct"] = row[1] or 0
    except Exception:
        pass

    caps["flashback_table"] = True   # Luôn có nếu bật ROW MOVEMENT

    # ── In kết quả ────────────────────────────────────────────────────────────
    logger.info(f"Log mode:         {caps['log_mode']}")
    logger.info(f"Flashback DB on:  {caps['flashback_on']}")
    logger.info(f"Flashback DB:     {'CÓ' if caps['flashback_db'] else 'KHÔNG'}")
    logger.info(f"Flashback Table:  {'CÓ' if caps['flashback_table'] else 'KHÔNG'}")
    logger.info(f"Flashback Query:  {'CÓ' if caps['flashback_query'] else 'KHÔNG'}")
    logger.info(f"Undo retention:   {caps['undo_retention']}s")
    if caps["fra_size_gb"] > 0:
        logger.info(f"FRA: {caps['fra_size_gb']} GB, đã dùng {caps['fra_used_pct']}%")

    if not caps["flashback_db"]:
        logger.warn(
            "Flashback Database KHÔNG khả dụng.\n"
            "  → Cần: ALTER DATABASE ARCHIVELOG + ALTER DATABASE FLASHBACK ON\n"
            "  → Script sẽ dùng Flashback Table + Flashback Query thay thế."
        )
    return caps


# ═══════════════════════════════════════════════════════════════════════════════
# BẬT ROW MOVEMENT CHO CÁC BẢNG
# ═══════════════════════════════════════════════════════════════════════════════

def enable_row_movement(conn, logger: Logger):
    """Bật ROW MOVEMENT — cần thiết cho FLASHBACK TABLE."""
    logger.section("BẬT ROW MOVEMENT")
    cur = conn.cursor()
    for table in TABLES_ORDERED:
        try:
            cur.execute(f"ALTER TABLE {SCHEMA_OWNER}.{table} ENABLE ROW MOVEMENT")
            logger.info(f"  OK  {SCHEMA_OWNER}.{table}")
        except oracledb.DatabaseError as exc:
            if "ORA-38012" in str(exc):
                logger.debug(f"  {table} đã có ROW MOVEMENT")
            else:
                logger.warn(f"  SKIP {table}: {exc}")
    conn.commit()
    cur.close()


# ═══════════════════════════════════════════════════════════════════════════════
# TẠO RESTORE POINT
# ═══════════════════════════════════════════════════════════════════════════════

def create_restore_point(conn, logger: Logger, guaranteed: bool = False) -> str:
    """
    Tạo restore point.
    guaranteed=True → GUARANTEE FLASHBACK DATABASE (cần Flashback DB bật)
    Trả về tên restore point.
    """
    ts   = datetime.now().strftime("%Y%m%d_%H%M%S")
    name = f"{RP_PREFIX}_{ts}"

    logger.section("TẠO RESTORE POINT")
    cur = conn.cursor()

    if guaranteed:
        try:
            cur.execute(f"CREATE RESTORE POINT {name} GUARANTEE FLASHBACK DATABASE")
            logger.info(f"Restore point (GUARANTEE): {name}")
        except oracledb.DatabaseError as exc:
            logger.warn(f"GUARANTEE FLASHBACK không dùng được: {exc}")
            logger.info("→ Tạo restore point thường.")
            guaranteed = False

    if not guaranteed:
        cur.execute(f"CREATE RESTORE POINT {name}")
        logger.info(f"Restore point: {name}")

    conn.commit()
    cur.close()
    return name


# ═══════════════════════════════════════════════════════════════════════════════
# EXPORT SNAPSHOT (AS OF QUERY)
# ═══════════════════════════════════════════════════════════════════════════════

def export_as_of_snapshot(conn, backup_dir: Path, ts_str: str,
                           logger: Logger) -> tuple[str, dict]:
    """
    Dùng SELECT ... AS OF TIMESTAMP để đọc dữ liệu tại thời điểm ts_str.
    Ghi ra file JSON (để demo tính năng Flashback Query).
    Trả về (file_path, row_counts).
    """
    logger.section(f"FLASHBACK QUERY — AS OF {ts_str}")
    snapshot = {}

    for table in TABLES_ORDERED:
        try:
            cur = conn.cursor()
            cur.execute(
                f"SELECT * FROM {SCHEMA_OWNER}.{table} "
                f"AS OF TIMESTAMP TO_TIMESTAMP(:ts,'YYYY-MM-DD HH24:MI:SS')",
                ts=ts_str,
            )
            rows = cur.fetchall()
            col_names = [d[0] for d in cur.description]
            cur.close()

            # Chuyển row thành list of dicts (không serialize LOB trực tiếp)
            records = []
            for row in rows:
                rec = {}
                for col, val in zip(col_names, row):
                    if hasattr(val, "read"):
                        val = val.read()
                        if isinstance(val, bytes):
                            val = val.decode("utf-8", errors="replace")
                    elif isinstance(val, datetime):
                        val = val.isoformat()
                    rec[col] = val
                records.append(rec)

            snapshot[table] = {"count": len(records), "rows": records}
            logger.info(f"  {table}: {len(records)} dòng AS OF {ts_str}")
        except oracledb.DatabaseError as exc:
            logger.warn(f"  {table}: {exc}")
            snapshot[table] = {"count": -1, "error": str(exc)}

    ts_file = datetime.now().strftime("%Y%m%d_%H%M%S")
    snap_file = backup_dir / f"snapshot_asof_{ts_file}.json"
    with open(snap_file, "w", encoding="utf-8") as f:
        json.dump(
            {"as_of": ts_str, "created": datetime.now().isoformat(), "tables": snapshot},
            f, indent=2, ensure_ascii=False, default=str,
        )
    logger.info(f"Snapshot file: {snap_file}")

    row_counts = {t: snapshot[t]["count"] for t in snapshot}
    return str(snap_file), row_counts


# ═══════════════════════════════════════════════════════════════════════════════
# BACKUP CHÍNH (Flashback)
# ═══════════════════════════════════════════════════════════════════════════════

def run_backup(conn, backup_dir: Path, logger: Logger, caps: dict) -> dict:
    """
    Backup bằng Flashback:
    1. Bật ROW MOVEMENT
    2. Tạo restore point
    3. Export AS OF snapshot (Flashback Query)
    4. Ghi manifest
    """
    backup_dir.mkdir(parents=True, exist_ok=True)
    ts        = datetime.now().strftime("%Y%m%d_%H%M%S")
    meta_file = backup_dir / f"backup_{ts}.json"
    t0 = time.time()

    # Bật ROW MOVEMENT để FLASHBACK TABLE hoạt động
    enable_row_movement(conn, logger)

    # Tạo restore point
    rp_name = create_restore_point(
        conn, logger,
        guaranteed=caps.get("flashback_db", False),
    )

    # Lấy SCN và timestamp của restore point
    rp_scn = None
    rp_time = None
    try:
        cur = conn.cursor()
        cur.execute("""
            SELECT SCN, TO_CHAR(TIME,'YYYY-MM-DD HH24:MI:SS') AS TS
            FROM V$RESTORE_POINT
            WHERE NAME = :name
        """, name=rp_name)
        row = cur.fetchone()
        cur.close()
        if row:
            rp_scn  = row[0]
            rp_time = row[1]
            logger.info(f"Restore point SCN: {rp_scn}  Time: {rp_time}")
    except Exception as exc:
        logger.warn(f"Không đọc được SCN: {exc}")

    # Lấy SYSDATE từ Oracle server (tránh lệch múi giờ với giờ Python local)
    # Trừ 5 giây để chắc chắn nằm trong undo retention window
    cur2 = conn.cursor()
    cur2.execute("SELECT TO_CHAR(SYSDATE - 5/86400,'YYYY-MM-DD HH24:MI:SS') FROM DUAL")
    as_of_ts = cur2.fetchone()[0]
    cur2.close()
    snap_file, row_counts = export_as_of_snapshot(conn, backup_dir, as_of_ts, logger)

    elapsed = round(time.time() - t0, 2)

    stats = {
        "method":           METHOD_NAME,
        "timestamp":        datetime.now().isoformat(),
        "restore_point":    rp_name,
        "restore_point_scn": rp_scn,
        "restore_point_time": rp_time,
        "as_of_timestamp":  as_of_ts,
        "snapshot_file":    snap_file,
        "row_counts":       row_counts,
        "elapsed_sec":      elapsed,
        "flashback_db":     caps.get("flashback_db", False),
    }
    write_manifest(meta_file, stats)
    logger.info(f"Manifest: {meta_file}")
    logger.info(f"Elapsed: {elapsed}s")
    return stats


# ═══════════════════════════════════════════════════════════════════════════════
# RESTORE
# ═══════════════════════════════════════════════════════════════════════════════

def run_restore(conn, meta: dict, logger: Logger) -> bool:
    """
    Restore từ restore point bằng FLASHBACK TABLE.
    Cách này không cần dừng database.
    """
    rp_name = meta.get("restore_point")
    if not rp_name:
        logger.error("Manifest không có restore_point.")
        return False

    logger.section(f"FLASHBACK TABLE → {rp_name}")
    logger.info(f"Restore point: {rp_name}  ({meta.get('restore_point_time','?')})")

    # Kiểm tra restore point vẫn còn tồn tại
    try:
        cur = conn.cursor()
        cur.execute("SELECT COUNT(*) FROM V$RESTORE_POINT WHERE NAME=:n", n=rp_name)
        if cur.fetchone()[0] == 0:
            logger.error(f"Restore point '{rp_name}' không còn tồn tại trong V$RESTORE_POINT.")
            logger.info("Sử dụng snapshot JSON để restore thủ công.")
            cur.close()
            return _restore_from_snapshot(conn, meta, logger)
        cur.close()
    except Exception as exc:
        logger.warn(f"Không kiểm tra được restore point: {exc}")

    # FLASHBACK TABLE ... TO RESTORE POINT
    errors = 0
    cur = conn.cursor()
    # Thứ tự ngược để tránh FK violation (con trước cha)
    for table in reversed(TABLES_ORDERED):
        try:
            cur.execute(
                f"FLASHBACK TABLE {SCHEMA_OWNER}.{table} "
                f"TO RESTORE POINT {rp_name}"
            )
            logger.info(f"  OK  FLASHBACK TABLE {SCHEMA_OWNER}.{table}")
        except oracledb.DatabaseError as exc:
            logger.error(f"  FAIL {table}: {exc}")
            errors += 1

    conn.commit()
    cur.close()

    if errors == 0:
        logger.info("Flashback Table hoàn thành cho tất cả bảng.")
        return True
    else:
        logger.warn(f"{errors} bảng flashback thất bại → thử restore từ snapshot JSON…")
        return _restore_from_snapshot(conn, meta, logger)


def _restore_from_snapshot(conn, meta: dict, logger: Logger) -> bool:
    """
    Restore từ file snapshot JSON (AS OF export) khi FLASHBACK TABLE không dùng được.
    """
    snap_file = meta.get("snapshot_file")
    if not snap_file or not Path(snap_file).exists():
        logger.error(f"Snapshot file không tồn tại: {snap_file}")
        return False

    logger.info(f"Restore từ snapshot: {snap_file}")
    with open(snap_file, encoding="utf-8") as f:
        data = json.load(f)

    cur = conn.cursor()
    cur.execute("SAVEPOINT fb_restore_start")

    # Xóa dữ liệu cũ theo thứ tự ngược
    for table in reversed(TABLES_ORDERED):
        try:
            cur.execute(f"DELETE FROM {SCHEMA_OWNER}.{table}")
        except Exception:
            pass

    total_inserted = 0
    errors = 0

    for table in TABLES_ORDERED:
        table_data = data.get("tables", {}).get(table, {})
        rows = table_data.get("rows", [])
        if not rows:
            logger.info(f"  {table}: 0 dòng (bỏ qua)")
            continue

        col_names = list(rows[0].keys())
        placeholders = ", ".join(f":{i+1}" for i in range(len(col_names)))
        cols_str = ", ".join(col_names)
        insert_sql = (
            f"INSERT INTO {SCHEMA_OWNER}.{table} ({cols_str}) "
            f"VALUES ({placeholders})"
        )

        batch = [[row.get(c) for c in col_names] for row in rows]
        try:
            cur.executemany(insert_sql, batch)
            total_inserted += len(batch)
            logger.info(f"  {table}: {len(batch)} dòng inserted")
        except Exception as exc:
            logger.error(f"  {table}: {exc}")
            errors += 1

    if errors == 0:
        conn.commit()
        logger.info(f"Restore từ snapshot thành công: {total_inserted} dòng.")
        return True
    else:
        cur.execute("ROLLBACK TO SAVEPOINT fb_restore_start")
        conn.rollback()
        logger.error("Rollback — restore thất bại.")
        return False


# ═══════════════════════════════════════════════════════════════════════════════
# LIST RESTORE POINTS
# ═══════════════════════════════════════════════════════════════════════════════

def list_restore_points(conn, logger: Logger):
    logger.section("RESTORE POINTS (V$RESTORE_POINT)")
    try:
        cur = conn.cursor()
        cur.execute("""
            SELECT NAME,
                   SCN,
                   TO_CHAR(TIME,'YYYY-MM-DD HH24:MI:SS') AS CREATED,
                   GUARANTEE_FLASHBACK_DATABASE,
                   PRESERVED
            FROM V$RESTORE_POINT
            ORDER BY TIME DESC
        """)
        rows = cur.fetchall()
        cur.close()

        if not rows:
            logger.info("Chưa có restore point nào.")
            return

        logger.info(f"{'TÊN':<30} {'SCN':<12} {'TẠO LÚC':<22} {'GUARANTEE':<10} PRESERVED")
        logger.info("-" * 90)
        for r in rows:
            logger.info(f"{r[0]:<30} {r[1]:<12} {r[2] or '?':<22} {r[3] or '?':<10} {r[4] or '?'}")
    except Exception as exc:
        logger.warn(f"Không đọc được V$RESTORE_POINT: {exc}")


# ═══════════════════════════════════════════════════════════════════════════════
# MAIN
# ═══════════════════════════════════════════════════════════════════════════════

def main(argv=None):
    parser = argparse.ArgumentParser(description="M4: Oracle Flashback Backup")
    parser.add_argument("--restore",      action="store_true")
    parser.add_argument("--list-points",  action="store_true", help="Liệt kê restore points")
    parser.add_argument("--query-as-of",  default=None,
                        metavar="TIMESTAMP",
                        help="Export snapshot AS OF timestamp (vd: '2024-01-15 10:30:00')")
    parser.add_argument("--user",         default=SCHEMA_OWNER)
    parser.add_argument("--password",     default=DEFAULT_PASSWORD)
    parser.add_argument("--skip-audit",   action="store_true")
    args = parser.parse_args(argv)

    script_dir  = Path(__file__).resolve().parent
    project_dir = script_dir.parent
    backup_dir  = project_dir / "backups" / "m4_flashback"
    log_dir     = project_dir / "backup_logs"
    ts          = datetime.now().strftime("%Y%m%d_%H%M%S")
    log_file    = log_dir / f"m4_flashback_{ts}.log"

    logger = Logger(log_file, label="M4-Flashback")
    backup_dir.mkdir(parents=True, exist_ok=True)
    exit_code = 0

    try:
        cfg, dsn = load_config(logger)
        conn = connect_oracle(dsn, args.user, args.password, logger)

        caps = check_flashback_support(conn, logger)

        if not args.skip_audit:
            audit = check_audit_anomalies(conn, logger)
            if audit["risk_level"] == "HIGH":
                logger.warn("Rủi ro CAO — backup ngay.")

        if args.list_points:
            list_restore_points(conn, logger)

        elif args.query_as_of:
            snap_file, counts = export_as_of_snapshot(
                conn, backup_dir, args.query_as_of, logger
            )
            logger.info(f"Snapshot: {snap_file}")
            for t, c in counts.items():
                logger.info(f"  {t}: {c}")

        elif args.restore:
            manifests = sorted(backup_dir.glob("backup_*.json"), reverse=True)
            if not manifests:
                logger.error("Không tìm thấy manifest backup.")
                exit_code = 1
            else:
                with open(manifests[0]) as f:
                    meta = json.load(f)
                logger.info(f"Restore point: {meta.get('restore_point','?')}")
                ok = run_restore(conn, meta, logger)
                exit_code = 0 if ok else 1

        else:
            stats = run_backup(conn, backup_dir, logger, caps)
            logger.section("TỔNG KẾT M4")
            logger.info(f"Restore point:    {stats['restore_point']}")
            logger.info(f"Flashback DB:     {'Có' if stats['flashback_db'] else 'Không (dùng FLASHBACK TABLE)'}")
            logger.info(f"Snapshot file:    {stats['snapshot_file']}")
            logger.info(f"Elapsed:          {stats['elapsed_sec']}s")

        conn.close()

    except Exception as exc:
        logger.error(f"Lỗi: {exc}")
        logger.error(traceback.format_exc())
        exit_code = 1
    finally:
        logger.section("KẾT THÚC M4")
        logger.info(f"Trạng thái: {'THÀNH CÔNG' if exit_code == 0 else 'THẤT BẠI'}")
        logger.info(f"Log: {log_file}")
        logger.close()

    return exit_code


if __name__ == "__main__":
    sys.exit(main())
