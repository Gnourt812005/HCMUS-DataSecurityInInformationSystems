#!/usr/bin/env python3
"""
demo_runner.py — Demo YC3 (Audit) + YC4 (Backup & Recovery)
=============================================================
Kịch bản:
  std      — Standard Audit 5 ngữ cảnh (YC3.2)
  yc3a     — FGA: AUDIT_UPDATE_DON_THUOC        (auto)
  yc3b     — FGA: AUDIT_VALID_UPDATE_HSBA       (auto)
  yc3c     — FGA: AUDIT_INVALID_UPDATE_HSBA     (hướng dẫn thủ công)
  yc3d     — FGA: AUDIT_INVALID_DML_HSBA_DV     (hướng dẫn thủ công)
  backup   — YC4: Backup chủ động 4 phương pháp  (auto)
  recovery — YC4: Restore thủ công từ audit trail (auto)
  auto     — YC4: Watcher backup tự động --once   (auto)
"""

import sys
import time
import argparse
import subprocess
from pathlib import Path
from datetime import datetime

sys.path.insert(0, str(Path(__file__).parent))
from backup_common import (
    Logger, SCHEMA_OWNER, DEFAULT_PASSWORD,
    load_config, connect_oracle,
)

try:
    import oracledb
except ImportError:
    print("[ERROR] pip install oracledb")
    sys.exit(1)

BACSI_PASSWORD = "Test@123"
SEP = "─" * 68


# ── helpers ────────────────────────────────────────────────────────────────────

def pause(msg: str = "Nhấn Enter để tiếp tục..."):
    input(f"\n\033[36m{msg}\033[0m ")


def header(title: str):
    print(f"\n\033[1;34m{'═'*68}\033[0m")
    print(f"\033[1;34m  {title}\033[0m")
    print(f"\033[1;34m{'═'*68}\033[0m")


def ok(msg):  print(f"\033[32m✓ {msg}\033[0m")
def warn(msg): print(f"\033[33m⚠ {msg}\033[0m")
def err(msg):  print(f"\033[31m✗ {msg}\033[0m")


def check_fga(conn_admin, policy: str, secs: int = 90) -> list[dict]:
    cur = conn_admin.cursor()
    cur.execute("""
        SELECT DB_USER, STATEMENT_TYPE,
               TO_CHAR(TIMESTAMP,'YYYY-MM-DD HH24:MI:SS'),
               SQL_TEXT
        FROM DBA_FGA_AUDIT_TRAIL
        WHERE POLICY_NAME = :pol
          AND TIMESTAMP   >= SYSDATE - :s/86400
        ORDER BY TIMESTAMP DESC
        FETCH FIRST 5 ROWS ONLY
    """, pol=policy, s=secs)
    rows = cur.fetchall()
    cur.close()
    return [{"user": r[0], "action": r[1], "ts": r[2],
             "sql": (r[3] or "")[:120]} for r in rows]


def print_fga(events: list[dict], policy: str):
    if events:
        ok(f"FGA [{policy}] — {len(events)} sự kiện:")
        for e in events[:3]:
            print(f"   [{e['ts']}]  {e['user']}  {e['action']}")
            if e['sql']:
                print(f"   SQL: {e['sql']}")
    else:
        warn(f"Chưa thấy sự kiện FGA [{policy}] trong 90 giây qua.")
        print("   (Chạy đúng câu SQL rồi thử lại)")


# ═══════════════════════════════════════════════════════════════════════════════
# DEMO STD — Standard Audit
# ═══════════════════════════════════════════════════════════════════════════════

