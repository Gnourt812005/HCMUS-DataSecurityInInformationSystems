#!/usr/bin/env python3
"""
backup_m1_sqldump.py — Phương pháp 1: Logical SQL Dump
=======================================================
Cách hoạt động:
  • Export toàn bộ schema ADMIN_HOSPITAL ra file .sql (DDL + INSERT statements)
  • Tương đương lệnh `exp` của Oracle hoặc `pg_dump` của PostgreSQL
  • Kiểm tra toàn vẹn bằng cách so sánh row-count sau export
  • Khi có lỗi → restore tự động từ backup gần nhất
  • Tích hợp Oracle FGA Audit Trail để phát hiện bất thường trước khi backup

Ưu điểm : Không cần SYSDBA, file SQL đọc được, dễ chuyển sang môi trường khác
Nhược điểm: Chậm với DB lớn, không backup sequences/triggers/stored procs

Chạy:
  python backup_m1_sqldump.py
  python backup_m1_sqldump.py --restore
  python backup_m1_sqldump.py --dry-run
  python backup_m1_sqldump.py --user ADMIN_HOSPITAL --password Admin@123
"""

import sys
import time
import argparse
import traceback
from pathlib import Path
from datetime import datetime

# Import shared utilities
sys.path.insert(0, str(Path(__file__).parent))
from backup_common import (
    Logger, SCHEMA_OWNER, DEFAULT_PASSWORD, TABLES_ORDERED,
    load_config, connect_oracle, check_audit_anomalies,
    get_table_row_count, write_manifest, find_latest_backup,
)

try:
    import oracledb
except ImportError:
    print("[ERROR] pip install oracledb")
    sys.exit(1)

METHOD_NAME = "M1_SQLDump"


# ═══════════════════════════════════════════════════════════════════════════════
# EXPORT DDL
# ═══════════════════════════════════════════════════════════════════════════════

def _col_type(col) -> str:
    t = str(col.type_code)
    if "NUMBER"  in t: return f"NUMBER({col.precision},{col.scale or 0})" if col.precision else "NUMBER"
    if "NVARCHAR" in t: return f"NVARCHAR2({col.max_chars or 200})"
    if "VARCHAR"  in t: return f"VARCHAR2({col.display_size or 100})"
    if "DATE"     in t or "TIMESTAMP" in t: return "DATE"
    if "CLOB"     in t: return "CLOB"
    if "BLOB"     in t: return "BLOB"
    return "VARCHAR2(200)"


def export_ddl(conn, table: str, schema: str) -> str:
    """Thử DBMS_METADATA trước, fallback sang catalog nếu lỗi."""
    try:
        cur = conn.cursor()
        cur.execute(
            "SELECT DBMS_METADATA.GET_DDL('TABLE',:t,:s) FROM DUAL",
            t=table, s=schema,
        )
        row = cur.fetchone()
        cur.close()
        if row:
            return str(row[0]).strip() + "\n/\n"
    except Exception:
        pass

    # Fallback: xây DDL từ cursor description
    cur = conn.cursor()
    cur.execute(f"SELECT * FROM {schema}.{table} WHERE 1=0")
    cols = [
        f"    {c.name} {_col_type(c)}{'' if c.null_ok else ' NOT NULL'}"
        for c in cur.description
    ]
    cur.close()
    return f"CREATE TABLE {schema}.{table} (\n" + ",\n".join(cols) + "\n);\n"


# ═══════════════════════════════════════════════════════════════════════════════
# EXPORT DML (DATA)
# ═══════════════════════════════════════════════════════════════════════════════

def _sql_val(v) -> str:
    if v is None:
        return "NULL"
    if isinstance(v, str):
        return f"N'{v.replace(chr(39), chr(39)*2)}'"
    if isinstance(v, datetime):
        return f"TO_DATE('{v.strftime('%Y-%m-%d %H:%M:%S')}','YYYY-MM-DD HH24:MI:SS')"
    if hasattr(v, "read"):               # LOB
        content = v.read()
        if isinstance(content, bytes):
            content = content.decode("utf-8", errors="replace")
        return f"N'{content.replace(chr(39), chr(39)*2)}'"
    return str(v)


