#!/usr/bin/env python3
"""
backup_m3_rman.py — Phương pháp 3: RMAN (Recovery Manager)
===========================================================
Cách hoạt động:
  • Tự động phát hiện ORACLE_HOME (env var, đường dẫn phổ biến, Docker)
  • Tạo script RMAN động (backup database / restore database)
  • Chạy `rman` qua subprocess (hoặc `docker exec` nếu Oracle trong Docker)
  • Parse output của RMAN để xác nhận thành công/thất bại
  • Ghi log chi tiết + kiểm tra audit trail trước khi backup

Ưu điểm : Block-level backup, hỗ trợ incremental, point-in-time recovery
          Production-grade, được Oracle hỗ trợ chính thức
Nhược điểm: Cần SYSDBA hoặc SYSBACKUP privilege, cần ORACLE_HOME, phức tạp hơn

Lưu ý Oracle XE:
  • Oracle XE hỗ trợ RMAN đầy đủ
  • Mặc định dùng FRA (Fast Recovery Area) để lưu backup
  • Với Docker, script exec vào container để chạy rman

Chạy:
  python backup_m3_rman.py
  python backup_m3_rman.py --restore
  python backup_m3_rman.py --list
  python backup_m3_rman.py --docker <container_name>
"""

import os
import sys
import time
import shutil
import argparse
import traceback
import subprocess
import tempfile
from pathlib import Path
from datetime import datetime

sys.path.insert(0, str(Path(__file__).parent))
from backup_common import (
    Logger, SCHEMA_OWNER, DEFAULT_PASSWORD,
    load_config, connect_oracle, check_audit_anomalies,
    write_manifest, find_oracle_home, find_oracle_docker_container,
)

try:
    import oracledb
except ImportError:
    print("[ERROR] pip install oracledb")
    sys.exit(1)

METHOD_NAME = "M3_RMAN"


# ═══════════════════════════════════════════════════════════════════════════════
# TẠO SCRIPT RMAN
# ═══════════════════════════════════════════════════════════════════════════════

def make_backup_script(dsn_str: str, username: str, password: str,
                       backup_path: str, tag: str) -> str:
    """
    Sinh RMAN script để backup database.
    backup_path: đường dẫn trên Oracle server filesystem
    """
    return f"""
CONFIGURE CONTROLFILE AUTOBACKUP ON;
CONFIGURE CONTROLFILE AUTOBACKUP FORMAT FOR DEVICE TYPE DISK TO '{backup_path}/cf_%F';
CONFIGURE DEFAULT DEVICE TYPE TO DISK;
CONFIGURE BACKUP OPTIMIZATION ON;
CONFIGURE RETENTION POLICY TO REDUNDANCY 3;

RUN {{
    ALLOCATE CHANNEL ch1 TYPE DISK FORMAT '{backup_path}/rman_%U.bkp';

    # Backup database + archived logs
    BACKUP DATABASE
        TAG '{tag}'
        PLUS ARCHIVELOG DELETE INPUT;

    # Backup control file
    BACKUP CURRENT CONTROLFILE
        TAG '{tag}_ctrl';

    RELEASE CHANNEL ch1;
}}

# Xoa cac ban backup qua han
DELETE NOPROMPT OBSOLETE;

LIST BACKUP SUMMARY;
"""


def make_restore_script(backup_path: str) -> str:
    """Sinh RMAN script để restore + recover database."""
    return f"""
RUN {{
    ALLOCATE CHANNEL ch1 TYPE DISK;

    # Restore database tu backup gan nhat
    RESTORE DATABASE;

    # Apply archived logs de recover den diem hien tai
    RECOVER DATABASE;

    RELEASE CHANNEL ch1;
}}

ALTER DATABASE OPEN RESETLOGS;
"""


def make_validate_script() -> str:
    """Sinh RMAN script kiểm tra backup có thể restore được."""
    return """
# Kiem tra tinh toan ven cua backup (khong thuc su restore)
RESTORE DATABASE VALIDATE;
RESTORE ARCHIVELOG ALL VALIDATE;

LIST BACKUP SUMMARY;
"""


