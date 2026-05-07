#!/usr/bin/env python3
"""
run_all_backups.py — Master Runner: chạy cả 4 phương pháp backup
=================================================================
Chạy tuần tự tất cả 4 phương pháp, tổng hợp kết quả, xuất báo cáo.

Phương pháp:
  M1 — Logical SQL Dump    : Export INSERT statements, portable, không cần tool
  M2 — Data Pump           : Binary dump qua DBMS_DATAPUMP, chuẩn Oracle
  M3 — RMAN                : Block-level backup, production-grade
  M4 — Oracle Flashback    : Restore point + AS OF snapshot, không dừng DB

Tích hợp Oracle Audit:
  • Kiểm tra DBA_FGA_AUDIT_TRAIL trước mỗi backup để phát hiện bất thường
  • Phân loại rủi ro: LOW / MEDIUM / HIGH
  • Nếu HIGH → trigger ngay cả khi backup chưa đến lịch

Cấu trúc output:
  backups/
    m1_sqldump/      backup_YYYYMMDD_HHMMSS.sql + .json
    m2_datapump/     backup_YYYYMMDD_HHMMSS.json (file .dmp trên Oracle server)
    m3_rman/         backup_YYYYMMDD_HHMMSS.json + rman_output_*.txt
    m4_flashback/    backup_YYYYMMDD_HHMMSS.json + snapshot_asof_*.json
  backup_logs/
    m1_sqldump_YYYYMMDD_HHMMSS.log
    m2_datapump_YYYYMMDD_HHMMSS.log
    m3_rman_YYYYMMDD_HHMMSS.log
    m4_flashback_YYYYMMDD_HHMMSS.log
    run_all_YYYYMMDD_HHMMSS.log      ← báo cáo tổng hợp

Chạy:
  python run_all_backups.py
  python run_all_backups.py --methods m1 m2        # chỉ chạy M1 và M2
  python run_all_backups.py --restore --method m1  # restore bằng M1
  python run_all_backups.py --skip-audit
  python run_all_backups.py --docker <container>
"""

import sys
import time
import argparse
import traceback
from pathlib import Path
from datetime import datetime

sys.path.insert(0, str(Path(__file__).parent))
from backup_common import (
    Logger, SCHEMA_OWNER, DEFAULT_PASSWORD,
    load_config, connect_oracle, check_audit_anomalies,
    find_oracle_home, find_oracle_docker_container,
)

# Import từng module method
import backup_m1_sqldump   as m1
import backup_m2_datapump  as m2
import backup_m3_rman      as m3
import backup_m4_flashback as m4

METHODS = {
    "m1": ("M1 - Logical SQL Dump",   m1.main),
    "m2": ("M2 - Data Pump",          m2.main),
    "m3": ("M3 - RMAN",               m3.main),
    "m4": ("M4 - Flashback",          m4.main),
}


# ═══════════════════════════════════════════════════════════════════════════════
# SUMMARY TABLE
# ═══════════════════════════════════════════════════════════════════════════════

def print_summary(results: dict, logger: Logger, elapsed_total: float):
    logger.section("TỔNG KẾT TOÀN BỘ")
    width = 60

    logger.log("INFO", f"{'PHƯƠNG PHÁP':<35} {'TRẠNG THÁI':<12} {'THỜI GIAN'}")
    logger.log("INFO", "─" * width)

    all_ok = True
    for key, (name, exit_code, elapsed) in results.items():
        status = "THÀNH CÔNG" if exit_code == 0 else "THẤT BẠI "
        color  = "\033[32m" if exit_code == 0 else "\033[31m"
        reset  = "\033[0m"
        logger.log("INFO",
                   f"{name:<35} {color}{status}{reset}  {elapsed:.1f}s")
        if exit_code != 0:
            all_ok = False

    logger.log("INFO", "─" * width)
    overall = "\033[32mTẤT CẢ THÀNH CÔNG\033[0m" if all_ok else "\033[31mCÓ LỖI XẢY RA\033[0m"
    logger.log("INFO", f"Kết quả tổng: {overall}  |  Tổng thời gian: {elapsed_total:.1f}s")

    # Cảnh báo với các phương pháp thất bại
    failed = [(k, v) for k, v in results.items() if v[1] != 0]
    if failed:
        logger.warn("\nCác phương pháp thất bại:")
        for key, (name, code, _) in failed:
            logger.warn(f"  • {name} (exit={code})")
        logger.warn("\nKhuyến nghị:")
        logger.warn("  - M2/M3 thất bại thường do thiếu quyền DBA hoặc ORACLE_HOME chưa tìm thấy")
        logger.warn("  - M4 thất bại có thể do undo_retention không đủ")
        logger.warn("  - M1 (SQL Dump) là phương pháp dự phòng cuối cùng, nếu M1 lỗi → kiểm tra kết nối DB")

    return all_ok


