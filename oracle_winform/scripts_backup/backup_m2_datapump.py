#!/usr/bin/env python3
"""
backup_m2_datapump.py — Phương pháp 2: Oracle Data Pump (expdp / impdp)
========================================================================
Cách hoạt động:
  • Tạo DIRECTORY object trong Oracle trỏ đến thư mục backup trên server
  • Chạy `expdp` CLI (qua docker exec với Docker) → file .dmp (binary)
  • Restore bằng `impdp` CLI (synchronous, không cần polling)
  • Tích hợp Oracle FGA Audit Trail để phát hiện bất thường

Ưu điểm : Nhanh hơn SQL dump, file nhị phân nhỏ hơn, chuẩn Oracle
Nhược điểm: File .dmp nằm trên Oracle SERVER filesystem (không phải client),
            cần quyền DBA để tạo DIRECTORY, khó đọc trực tiếp

Lưu ý Oracle XE / Docker:
  • Với Oracle trong Docker, thư mục backup sẽ nằm TRONG container
  • Script sẽ mount path hoặc hướng dẫn copy ra ngoài

Chạy:
  python backup_m2_datapump.py
  python backup_m2_datapump.py --restore
  python backup_m2_datapump.py --list
"""

import sys
import time
import argparse
import traceback
import subprocess
from pathlib import Path
from datetime import datetime

sys.path.insert(0, str(Path(__file__).parent))
from backup_common import (
    Logger, SCHEMA_OWNER, DEFAULT_PASSWORD,
    load_config, connect_oracle, check_audit_anomalies,
    write_manifest, find_oracle_docker_container,
)

try:
    import oracledb
except ImportError:
    print("[ERROR] pip install oracledb")
    sys.exit(1)

METHOD_NAME   = "M2_DataPump"
DIR_OBJ_NAME  = "BACKUP_DIR"          # Tên Oracle DIRECTORY object
DUMP_PREFIX   = "dp_backup"           # Prefix tên file .dmp
LOG_PREFIX    = "dp_log"              # Prefix tên file log của datapump


# ═══════════════════════════════════════════════════════════════════════════════
# QUẢN LÝ ORACLE DIRECTORY OBJECT
# ═══════════════════════════════════════════════════════════════════════════════

def ensure_oracle_directory(conn, dir_name: str, local_path: Path,
                             logger: Logger, docker_container: str | None = None) -> str:
    """
    Tạo hoặc cập nhật DIRECTORY object trong Oracle.
    Trả về đường dẫn thực tế Oracle sẽ dùng.

    Oracle Data Pump viết file trên SERVER filesystem.
    - Local Oracle:  local_path chính là đường dẫn server
    - Docker Oracle: cần path TRONG container (thường /opt/oracle/backup)
    """
    if docker_container:
        # Đường dẫn trong container
        oracle_path = "/opt/oracle/backup"
        logger.info(f"Docker mode: tạo thư mục {oracle_path} trong container {docker_container}")
        subprocess.run(
            ["docker", "exec", docker_container, "mkdir", "-p", oracle_path],
            capture_output=True,
        )
    else:
        oracle_path = str(local_path.resolve())
        local_path.mkdir(parents=True, exist_ok=True)

    cur = conn.cursor()
    try:
        # Xóa directory cũ nếu tồn tại
        cur.execute(f"DROP DIRECTORY {dir_name}")
    except Exception:
        pass

    cur.execute(f"CREATE OR REPLACE DIRECTORY {dir_name} AS '{oracle_path}'")
    try:
        # ORA-01749: Oracle không cho phép GRANT cho chính user đang chạy
        cur.execute(f"GRANT READ, WRITE ON DIRECTORY {dir_name} TO {SCHEMA_OWNER}")
    except oracledb.DatabaseError as exc:
        if "ORA-01749" in str(exc):
            logger.debug("Bỏ qua GRANT (đang chạy với chính user schema — quyền đã có)")
        else:
            raise
    conn.commit()
    cur.close()

    logger.info(f"Oracle DIRECTORY '{dir_name}' → '{oracle_path}'")
    return oracle_path


# ═══════════════════════════════════════════════════════════════════════════════
# BACKUP VIA DBMS_DATAPUMP
# ═══════════════════════════════════════════════════════════════════════════════

def _expdp_cmd(oracle_dir: str, dump_file: str, log_file: str) -> str:
    """
    Tạo lệnh expdp. Password có ký tự @ nên phải đặt trong dấu nháy kép bên trong.
    Cú pháp: expdp 'USER/"PASS"'@//host:port/service ...
    """
    conn = f'{SCHEMA_OWNER}/"{DEFAULT_PASSWORD}"@//localhost:1521/XEPDB1'
    return (
        f"expdp '{conn}' "
        f"schemas={SCHEMA_OWNER} "
        f"directory={oracle_dir} "
        f"dumpfile={dump_file} "
        f"logfile={log_file} "
        f"reuse_dumpfiles=yes"
    )