def demo_std(conn_admin, logger: Logger):
    header("YC3.2 — Standard Audit (5 ngữ cảnh)")
    print("""
5 ngữ cảnh đã cấu hình (setup_standard_audit.sql):
  1. AUDIT CREATE SESSION
  2. AUDIT SELECT ON BENH_NHAN
  3. AUDIT INSERT/UPDATE/DELETE ON HSBA   WHENEVER SUCCESSFUL
  4. AUDIT INSERT/UPDATE/DELETE ON DON_THUOC
  5. AUDIT EXECUTE ON PKG_PH1 / PKG_PH2
""")
    # Kiểm tra cấu hình
    cur = conn_admin.cursor()
    try:
        cur.execute("""
            SELECT OBJECT_NAME, SEL, UPD, INS, DEL, EXE
            FROM DBA_OBJ_AUDIT_OPTS
            WHERE OWNER = :s
            ORDER BY OBJECT_NAME
        """, s=SCHEMA_OWNER)
        rows = cur.fetchall()
        if rows:
            ok("Standard Audit đã được cấu hình:")
            print(f"  {'OBJECT':<20} SEL  UPD  INS  DEL  EXE")
            print(f"  {SEP[:50]}")
            for r in rows:
                print(f"  {str(r[0]):<20} {str(r[1]):<5}{str(r[2]):<5}{str(r[3]):<5}{str(r[4]):<5}{str(r[5])}")
        else:
            warn("Chưa chạy setup_standard_audit.sql")
            print("  Chạy: sqlplus SYS/... @setup_standard_audit.sql")
    except Exception as e:
        err(f"Lỗi đọc audit opts: {e}")
    finally:
        cur.close()

    # Audit trail gần nhất
    cur = conn_admin.cursor()
    try:
        cur.execute("""
            SELECT USERNAME, ACTION_NAME, OBJ_NAME,
                   TO_CHAR(TIMESTAMP,'DD/MM HH24:MI:SS'), RETURNCODE
            FROM DBA_AUDIT_TRAIL
            WHERE OWNER = :s
              AND TIMESTAMP >= SYSDATE - 1
            ORDER BY TIMESTAMP DESC
            FETCH FIRST 15 ROWS ONLY
        """, s=SCHEMA_OWNER)
        rows = cur.fetchall()
        if rows:
            print(f"\n  Audit trail 24h ({len(rows)} sự kiện):")
            print(f"  {'USER':<22} {'ACTION':<14} {'OBJ':<15} {'TIME':<14} RC")
            print(f"  {SEP}")
            for r in rows:
                rc_color = "\033[31m" if r[4] != 0 else "\033[32m"
                print(f"  {str(r[0] or ''):<22} {str(r[1] or ''):<14} "
                      f"{str(r[2] or ''):<15} {str(r[3]):<14} "
                      f"{rc_color}{r[4]}\033[0m")
        else:
            print("  (Chưa có sự kiện trong 24h)")
    except Exception as e:
        err(f"Lỗi đọc audit trail: {e}")
    finally:
        cur.close()


# ═══════════════════════════════════════════════════════════════════════════════
# DEMO YC3a — AUDIT_UPDATE_DON_THUOC
# ═══════════════════════════════════════════════════════════════════════════════

def demo_yc3a(conn_admin, logger: Logger):
    header("YC3a — AUDIT_UPDATE_DON_THUOC")
    print("""
Policy    : AUDIT_UPDATE_DON_THUOC
Điều kiện : NULL  ← ghi nhận MỌI user cập nhật DON_THUOC
Cột       : MA_HSBA, NGAY_DT, TEN_THUOC, LIEU_DUNG
""")

    # Tìm 1 đơn thuốc
    cur = conn_admin.cursor()
    cur.execute(f"""
        SELECT MA_HSBA, TEN_THUOC
        FROM {SCHEMA_OWNER}.DON_THUOC
        FETCH FIRST 1 ROWS ONLY
    """)
    row = cur.fetchone()
    cur.close()

    if not row:
        err("DON_THUOC không có dữ liệu")
        return

    ma_hsba, ten_thuoc = row
    print(f"→ UPDATE DON_THUOC (MA_HSBA={ma_hsba}, TEN_THUOC={ten_thuoc})")

    cur = conn_admin.cursor()
    cur.execute(f"""
        UPDATE {SCHEMA_OWNER}.DON_THUOC
        SET LIEU_DUNG = LIEU_DUNG
        WHERE MA_HSBA = :m AND TEN_THUOC = :t
    """, m=ma_hsba, t=ten_thuoc)
    conn_admin.commit()
    cur.close()
    ok("UPDATE thực hiện xong.")

    time.sleep(2)
    events = check_fga(conn_admin, "AUDIT_UPDATE_DON_THUOC")
    print_fga(events, "AUDIT_UPDATE_DON_THUOC")