# ═══════════════════════════════════════════════════════════════════════════════
# CHẠY MỘT PHƯƠNG PHÁP VÀ BẮT LỖI
# ═══════════════════════════════════════════════════════════════════════════════

def run_method_safe(key: str, name: str, fn, argv: list,
                    logger: Logger) -> tuple[int, float]:
    """
    Gọi main() của method với argv, trả về (exit_code, elapsed_secs).
    Bắt exception để không crash master runner.
    """
    logger.section(f"BẮT ĐẦU {name}")
    t0 = time.time()
    try:
        code = fn(argv)
        code = code if isinstance(code, int) else 0
    except SystemExit as e:
        code = e.code if isinstance(e.code, int) else 1
    except Exception as exc:
        logger.error(f"[{key}] Exception: {exc}")
        logger.error(traceback.format_exc())
        code = 1
    elapsed = time.time() - t0
    status = "THÀNH CÔNG" if code == 0 else f"THẤT BẠI (code={code})"
    logger.info(f"[{key}] Kết thúc: {status} ({elapsed:.1f}s)")
    return code, elapsed


# ═══════════════════════════════════════════════════════════════════════════════
# MAIN
# ═══════════════════════════════════════════════════════════════════════════════

def main_with_argv(argv: list[str]) -> int:
    """Gọi từ code khác (ví dụ backup_auto_watch.py) với argv list."""
    import sys
    old = sys.argv[:]
    sys.argv = ["run_all_backups.py"] + argv
    try:
        main()
        return 0
    except SystemExit as e:
        return e.code if isinstance(e.code, int) else 0
    finally:
        sys.argv = old