def _impdp_cmd(oracle_dir: str, dump_file: str, log_file: str) -> str:
    conn = f'{SCHEMA_OWNER}/"{DEFAULT_PASSWORD}"@//localhost:1521/XEPDB1'
    return (
        f"impdp '{conn}' "
        f"schemas={SCHEMA_OWNER} "
        f"directory={oracle_dir} "
        f"dumpfile={dump_file} "
        f"logfile={log_file} "
        f"table_exists_action=replace"
    )


def _run_cli(cmd: str, container: str | None, logger: Logger,
             timeout: int = 300) -> tuple[bool, str]:
    """
    Chạy lệnh expdp/impdp. Nếu có Docker → docker exec, không thì chạy local bash.
    Synchronous — trả kết quả ngay khi xong.
    """
    if container:
        full = ["docker", "exec", container, "bash", "-c", cmd]
    else:
        full = ["bash", "-c", cmd]

    logger.debug(f"CMD: {cmd}")
    try:
        result = subprocess.run(
            full, capture_output=True, text=True, timeout=timeout
        )
        output   = result.stdout + result.stderr
        # expdp in "successfully completed" khi thành công
        success  = result.returncode == 0 or "successfully completed" in output.lower()
        return success, output
    except subprocess.TimeoutExpired:
        logger.error(f"Timeout ({timeout}s) khi chạy expdp/impdp")
        return False, "TIMEOUT"


def run_backup(conn, backup_dir: Path, logger: Logger,
               docker_container: str | None = None) -> dict:
    """
    Export schema bằng expdp CLI (synchronous, không cần polling).
    """
    ts        = datetime.now().strftime("%Y%m%d_%H%M%S")
    dump_file = f"{DUMP_PREFIX}_{ts}.dmp"
    dp_log    = f"{LOG_PREFIX}_{ts}.log"
    meta_file = backup_dir / f"backup_{ts}.json"
    t0 = time.time()

    backup_dir.mkdir(parents=True, exist_ok=True)

    oracle_path = ensure_oracle_directory(
        conn, DIR_OBJ_NAME, backup_dir, logger, docker_container
    )

    logger.section("DATA PUMP EXPORT  (expdp CLI)")
    logger.info(f"Dump → {oracle_path}/{dump_file}")

    cmd     = _expdp_cmd(DIR_OBJ_NAME, dump_file, dp_log)
    success, output = _run_cli(cmd, docker_container, logger)

    # In 20 dòng cuối output của expdp vào log
    for line in output.splitlines()[-20:]:
        logger.debug(f"  [expdp] {line}")

    elapsed  = round(time.time() - t0, 2)
    job_state = "COMPLETED" if success else "FAILED"
    logger.info(f"expdp {job_state} ({elapsed}s)")

    # Lưu expdp output ra file text
    out_file = backup_dir / f"expdp_output_{ts}.txt"
    out_file.write_text(output, encoding="utf-8")

    stats = {
        "method":           METHOD_NAME,
        "timestamp":        datetime.now().isoformat(),
        "dump_file":        f"{oracle_path}/{dump_file}",
        "pump_log_file":    f"{oracle_path}/{dp_log}",
        "oracle_dir_name":  DIR_OBJ_NAME,
        "oracle_dir_path":  oracle_path,
        "dump_basename":    dump_file,
        "log_basename":     dp_log,
        "expdp_output":     str(out_file),
        "elapsed_sec":      elapsed,
        "job_state":        job_state,
        "docker_container": docker_container,
    }
    write_manifest(meta_file, stats)
    logger.info(f"Manifest: {meta_file}")

    if docker_container:
        logger.info(
            f"[DOCKER] Copy dump ra host:\n"
            f"  docker cp {docker_container}:{oracle_path}/{dump_file} "
            f"{backup_dir}/{dump_file}"
        )
    return stats


# ═══════════════════════════════════════════════════════════════════════════════
# RESTORE VIA DBMS_DATAPUMP
# ═══════════════════════════════════════════════════════════════════════════════