# ═══════════════════════════════════════════════════════════════════════════════
# DEMO YC3b — AUDIT_VALID_UPDATE_HSBA
# ═══════════════════════════════════════════════════════════════════════════════

def demo_yc3b(conn_admin, dsn: str, logger: Logger):
    header("YC3b — AUDIT_VALID_UPDATE_HSBA")
    print("""
Policy    : AUDIT_VALID_UPDATE_HSBA
Điều kiện : MA_BS = GET_CURRENT_MA_BS()  ← bác sĩ đúng
Cột       : CHAN_DOAN, DIEU_TRI, KET_LUAN
""")

    # Tìm bác sĩ có HSBA
    cur = conn_admin.cursor()
    cur.execute(f"""
        SELECT NV.CCCD, H.MA_HSBA
        FROM {SCHEMA_OWNER}.NHAN_VIEN NV
        JOIN {SCHEMA_OWNER}.HSBA H ON H.MA_BS = NV.MA_NV
        WHERE NV.VAI_TRO = 1
        FETCH FIRST 1 ROWS ONLY
    """)
    row = cur.fetchone()
    cur.close()

    if not row:
        err("Không tìm được bác sĩ có HSBA.")
        return

    cccd, ma_hsba = row
    bacsi = f"NV{cccd}"
    print(f"→ Kết nối: {bacsi} / {BACSI_PASSWORD}")
    print(f"→ UPDATE HSBA số {ma_hsba} (đúng bệnh nhân của bác sĩ này)")

    try:
        conn_bs = oracledb.connect(user=bacsi, password=BACSI_PASSWORD, dsn=dsn)
        cur = conn_bs.cursor()
        cur.execute(f"""
            UPDATE {SCHEMA_OWNER}.HSBA
            SET CHAN_DOAN = CHAN_DOAN
            WHERE MA_HSBA = :m
        """, m=ma_hsba)
        conn_bs.commit()
        cur.close()
        conn_bs.close()
        ok("UPDATE thành công (bác sĩ đúng).")
    except Exception as e:
        err(f"Không kết nối được với {bacsi}: {e}")
        return

    time.sleep(2)
    events = check_fga(conn_admin, "AUDIT_VALID_UPDATE_HSBA")
    print_fga(events, "AUDIT_VALID_UPDATE_HSBA")


# ═══════════════════════════════════════════════════════════════════════════════
# DEMO YC3c — AUDIT_INVALID_UPDATE_HSBA
# ═══════════════════════════════════════════════════════════════════════════════

def demo_yc3c(conn_admin, logger: Logger):
    header("YC3c — AUDIT_INVALID_UPDATE_HSBA")
    print("""
Policy    : AUDIT_INVALID_UPDATE_HSBA
Điều kiện : MA_BS != GET_CURRENT_MA_BS()  ← bác sĩ SAI
Cột       : CHAN_DOAN, DIEU_TRI, KET_LUAN

Scenario: Bác sĩ A cố tình UPDATE HSBA của bác sĩ B
  → VPD ngăn bác sĩ A nhìn thấy HSBA đó (0 rows updated)
  → Nhưng FGA vẫn ghi nhận hành vi cố tình truy cập
""")

    # Tìm 2 bác sĩ
    cur = conn_admin.cursor()
    cur.execute(f"""
        SELECT NV.CCCD, NV.MA_NV, H.MA_HSBA
        FROM {SCHEMA_OWNER}.NHAN_VIEN NV
        JOIN {SCHEMA_OWNER}.HSBA H ON H.MA_BS = NV.MA_NV
        WHERE NV.VAI_TRO = 1
        FETCH FIRST 2 ROWS ONLY
    """)
    rows = cur.fetchall()
    cur.close()

    if len(rows) >= 2:
        cccd_a, ma_nv_a, hsba_a = rows[0]
        cccd_b, ma_nv_b, hsba_b = rows[1]
        bacsi_a = f"NV{cccd_a}"
        print(f"Bác sĩ A (đăng nhập): {bacsi_a}  (MA_NV={ma_nv_a})")
        print(f"Bác sĩ B (nạn nhân) : NV{cccd_b}  (MA_NV={ma_nv_b})")
        target_hsba = hsba_b
    elif len(rows) == 1:
        cccd_a, ma_nv_a, hsba_a = rows[0]
        bacsi_a = f"NV{cccd_a}"
        target_hsba = hsba_a
        warn("Chỉ tìm được 1 bác sĩ — dùng HSBA của chính họ với MA_HSBA không tồn tại")
    else:
        bacsi_a = "NV<CCCD>"
        target_hsba = 999

    print(f"""
Chạy lệnh sau trong SQLPlus:
{SEP}
  docker exec -it oracle sqlplus {bacsi_a}/Test@123@//localhost:1521/XEPDB1

  UPDATE ADMIN_HOSPITAL.HSBA
  SET    CHAN_DOAN = 'TEST TRAI PHEP'
  WHERE  MA_HSBA = {target_hsba};

  COMMIT;
{SEP}
""")

    pause("Đã chạy SQL trên? Nhấn Enter để kiểm tra audit trail (hoặc bỏ qua)...")

    events = check_fga(conn_admin, "AUDIT_INVALID_UPDATE_HSBA")
    print_fga(events, "AUDIT_INVALID_UPDATE_HSBA")