def main():
    parser = argparse.ArgumentParser(
        description="Master Runner — chạy cả 4 phương pháp Oracle backup",
        formatter_class=argparse.RawTextHelpFormatter,
    )
    parser.add_argument(
        "--methods", nargs="+", choices=["m1", "m2", "m3", "m4"],
        default=["m1", "m2", "m3", "m4"],
        help="Chọn phương pháp cần chạy (mặc định: tất cả)",
    )
    parser.add_argument(
        "--restore", action="store_true",
        help="Chạy chế độ RESTORE thay vì BACKUP",
    )
    parser.add_argument(
        "--method",  choices=["m1", "m2", "m3", "m4"], default=None,
        help="Dùng với --restore: chỉ restore bằng phương pháp này",
    )
    parser.add_argument("--user",       default=SCHEMA_OWNER)
    parser.add_argument("--password",   default=DEFAULT_PASSWORD)
    parser.add_argument("--skip-audit", action="store_true")
    parser.add_argument("--docker",     default=None,
                        help="Tên Docker container Oracle")
    args = parser.parse_args()

    # ── Đường dẫn ─────────────────────────────────────────────────────────────
    script_dir  = Path(__file__).resolve().parent
    project_dir = script_dir.parent
    log_dir     = project_dir / "backup_logs"
    ts          = datetime.now().strftime("%Y%m%d_%H%M%S")
    log_file    = log_dir / f"run_all_{ts}.log"

    logger = Logger(log_file, label="RUN-ALL")
    logger.info(f"Project dir: {project_dir}")
    logger.info(f"Log:         {log_file}")
    logger.info(f"Mode:        {'RESTORE' if args.restore else 'BACKUP'}")
    logger.info(f"Methods:     {', '.join(args.methods).upper()}")

    t_start = time.time()

    # ── Kiểm tra kết nối và audit chung ───────────────────────────────────────
    try:
        cfg, dsn = load_config(logger)
        conn     = connect_oracle(dsn, args.user, args.password, logger)

        logger.section("AUDIT TRAIL — PHÁT HIỆN BẤT THƯỜNG TOÀN HỆ THỐNG")
        if args.skip_audit:
            logger.info("Bỏ qua kiểm tra audit (--skip-audit)")
            audit_risk = "UNKNOWN"
        else:
            audit = check_audit_anomalies(conn, logger, minutes_back=120)
            audit_risk = audit["risk_level"]

            if audit_risk == "HIGH":
                logger.warn(
                    "CẢNH BÁO: Phát hiện hoạt động đáng ngờ mức ĐỘ CAO!\n"
                    "  → Ưu tiên chạy M1 (SQL Dump) ngay lập tức.\n"
                    "  → Kiểm tra log FGA để xác định hành vi bất thường."
                )
            elif audit_risk == "MEDIUM":
                logger.warn("Mức rủi ro TRUNG BÌNH — tiếp tục backup bình thường.")

        # In thông tin môi trường
        logger.section("MÔI TRƯỜNG")
        oracle_home      = find_oracle_home(logger)
        docker_container = args.docker or find_oracle_docker_container(logger)
        logger.info(f"ORACLE_HOME:  {oracle_home or '(không tìm thấy)'}")
        logger.info(f"Docker:       {docker_container or '(không có)'}")
        conn.close()
    except Exception as exc:
        logger.error(f"Không thể kết nối Oracle: {exc}")
        logger.error("Vui lòng kiểm tra .env và đảm bảo Oracle đang chạy.")
        logger.close()
        sys.exit(1)

    # ── Xây argv chung cho từng method ────────────────────────────────────────
    base_argv = ["--user", args.user, "--password", args.password]
    if args.skip_audit:
        base_argv.append("--skip-audit")
    if args.docker:
        base_argv += ["--docker", args.docker]

    # ── Chế độ RESTORE ────────────────────────────────────────────────────────
    if args.restore:
        target = args.method or "m1"
        name, fn = METHODS[target]
        logger.section(f"RESTORE — {name}")
        argv = base_argv + ["--restore"]
        code, elapsed = run_method_safe(target, name, fn, argv, logger)
        logger.section("KẾT THÚC RESTORE")
        logger.info(f"Trạng thái: {'THÀNH CÔNG' if code == 0 else 'THẤT BẠI'}")
        logger.close()
        sys.exit(code)

    # ── Chế độ BACKUP ─────────────────────────────────────────────────────────
    results = {}
    for key in args.methods:
        name, fn = METHODS[key]
        argv = base_argv[:]
        code, elapsed = run_method_safe(key, name, fn, argv, logger)
        results[key] = (name, code, elapsed)

        # Nếu M1 thất bại → dừng (không có phương pháp dự phòng)
        if key == "m1" and code != 0:
            logger.error("M1 (SQL Dump) thất bại — dừng backup.")
            break

    # ── Tổng kết ──────────────────────────────────────────────────────────────
    elapsed_total = time.time() - t_start
    all_ok = print_summary(results, logger, elapsed_total)

    # ── Ghi báo cáo JSON tổng hợp ─────────────────────────────────────────────
    report_file = log_dir / f"report_{ts}.json"
    import json
    report = {
        "timestamp":     datetime.now().isoformat(),
        "mode":          "backup",
        "audit_risk":    audit_risk,
        "elapsed_total": round(elapsed_total, 2),
        "methods":       {
            k: {"name": n, "exit_code": c, "elapsed_sec": round(e, 2)}
            for k, (n, c, e) in results.items()
        },
        "overall_success": all_ok,
    }
    with open(report_file, "w", encoding="utf-8") as f:
        json.dump(report, f, indent=2, ensure_ascii=False)

    logger.section("FILES")
    logger.info(f"Log tổng:   {log_file}")
    logger.info(f"Report:     {report_file}")
    logger.info(
        f"Backup dir: {project_dir}/backups/\n"
        f"  m1_sqldump/   ← SQL dump files (.sql + .json)\n"
        f"  m2_datapump/  ← Data Pump manifests (.json)\n"
        f"  m3_rman/      ← RMAN output logs\n"
        f"  m4_flashback/ ← Restore points + AS OF snapshots"
    )

    logger.close()
    sys.exit(0 if all_ok else 1)


if __name__ == "__main__":
    main()