def export_data(conn, table: str, schema: str, logger: Logger) -> tuple[str, int]:
    """
    Xuất dữ liệu bảng thành INSERT statements.
    Trả về (sql_text, row_count).
    """
    cur = conn.cursor()
    cur.execute(f"SELECT * FROM {schema}.{table}")
    col_names = [d[0] for d in cur.description]
    lines = []
    count = 0

    while True:
        rows = cur.fetchmany(200)
        if not rows:
            break
        for row in rows:
            vals = ", ".join(_sql_val(v) for v in row)
            cols = ", ".join(col_names)
            lines.append(f"INSERT INTO {schema}.{table} ({cols}) VALUES ({vals});")
            count += 1

    cur.close()
    logger.debug(f"  {table}: {count} dòng")
    return "\n".join(lines), count


# ═══════════════════════════════════════════════════════════════════════════════
# BACKUP
# ═══════════════════════════════════════════════════════════════════════════════

def run_backup(conn, backup_dir: Path, logger: Logger, dry_run: bool = False) -> dict:
    """
    Export schema → file .sql + manifest .json.
    Trả về stats dict.
    """
    ts       = datetime.now().strftime("%Y%m%d_%H%M%S")
    sql_file = backup_dir / f"backup_{ts}.sql"
    meta_file = backup_dir / f"backup_{ts}.json"
    backup_dir.mkdir(parents=True, exist_ok=True)

    t0 = time.time()
    table_rows: dict[str, int] = {}

    # ── DDL ───────────────────────────────────────────────────────────────────
    logger.section("EXPORT DDL")
    ddl_parts = []
    for table in TABLES_ORDERED:
        logger.info(f"DDL → {SCHEMA_OWNER}.{table}")
        ddl_parts.append(f"-- TABLE: {table}\n{export_ddl(conn, table, SCHEMA_OWNER)}")

    # ── DML ───────────────────────────────────────────────────────────────────
    logger.section("EXPORT DML")
    dml_parts = []
    for table in TABLES_ORDERED:
        logger.info(f"Data → {SCHEMA_OWNER}.{table}")
        try:
            dml, cnt = export_data(conn, table, SCHEMA_OWNER, logger)
            table_rows[table] = cnt
            block = f"\n-- DATA: {table} ({cnt} rows)\n"
            if dml:
                block += f"DELETE FROM {SCHEMA_OWNER}.{table};\n{dml}"
            else:
                block += f"-- (bảng trống)"
            dml_parts.append(block)
        except Exception as exc:
            logger.warn(f"Bỏ qua {table}: {exc}")
            table_rows[table] = -1

    if dry_run:
        logger.warn("[DRY-RUN] Không ghi file.")
        return {"dry_run": True, "tables": table_rows}

    # ── Ghi file SQL ──────────────────────────────────────────────────────────
    header = (
        f"-- Oracle SQL Dump — Schema: {SCHEMA_OWNER}\n"
        f"-- Tạo lúc: {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}\n"
        f"-- Phương pháp: M1 Logical SQL Dump\n"
        f"-- ============================================================\n"
        f"SET DEFINE OFF;\n"
        f"ALTER SESSION SET NLS_DATE_FORMAT = 'YYYY-MM-DD HH24:MI:SS';\n"
    )
    with open(sql_file, "w", encoding="utf-8") as f:
        f.write(header)
        f.write("\n-- ===== DDL =====\n")
        f.write("\n".join(ddl_parts))
        f.write("\n\n-- ===== DML =====\n")
        f.write("\n".join(dml_parts))
        f.write("\n\nCOMMIT;\n")

    size_kb = sql_file.stat().st_size / 1024
    elapsed = round(time.time() - t0, 2)

    stats = {
        "method":      METHOD_NAME,
        "timestamp":   datetime.now().isoformat(),
        "backup_file": str(sql_file),
        "size_kb":     round(size_kb, 1),
        "elapsed_sec": elapsed,
        "tables":      table_rows,
        "total_rows":  sum(v for v in table_rows.values() if v >= 0),
    }
    write_manifest(meta_file, stats)

    logger.info(f"File SQL:   {sql_file}")
    logger.info(f"Manifest:   {meta_file}")
    logger.info(f"Kích thước: {size_kb:.1f} KB  |  Thời gian: {elapsed}s")
    return stats