# ═══════════════════════════════════════════════════════════════════════════════
# DEMO YC3d — AUDIT_INVALID_DML_HSBA_DV
# ═══════════════════════════════════════════════════════════════════════════════

def demo_yc3d(conn_admin, logger: Logger):
    header("YC3d — AUDIT_INVALID_DML_HSBA_DV")
    print("""
Policy    : AUDIT_INVALID_DML_HSBA_DV
Điều kiện : SESSION_USER != 'ADMIN_HOSPITAL'
Loại      : INSERT, UPDATE, DELETE

Bất kỳ user nào ngoài ADMIN_HOSPITAL làm DML trên HSBA_DV
đều bị ghi nhận vào audit trail.
""")

    cur = conn_admin.cursor()
    cur.execute(f"""
        SELECT CCCD FROM {SCHEMA_OWNER}.NHAN_VIEN
        WHERE VAI_TRO = 1
        FETCH FIRST 1 ROWS ONLY
    """)
    row = cur.fetchone()
    cur.close()
    bacsi = f"NV{row[0]}" if row else "NV<CCCD>"

    print(f"""
Chạy lệnh sau trong SQLPlus:
{SEP}
  docker exec -it oracle sqlplus {bacsi}/Test@123@//localhost:1521/XEPDB1

  -- Thử INSERT vào HSBA_DV (bác sĩ không có quyền → ORA-01031)
  -- FGA ghi nhận hành vi truy cập trái phép
  INSERT INTO ADMIN_HOSPITAL.HSBA_DV (MA_HSBA, MA_DV, NGAY_CH)
  VALUES (1, 1, SYSDATE);
{SEP}
""")

    pause("Đã chạy SQL trên? Nhấn Enter để kiểm tra audit trail (hoặc bỏ qua)...")

    events = check_fga(conn_admin, "AUDIT_INVALID_DML_HSBA_DV")
    print_fga(events, "AUDIT_INVALID_DML_HSBA_DV")


# ═══════════════════════════════════════════════════════════════════════════════
# DEMO YC4 — Backup & Recovery
# ═══════════════════════════════════════════════════════════════════════════════

def demo_backup(logger: Logger):
    header("YC4 — Backup chủ động (4 phương pháp)")
    print("Chạy run_all_backups.py → M1 SQL Dump + M2 Data Pump + M3 RMAN + M4 Flashback\n")
    script = Path(__file__).parent / "run_all_backups.py"
    code = subprocess.run([sys.executable, str(script)]).returncode
    print()
    ok("Backup hoàn tất.") if code == 0 else err(f"Backup thất bại (exit {code})")


def demo_recovery(logger: Logger):
    header("YC4 — Restore thủ công (dựa vào audit trail)")
    print("""
Quy trình:
  1. Đọc DBA_FGA_AUDIT_TRAIL + DBA_AUDIT_TRAIL
  2. Chọn sự cố HIGH severity mới nhất
  3. Chiến lược A: FLASHBACK TABLE về trước thời điểm sự cố
  4. Chiến lược B: Restore từ file SQL backup tạo trước sự cố
""")
    script = Path(__file__).parent / "recover_from_audit.py"
    code = subprocess.run([sys.executable, str(script)]).returncode
    print()
    ok("Phục hồi thành công.") if code == 0 else err(f"Phục hồi thất bại (exit {code})")