def run_restore(conn, meta: dict, logger: Logger) -> bool:
    """
    Import schema từ file .dmp bằng impdp CLI (synchronous).
    """
    dump_file  = meta.get("dump_basename")
    dir_name   = meta.get("oracle_dir_name", DIR_OBJ_NAME)
    container  = meta.get("docker_container")
    ts         = datetime.now().strftime("%Y%m%d_%H%M%S")

    if not dump_file:
        logger.error("Manifest không có dump_basename — không restore được.")
        return False

    logger.section(f"DATA PUMP IMPORT (impdp CLI) — {dump_file}")
    logger.info(f"Directory: {dir_name}  |  File: {dump_file}")

    imp_log = f"imp_log_{ts}.log"
    cmd     = _impdp_cmd(dir_name, dump_file, imp_log)
    success, output = _run_cli(cmd, container, logger)

    for line in output.splitlines()[-20:]:
        logger.debug(f"  [impdp] {line}")

    if success:
        logger.info("impdp COMPLETED.")
    else:
        logger.error("impdp FAILED.")
    return success


# ═══════════════════════════════════════════════════════════════════════════════
# LIST BACKUPS
# ═══════════════════════════════════════════════════════════════════════════════

def list_backups(backup_dir: Path, logger: Logger):
    logger.section("DANH SÁCH BACKUP (Data Pump)")
    manifests = sorted(backup_dir.glob("backup_*.json"), reverse=True)
    if not manifests:
        logger.info("Chưa có backup nào.")
        return
    for m in manifests:
        meta = {}
        try:
            import json
            with open(m) as f:
                meta = json.load(f)
        except Exception:
            pass
        logger.info(
            f"  {m.name}  |  {meta.get('timestamp','?')}  "
            f"|  {meta.get('job_state','?')}  "
            f"|  {meta.get('dump_basename','?')}"
        )


# ═══════════════════════════════════════════════════════════════════════════════
# MAIN
# ═══════════════════════════════════════════════════════════════════════════════

def main(argv=None):
    parser = argparse.ArgumentParser(description="M2: Oracle Data Pump Backup")
    parser.add_argument("--restore",    action="store_true")
    parser.add_argument("--list",       action="store_true", help="Liệt kê các backup")
    parser.add_argument("--user",       default=SCHEMA_OWNER)
    parser.add_argument("--password",   default=DEFAULT_PASSWORD)
    parser.add_argument("--skip-audit", action="store_true")
    parser.add_argument("--docker",     default=None,
                        help="Tên Docker container Oracle (tự phát hiện nếu không chỉ định)")
    args = parser.parse_args(argv)

    script_dir  = Path(__file__).resolve().parent
    project_dir = script_dir.parent
    backup_dir  = project_dir / "backups" / "m2_datapump"
    log_dir     = project_dir / "backup_logs"
    ts          = datetime.now().strftime("%Y%m%d_%H%M%S")
    log_file    = log_dir / f"m2_datapump_{ts}.log"

    logger = Logger(log_file, label="M2-DataPump")
    logger.info(f"Backup dir: {backup_dir}")
    exit_code = 0

    try:
        cfg, dsn = load_config(logger)

        # Phát hiện Docker container nếu có
        docker_container = args.docker
        if docker_container is None:
            docker_container = find_oracle_docker_container(logger)
            if docker_container:
                logger.info(f"Phát hiện Oracle Docker: {docker_container}")
            else:
                logger.info("Oracle chạy local (không phát hiện Docker).")

        conn = connect_oracle(dsn, args.user, args.password, logger)

        if not args.skip_audit:
            audit = check_audit_anomalies(conn, logger)
            if audit["risk_level"] == "HIGH":
                logger.warn("Rủi ro CAO — backup ngay.")

        if args.list:
            list_backups(backup_dir, logger)

        elif args.restore:
            import json
            manifests = sorted(backup_dir.glob("backup_*.json"), reverse=True)
            if not manifests:
                logger.error("Không tìm thấy manifest backup.")
                exit_code = 1
            else:
                with open(manifests[0]) as f:
                    meta = json.load(f)
                logger.info(f"Restore từ: {meta.get('timestamp','?')}")
                ok = run_restore(conn, meta, logger)
                exit_code = 0 if ok else 1

        else:
            stats = run_backup(conn, backup_dir, logger, docker_container)
            if stats.get("job_state") not in ("COMPLETED", "NOT RUNNING"):
                logger.error(f"Job kết thúc với trạng thái: {stats.get('job_state')}")
                exit_code = 1

        conn.close()

    except Exception as exc:
        logger.error(f"Lỗi: {exc}")
        logger.error(traceback.format_exc())
        exit_code = 1
    finally:
        logger.section("KẾT THÚC M2")
        logger.info(f"Trạng thái: {'THÀNH CÔNG' if exit_code == 0 else 'THẤT BẠI'}")
        logger.info(f"Log: {log_file}")
        logger.close()

    return exit_code


if __name__ == "__main__":
    sys.exit(main())