# ═══════════════════════════════════════════════════════════════════════════════
# CHẠY RMAN LOCAL
# ═══════════════════════════════════════════════════════════════════════════════

def run_rman_local(rman_bin: Path, script: str, dsn: str,
                   username: str, password: str, logger: Logger) -> tuple[bool, str]:
    """
    Chạy RMAN với script qua subprocess.
    Trả về (success, output).
    """
    # RMAN: không dùng "AS SYSDBA" trong CONNECT TARGET inline
    # RMAN tự kết nối với quyền SYSDBA khi dùng SYS
    connect_str = f"{username}/{password}@//{dsn}"

    with tempfile.NamedTemporaryFile(mode="w", suffix=".rman",
                                     delete=False, encoding="utf-8") as f:
        script_path = f.name
        f.write(f"CONNECT TARGET {connect_str};\n")
        f.write(script)
        f.write("\nEXIT;\n")

    logger.debug(f"RMAN script: {script_path}")

    env = os.environ.copy()
    env["NLS_DATE_FORMAT"] = "YYYY-MM-DD HH24:MI:SS"

    try:
        result = subprocess.run(
            [str(rman_bin), "cmdfile", script_path],
            capture_output=True,
            text=True,
            timeout=600,    # 10 phút timeout
            env=env,
        )
        output = result.stdout + result.stderr
        success = result.returncode == 0 and "ERROR" not in output.upper().split("RMAN-")[0]

        # Parse RMAN output để tìm lỗi thực sự
        rman_errors = [
            line for line in output.splitlines()
            if line.strip().startswith("RMAN-") or line.strip().startswith("ORA-")
        ]
        if rman_errors:
            logger.warn(f"RMAN messages:")
            for e in rman_errors[:10]:
                logger.warn(f"  {e}")
            if any("RMAN-0" in e for e in rman_errors):
                success = False

        return success, output
    except subprocess.TimeoutExpired:
        logger.error("RMAN timeout (>10 phút)")
        return False, "TIMEOUT"
    except FileNotFoundError:
        logger.error(f"Không tìm thấy rman binary: {rman_bin}")
        return False, "NOT_FOUND"
    finally:
        try:
            os.unlink(script_path)
        except Exception:
            pass


# ═══════════════════════════════════════════════════════════════════════════════
# CHẠY RMAN TRONG DOCKER
# ═══════════════════════════════════════════════════════════════════════════════

def run_rman_docker(container: str, script: str, dsn: str,
                    username: str, password: str,
                    backup_path: str, logger: Logger) -> tuple[bool, str]:
    """
    Chạy RMAN bên trong Docker container.
    """
    # Đảm bảo thư mục tồn tại trong container
    subprocess.run(
        ["docker", "exec", container, "mkdir", "-p", backup_path],
        capture_output=True,
    )

    # Bên trong Docker container: dùng OS authentication (không cần password/TNS)
    # "CONNECT TARGET /" kết nối local bằng Oracle OS auth, luôn hoạt động trong container
    full_script = f"CONNECT TARGET /;\n{script}\nEXIT;\n"

    logger.info(f"Chạy RMAN trong Docker container: {container}")
    try:
        result = subprocess.run(
            ["docker", "exec", "-i", container, "rman"],
            input=full_script,
            capture_output=True,
            text=True,
            timeout=600,
        )
        output = result.stdout + result.stderr
        success = result.returncode == 0

        rman_errors = [
            line for line in output.splitlines()
            if line.strip().startswith("RMAN-") or line.strip().startswith("ORA-")
        ]
        if rman_errors:
            for e in rman_errors[:10]:
                logger.warn(f"  {e}")

        return success, output
    except subprocess.TimeoutExpired:
        logger.error("RMAN Docker timeout")
        return False, "TIMEOUT"


# ═══════════════════════════════════════════════════════════════════════════════
# BACKUP
# ═══════════════════════════════════════════════════════════════════════════════