def demo_auto(logger: Logger):
    header("YC4 — Backup tự động (watcher)")
    print("""
backup_auto_watch.py chạy nền, backup theo lịch định kỳ.
Demo chạy 1 lần (--once) để kiểm tra:
""")
    script = Path(__file__).parent / "backup_auto_watch.py"
    code = subprocess.run([sys.executable, str(script), "--once"]).returncode
    print(f"\nWatcher kết thúc (exit {code})")


# ═══════════════════════════════════════════════════════════════════════════════
# MAIN
# ═══════════════════════════════════════════════════════════════════════════════

SCENARIOS = {
    "std":      "Standard Audit — 5 ngữ cảnh (YC3.2)",
    "yc3a":     "FGA: AUDIT_UPDATE_DON_THUOC          [auto]",
    "yc3b":     "FGA: AUDIT_VALID_UPDATE_HSBA          [auto]",
    "yc3c":     "FGA: AUDIT_INVALID_UPDATE_HSBA        [thủ công]",
    "yc3d":     "FGA: AUDIT_INVALID_DML_HSBA_DV        [thủ công]",
    "backup":   "YC4: Backup chủ động 4 phương pháp    [auto]",
    "recovery": "YC4: Restore thủ công từ audit trail  [auto]",
    "auto":     "YC4: Watcher backup tự động --once    [auto]",
}


def main():
    parser = argparse.ArgumentParser(description="Demo YC3 + YC4")
    parser.add_argument("--scenario", choices=list(SCENARIOS.keys()),
                        help="Kịch bản muốn chạy")
    parser.add_argument("--all",      action="store_true",
                        help="Chạy tất cả liên tiếp")
    parser.add_argument("--user",     default=SCHEMA_OWNER)
    parser.add_argument("--password", default=DEFAULT_PASSWORD)
    args = parser.parse_args()

    if not args.scenario and not args.all:
        print("\nKịch bản có sẵn:")
        for k, v in SCENARIOS.items():
            print(f"  --scenario {k:<12}  {v}")
        print("\nVí dụ:")
        print("  python demo_runner.py --scenario yc3a")
        print("  python demo_runner.py --all")
        sys.exit(0)

    log_dir  = Path(__file__).resolve().parent.parent / "backup_logs"
    log_dir.mkdir(parents=True, exist_ok=True)
    ts       = datetime.now().strftime("%Y%m%d_%H%M%S")
    log_file = log_dir / f"demo_{ts}.log"
    logger   = Logger(log_file, label="DEMO")

    cfg, dsn = load_config(logger)

    try:
        conn_admin = connect_oracle(dsn, args.user, args.password, logger)
    except Exception as e:
        err(f"Không kết nối được DB: {e}")
        sys.exit(1)

    to_run = list(SCENARIOS.keys()) if args.all else [args.scenario]

    for scenario in to_run:
        try:
            if scenario == "std":
                demo_std(conn_admin, logger)
            elif scenario == "yc3a":
                demo_yc3a(conn_admin, logger)
            elif scenario == "yc3b":
                demo_yc3b(conn_admin, dsn, logger)
            elif scenario == "yc3c":
                demo_yc3c(conn_admin, logger)
            elif scenario == "yc3d":
                demo_yc3d(conn_admin, logger)
            elif scenario == "backup":
                demo_backup(logger)
            elif scenario == "recovery":
                demo_recovery(logger)
            elif scenario == "auto":
                demo_auto(logger)
        except Exception as e:
            err(f"[{scenario}] Lỗi: {e}")

        if args.all and scenario != to_run[-1]:
            pause(f"Tiếp theo: {SCENARIOS.get(to_run[to_run.index(scenario)+1], '')} — Enter để tiếp...")

    conn_admin.close()
    print(f"\n\033[32mLog: {log_file}\033[0m\n")


if __name__ == "__main__":
    main()