# ═══════════════════════════════════════════════════════════════════════════════
# KIỂM TRA TOÀN VẸN
# ═══════════════════════════════════════════════════════════════════════════════

def verify_backup(conn, stats: dict, logger: Logger) -> bool:
    logger.section("KIỂM TRA TOÀN VẸN")
    all_ok = True

    for table, exported in stats.get("tables", {}).items():
        if exported < 0:
            logger.warn(f"  SKIP  {table} (lỗi khi export)")
            all_ok = False
            continue
        db_cnt = get_table_row_count(conn, table)
        ok = db_cnt == exported
        mark = "  OK  " if ok else "  FAIL"
        logger.log("INFO" if ok else "ERROR",
                   f"{mark} {table}: DB={db_cnt}, Exported={exported}")
        if not ok:
            all_ok = False

    if all_ok:
        logger.info("Backup hợp lệ — tất cả bảng khớp.")
    else:
        logger.error("Backup KHÔNG hợp lệ — phát hiện sai lệch.")
    return all_ok


# ═══════════════════════════════════════════════════════════════════════════════
# RESTORE
# ═══════════════════════════════════════════════════════════════════════════════

def run_restore(conn, sql_file: Path, logger: Logger) -> bool:
    """
    Thực thi file .sql để restore dữ liệu.
    Dùng SAVEPOINT để rollback toàn bộ nếu có lỗi.
    """
    logger.section(f"RESTORE từ {sql_file.name}")
    sql_text = sql_file.read_text(encoding="utf-8")

    # Tách statement theo dấu `;` cuối dòng (bỏ DDL khi restore — bảng đã tồn tại)
    stmts, buf = [], []
    for line in sql_text.splitlines():
        s = line.strip()
        if s.startswith("--") or s == "":
            continue
        if s.upper() in ("SET DEFINE OFF;", "COMMIT;"):
            continue
        buf.append(line)
        if s.endswith(";"):
            stmt = "\n".join(buf).rstrip(";").strip()
            if stmt:
                stmts.append(stmt)
            buf = []

    logger.info(f"{len(stmts)} câu lệnh SQL sẽ thực thi")

    cur = conn.cursor()
    cur.execute("SAVEPOINT m1_restore_start")

    # Xóa dữ liệu cũ theo thứ tự ngược (con trước cha)
    for table in reversed(TABLES_ORDERED):
        try:
            cur.execute(f"DELETE FROM {SCHEMA_OWNER}.{table}")
            logger.debug(f"  Đã xóa {SCHEMA_OWNER}.{table}")
        except Exception:
            pass

    ok_cnt = err_cnt = 0
    for i, stmt in enumerate(stmts, 1):
        upper = stmt.upper().lstrip()
        if upper.startswith("CREATE TABLE") or upper.startswith("ALTER SESSION"):
            continue
        try:
            cur.execute(stmt)
            ok_cnt += 1
        except oracledb.DatabaseError as exc:
            err_msg = str(exc)
            if "ORA-00001" in err_msg:   # duplicate key, bỏ qua
                logger.debug(f"  Duplicate [{i}]: {stmt[:60]}…")
            else:
                logger.error(f"  Lỗi [{i}]: {err_msg}")
                logger.error(f"  SQL: {stmt[:100]}…")
                err_cnt += 1

    if err_cnt == 0:
        conn.commit()
        logger.info(f"Restore thành công: {ok_cnt} câu lệnh.")
        return True
    else:
        logger.error(f"{err_cnt} lỗi → rollback.")
        cur.execute("ROLLBACK TO SAVEPOINT m1_restore_start")
        conn.rollback()
        return False