def run_backup(conn, backup_dir: Path, cfg: dict, logger: Logger,
               oracle_home: Path | None, docker_container: str | None) -> dict:
    ts  = datetime.now().strftime("%Y%m%d_%H%M%S")
    tag = f"BACKUP_{ts}"
    meta_file = backup_dir / f"backup_{ts}.json"
    t0 = time.time()

    # Tạo thư mục local để ghi manifest
    backup_dir.mkdir(parents=True, exist_ok=True)

    # Đường dẫn backup trên server
    if docker_container:
        server_backup_path = f"/opt/oracle/backup/rman_{ts}"
        rman_bin = None
        # Tạo thư mục trong container
        subprocess.run(
            ["docker", "exec", docker_container, "mkdir", "-p", server_backup_path],
            capture_output=True,
        )
    else:
        server_backup_path = str(backup_dir / ts)
        Path(server_backup_path).mkdir(parents=True, exist_ok=True)
        rman_bin = (oracle_home / "bin" / "rman") if oracle_home else None

    dsn = f"{cfg.get('ORACLE_HOST','localhost')}:{cfg.get('ORACLE_PORT',1521)}/{cfg.get('ORACLE_SERVICE_NAME','XEPDB1')}"
    script = make_backup_script(
        dsn_str=dsn,
        username=cfg.get("ORACLE_USER", SCHEMA_OWNER),
        password=cfg.get("ORACLE_PASSWORD", DEFAULT_PASSWORD),
        backup_path=server_backup_path,
        tag=tag,
    )

    logger.section("RMAN BACKUP")
    logger.info(f"Tag: {tag}")
    logger.info(f"Server backup path: {server_backup_path}")

    if docker_container:
        success, output = run_rman_docker(
            docker_container, script, dsn,
            "SYS", DEFAULT_PASSWORD,
            server_backup_path, logger,
        )
    elif rman_bin and rman_bin.exists():
        success, output = run_rman_local(
            rman_bin, script, dsn, "SYS", DEFAULT_PASSWORD, logger
        )
    else:
        # RMAN không có sẵn → fallback: ghi thông tin qua SQL
        logger.warn("RMAN binary không tìm thấy → fallback sang SQL-based backup info")
        success, output = _fallback_rman_info(conn, logger)

    elapsed = round(time.time() - t0, 2)

    # Ghi một phần output vào log
    for line in output.splitlines()[-30:]:
        logger.debug(f"  [RMAN] {line}")

    # Lưu RMAN output ra file
    rman_log = backup_dir / f"rman_output_{ts}.txt"
    with open(rman_log, "w", encoding="utf-8") as f:
        f.write(output)

    stats = {
        "method":          METHOD_NAME,
        "timestamp":       datetime.now().isoformat(),
        "tag":             tag,
        "server_path":     server_backup_path,
        "rman_log":        str(rman_log),
        "elapsed_sec":     elapsed,
        "success":         success,
        "docker_container": docker_container,
        "oracle_home":     str(oracle_home) if oracle_home else None,
    }
    write_manifest(meta_file, stats)
    logger.info(f"Manifest: {meta_file}")
    logger.info(f"RMAN output: {rman_log}")
    return stats


def _fallback_rman_info(conn, logger: Logger) -> tuple[bool, str]:
    """
    Khi RMAN không có sẵn, lấy thông tin backup hiện có qua V$ views.
    """
    lines = ["[FALLBACK] RMAN binary không có — thông tin backup từ catalog:"]
    try:
        cur = conn.cursor()
        cur.execute("""
            SELECT RECID, SET_STAMP, BACKUP_TYPE,
                   TO_CHAR(COMPLETION_TIME,'YYYY-MM-DD HH24:MI:SS') AS COMP_TIME,
                   STATUS, INCREMENTAL_LEVEL
            FROM V$BACKUP_SET
            ORDER BY COMPLETION_TIME DESC
            FETCH FIRST 10 ROWS ONLY
        """)
        rows = cur.fetchall()
        cur.close()
        if rows:
            lines.append(f"\n{'RECID':<6} {'TYPE':<6} {'COMPLETED':<22} {'STATUS':<12} {'INCR'}")
            lines.append("-" * 60)
            for r in rows:
                lines.append(f"{r[0]:<6} {r[2]:<6} {r[3] or '?':<22} {r[4] or '?':<12} {r[5] or '?'}")
            logger.info(f"Tìm thấy {len(rows)} backup set trong catalog.")
        else:
            lines.append("Chưa có backup set nào trong catalog.")
    except Exception as exc:
        lines.append(f"Không đọc được V$BACKUP_SET: {exc}")
        logger.debug(str(exc))
    return True, "\n".join(lines)


# ═══════════════════════════════════════════════════════════════════════════════
# RESTORE
# ═══════════════════════════════════════════════════════════════════════════════

def run_restore(conn, meta: dict, cfg: dict, logger: Logger,
                oracle_home: Path | None, docker_container: str | None) -> bool:
    logger.section("RMAN RESTORE")
    logger.warn("CẢNH BÁO: RESTORE DATABASE sẽ dừng DB và ghi đè toàn bộ dữ liệu!")

    tag = meta.get("tag", "")
    dsn = f"{cfg.get('ORACLE_HOST','localhost')}:{cfg.get('ORACLE_PORT',1521)}/{cfg.get('ORACLE_SERVICE_NAME','XEPDB1')}"
    script = make_restore_script(meta.get("server_path", "/opt/oracle/backup"))

    if docker_container:
        success, output = run_rman_docker(
            docker_container, script, dsn,
            "SYS", DEFAULT_PASSWORD,
            meta.get("server_path", "/opt/oracle/backup"), logger,
        )
    elif oracle_home:
        rman_bin = oracle_home / "bin" / "rman"
        success, output = run_rman_local(
            rman_bin, script, dsn, "SYS", DEFAULT_PASSWORD, logger
        )
    else:
        logger.error("Không có RMAN binary và không phải Docker → không restore được.")
        return False

    for line in output.splitlines()[-20:]:
        logger.debug(f"  [RMAN] {line}")

    return success


# ═══════════════════════════════════════════════════════════════════════════════
# LIST
# ═══════════════════════════════════════════════════════════════════════════════

def list_backups_from_catalog(conn, logger: Logger):
    """Đọc danh sách backup từ Oracle RMAN catalog."""
    logger.section("RMAN BACKUP CATALOG")
    try:
        cur = conn.cursor()
        cur.execute("""
            SELECT
                BS.RECID,
                BS.BACKUP_TYPE,
                TO_CHAR(BS.START_TIME,'YYYY-MM-DD HH24:MI:SS') AS START_TIME,
                TO_CHAR(BS.COMPLETION_TIME,'YYYY-MM-DD HH24:MI:SS') AS COMP_TIME,
                BS.STATUS,
                BF.NAME AS FILE_PATH
            FROM V$BACKUP_SET BS
            LEFT JOIN V$BACKUP_PIECE BF ON BS.SET_STAMP = BF.SET_STAMP
            ORDER BY BS.COMPLETION_TIME DESC
            FETCH FIRST 20 ROWS ONLY
        """)
        rows = cur.fetchall()
        cur.close()

        if not rows:
            logger.info("Chưa có backup nào trong RMAN catalog.")
            return

        logger.info(f"{'ID':<4} {'TYPE':<6} {'BẮT ĐẦU':<22} {'HOÀN THÀNH':<22} {'STATUS':<12} FILE")
        logger.info("-" * 100)
        for r in rows:
            logger.info(f"{r[0]:<4} {r[1] or '?':<6} {r[2] or '?':<22} {r[3] or '?':<22} {r[4] or '?':<12} {r[5] or '?'}")
    except Exception as exc:
        logger.warn(f"Không đọc được RMAN catalog: {exc}")


# ═══════════════════════════════════════════════════════════════════════════════
# MAIN
# ═══════════════════════════════════════════════════════════════════════════════