# ═══════════════════════════════════════════════════════════════════════════════
# MAIN
# ═══════════════════════════════════════════════════════════════════════════════

def main(argv=None):
    parser = argparse.ArgumentParser(description="M1: Oracle Logical SQL Dump Backup")
    parser.add_argument("--restore",  action="store_true", help="Restore từ backup mới nhất")
    parser.add_argument("--dry-run",  action="store_true", help="Chạy thử, không ghi file")
    parser.add_argument("--user",     default=SCHEMA_OWNER)
    parser.add_argument("--password", default=DEFAULT_PASSWORD)
    parser.add_argument("--skip-audit", action="store_true", help="Bỏ qua kiểm tra audit")
    args = parser.parse_args(argv)

    script_dir  = Path(__file__).resolve().parent
    project_dir = script_dir.parent
    backup_dir  = project_dir / "backups" / "m1_sqldump"
    log_dir     = project_dir / "backup_logs"
    ts          = datetime.now().strftime("%Y%m%d_%H%M%S")
    log_file    = log_dir / f"m1_sqldump_{ts}.log"

    logger = Logger(log_file, label="M1-SQLDump")
    logger.info(f"Backup dir: {backup_dir}")
    exit_code = 0

    try:
        cfg, dsn = load_config(logger)
        conn = connect_oracle(dsn, args.user, args.password, logger)

        # ── Kiểm tra audit trail trước khi làm gì ─────────────────────────────
        if not args.skip_audit:
            audit = check_audit_anomalies(conn, logger)
            if audit["risk_level"] == "HIGH":
                logger.warn("Mức rủi ro CAO — thực hiện backup ngay.")

        # ── RESTORE ───────────────────────────────────────────────────────────
        if args.restore:
            sql_file, meta = find_latest_backup(backup_dir, suffix=".sql")
            if not sql_file:
                logger.error("Không tìm thấy file backup.")
                exit_code = 1
            else:
                if meta:
                    logger.info(f"Restore từ backup ngày: {meta.get('timestamp','?')}")
                ok = run_restore(conn, sql_file, logger)
                exit_code = 0 if ok else 1

        # ── BACKUP ────────────────────────────────────────────────────────────
        else:
            stats = run_backup(conn, backup_dir, logger, dry_run=args.dry_run)

            if not args.dry_run:
                ok = verify_backup(conn, stats, logger)
                if not ok:
                    logger.section("AUTO-RESTORE (backup không hợp lệ)")
                    # Tìm backup trước đó (không phải file vừa tạo)
                    all_files = sorted(backup_dir.glob("backup_*.sql"), reverse=True)
                    prev = [f for f in all_files if str(f) != stats.get("backup_file")]
                    if prev:
                        run_restore(conn, prev[0], logger)
                    else:
                        logger.warn("Không có backup cũ để restore.")
                    exit_code = 1
                else:
                    logger.section("TỔNG KẾT")
                    logger.info(f"Tổng dòng:  {stats['total_rows']}")
                    logger.info(f"Kích thước: {stats['size_kb']} KB")
                    logger.info(f"Thời gian:  {stats['elapsed_sec']}s")

        conn.close()

    except Exception as exc:
        logger.error(f"Lỗi: {exc}")
        logger.error(traceback.format_exc())
        exit_code = 1
    finally:
        logger.section("KẾT THÚC M1")
        logger.info(f"Trạng thái: {'THÀNH CÔNG' if exit_code == 0 else 'THẤT BẠI'}")
        logger.info(f"Log: {log_file}")
        logger.close()

    return exit_code


if __name__ == "__main__":
    sys.exit(main())