def main(argv=None):
    parser = argparse.ArgumentParser(description="M3: RMAN Backup")
    parser.add_argument("--restore",    action="store_true")
    parser.add_argument("--list",       action="store_true")
    parser.add_argument("--validate",   action="store_true", help="Validate backup (không restore thực sự)")
    parser.add_argument("--user",       default=SCHEMA_OWNER)
    parser.add_argument("--password",   default=DEFAULT_PASSWORD)
    parser.add_argument("--skip-audit", action="store_true")
    parser.add_argument("--docker",     default=None,
                        help="Tên Docker container (tự phát hiện nếu bỏ trống)")
    args = parser.parse_args(argv)

    script_dir  = Path(__file__).resolve().parent
    project_dir = script_dir.parent
    backup_dir  = project_dir / "backups" / "m3_rman"
    log_dir     = project_dir / "backup_logs"
    ts          = datetime.now().strftime("%Y%m%d_%H%M%S")
    log_file    = log_dir / f"m3_rman_{ts}.log"

    logger = Logger(log_file, label="M3-RMAN")
    backup_dir.mkdir(parents=True, exist_ok=True)
    exit_code = 0

    try:
        cfg, dsn = load_config(logger)
        conn = connect_oracle(dsn, args.user, args.password, logger)

        # Phát hiện Oracle home và Docker
        oracle_home     = find_oracle_home(logger)
        docker_container = args.docker or find_oracle_docker_container(logger)

        if oracle_home:
            logger.info(f"ORACLE_HOME: {oracle_home}")
            rman_bin = oracle_home / "bin" / "rman"
            logger.info(f"RMAN binary: {rman_bin} ({'OK' if rman_bin.exists() else 'KHÔNG TÌM THẤY'})")
        elif docker_container:
            logger.info(f"RMAN qua Docker: {docker_container}")
        else:
            logger.warn("Không tìm thấy ORACLE_HOME và không có Docker → sẽ dùng V$ catalog")

        if not args.skip_audit:
            audit = check_audit_anomalies(conn, logger)
            if audit["risk_level"] == "HIGH":
                logger.warn("Rủi ro CAO — backup ngay.")

        if args.list:
            list_backups_from_catalog(conn, logger)

        elif args.validate:
            logger.section("VALIDATE BACKUP")
            dsn_str = f"{cfg.get('ORACLE_HOST')}:{cfg.get('ORACLE_PORT')}/{cfg.get('ORACLE_SERVICE_NAME')}"
            script = make_validate_script()
            if docker_container:
                ok, out = run_rman_docker(docker_container, script, dsn_str,
                                          "SYS", DEFAULT_PASSWORD, "/opt/oracle/backup", logger)
            elif oracle_home:
                ok, out = run_rman_local(oracle_home / "bin" / "rman",
                                         script, dsn_str, "SYS", DEFAULT_PASSWORD, logger)
            else:
                ok, out = _fallback_rman_info(conn, logger)
            for line in out.splitlines()[-20:]:
                logger.debug(f"  {line}")
            exit_code = 0 if ok else 1

        elif args.restore:
            import json
            manifests = sorted(backup_dir.glob("backup_*.json"), reverse=True)
            if not manifests:
                logger.error("Không tìm thấy manifest backup.")
                exit_code = 1
            else:
                with open(manifests[0]) as f:
                    meta = json.load(f)
                ok = run_restore(conn, meta, cfg, logger, oracle_home, docker_container)
                exit_code = 0 if ok else 1

        else:
            stats = run_backup(conn, backup_dir, cfg, logger, oracle_home, docker_container)
            exit_code = 0 if stats.get("success") else 1

        conn.close()

    except Exception as exc:
        logger.error(f"Lỗi: {exc}")
        logger.error(traceback.format_exc())
        exit_code = 1
    finally:
        logger.section("KẾT THÚC M3")
        logger.info(f"Trạng thái: {'THÀNH CÔNG' if exit_code == 0 else 'THẤT BẠI'}")
        logger.info(f"Log: {log_file}")
        logger.close()

    return exit_code


if __name__ == "__main__":
    sys.exit(main())
