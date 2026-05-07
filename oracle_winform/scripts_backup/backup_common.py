"""
backup_common.py — Shared utilities for all Oracle backup methods
-----------------------------------------------------------------
Dùng chung bởi m1_sqldump, m2_datapump, m3_rman, m4_flashback.
"""

import os
import sys
import json
import subprocess
import traceback
from pathlib import Path
from datetime import datetime

try:
    import oracledb
except ImportError:
    print("[ERROR] pip install oracledb")
    sys.exit(1)

# ── Hằng số chung ─────────────────────────────────────────────────────────────
SCHEMA_OWNER = "ADMIN_HOSPITAL"
DEFAULT_PASSWORD = "Admin@123"

# Thứ tự phải theo dependency (bảng cha trước bảng con)
TABLES_ORDERED = ["BENH_NHAN", "NHAN_VIEN", "HSBA", "HSBA_DV", "DON_THUOC", "THONGBAO"]


# ═══════════════════════════════════════════════════════════════════════════════
# LOGGER
# ═══════════════════════════════════════════════════════════════════════════════

class Logger:
    COLORS = {
        "DEBUG": "\033[37m", "INFO": "\033[32m",
        "WARN":  "\033[33m", "ERROR": "\033[31m", "RESET": "\033[0m",
    }

    def __init__(self, log_file: Path, label: str = "BACKUP"):
        log_file.parent.mkdir(parents=True, exist_ok=True)
        self._file = open(log_file, "a", encoding="utf-8")
        self._path = log_file
        self._raw(f"\n{'='*70}")
        self._raw(f"  [{label}] {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}")
        self._raw(f"{'='*70}\n")

    def _raw(self, text: str):
        print(text)
        self._file.write(text + "\n")
        self._file.flush()

    def log(self, level: str, msg: str):
        ts = datetime.now().strftime("%H:%M:%S")
        c = self.COLORS.get(level, "")
        r = self.COLORS["RESET"]
        line = f"[{ts}] [{level:<5}] {msg}"
        print(f"{c}{line}{r}")
        self._file.write(line + "\n")
        self._file.flush()

    def info(self, m):  self.log("INFO",  m)
    def warn(self, m):  self.log("WARN",  m)
    def error(self, m): self.log("ERROR", m)
    def debug(self, m): self.log("DEBUG", m)

    def section(self, title: str):
        self._raw(f"\n── {title} {'─'*(60 - len(title))}")

    def close(self):
        self._file.close()

    @property
    def path(self) -> Path:
        return self._path


# ═══════════════════════════════════════════════════════════════════════════════
# TÌM FILE .env
# ═══════════════════════════════════════════════════════════════════════════════

def find_env_file() -> Path:
    """Duyệt từ thư mục script ngược lên root + xuống 1 cấp, tìm .env / .env.example."""
    start = Path(__file__).resolve().parent
    candidates = [".env", ".env.example"]

    current = start
    for _ in range(6):
        for name in candidates:
            f = current / name
            if f.exists():
                return f
        for child in current.iterdir():
            if child.is_dir() and not child.name.startswith("."):
                for name in candidates:
                    f = child / name
                    if f.exists():
                        return f
        parent = current.parent
        if parent == current:
            break
        current = parent

    raise FileNotFoundError(
        "Không tìm thấy .env. Tạo file với: ORACLE_HOST, ORACLE_PORT, ORACLE_SERVICE_NAME"
    )


def parse_env(path: Path) -> dict:
    cfg = {}
    for line in path.read_text(encoding="utf-8").splitlines():
        line = line.strip()
        if not line or line.startswith("#"):
            continue
        if "=" in line:
            k, _, v = line.partition("=")
            cfg[k.strip()] = v.strip().strip('"').strip("'")
    return cfg


# ═══════════════════════════════════════════════════════════════════════════════
# KẾT NỐI ORACLE
# ═══════════════════════════════════════════════════════════════════════════════

def build_dsn(cfg: dict) -> str:
    return oracledb.makedsn(
        cfg.get("ORACLE_HOST", "localhost"),
        int(cfg.get("ORACLE_PORT", 1521)),
        service_name=cfg.get("ORACLE_SERVICE_NAME", "XEPDB1"),
    )


def connect_oracle(dsn: str, username: str, password: str, logger: Logger):
    logger.info(f"Kết nối: {username}@{dsn}")
    conn = oracledb.connect(user=username, password=password, dsn=dsn)
    logger.info("Kết nối thành công.")
    return conn


# ═══════════════════════════════════════════════════════════════════════════════
# KIỂM TRA AUDIT TRAIL — PHÁT HIỆN BẤT THƯỜNG
# ═══════════════════════════════════════════════════════════════════════════════

def check_audit_anomalies(conn, logger: Logger, minutes_back: int = 60) -> dict:
    """
    Query DBA_FGA_AUDIT_TRAIL (Fine-Grained Audit) và DBA_AUDIT_TRAIL để phát hiện
    hoạt động bất thường trong N phút qua.

    Trả về:
      {
        "risk_level":   "LOW" | "MEDIUM" | "HIGH",
        "anomalies":    [...],   # danh sách mô tả bất thường
        "fga_events":   int,     # tổng số sự kiện FGA
        "recent_errors": int,    # số thao tác lỗi
        "fga_breakdown": [...],  # chi tiết FGA theo bảng/hành động
      }
    """
    logger.section("KIỂM TRA AUDIT TRAIL")
    logger.info(f"Quét {minutes_back} phút gần nhất cho schema {SCHEMA_OWNER}")

    anomalies = []
    fga_events = 0
    recent_errors = 0
    fga_breakdown = []

    # ── 1. Fine-Grained Audit Trail (FGA) ─────────────────────────────────────
    # Team đã cấu hình DBMS_FGA cho HSBA, DON_THUOC, HSBA_DV
    try:
        cur = conn.cursor()
        cur.execute("""
            SELECT STATEMENT_TYPE, OBJECT_NAME, COUNT(*) AS CNT, MAX(TIMESTAMP) AS LAST_TS
            FROM DBA_FGA_AUDIT_TRAIL
            WHERE OBJECT_SCHEMA = :schema
              AND TIMESTAMP >= SYSDATE - :mins/1440
            GROUP BY STATEMENT_TYPE, OBJECT_NAME
            ORDER BY CNT DESC
        """, schema=SCHEMA_OWNER, mins=minutes_back)

        for row in cur.fetchall():
            stmt, obj, cnt, last_ts = row
            fga_events += cnt
            fga_breakdown.append({
                "action": stmt, "table": obj, "count": cnt,
                "last_at": str(last_ts) if last_ts else "?",
            })
            if stmt in ("DELETE", "UPDATE") and cnt > 10:
                anomalies.append(
                    f"Nhiều {stmt} ({cnt} lần) trên {obj} "
                    f"(lần cuối: {last_ts})"
                )
        cur.close()
        logger.info(f"FGA events: {fga_events} sự kiện")
        for b in fga_breakdown:
            logger.debug(f"  {b['action']:<8} {b['table']:<15} × {b['count']}")
    except Exception as exc:
        logger.warn(f"Không đọc được DBA_FGA_AUDIT_TRAIL: {exc}")

    # ── 2. Standard Audit Trail ────────────────────────────────────────────────
    try:
        cur = conn.cursor()
        cur.execute("""
            SELECT ACTION_NAME, COUNT(*) AS CNT
            FROM DBA_AUDIT_TRAIL
            WHERE OWNER = :schema
              AND TIMESTAMP >= SYSDATE - :mins/1440
              AND RETURNCODE != 0
            GROUP BY ACTION_NAME
            ORDER BY CNT DESC
        """, schema=SCHEMA_OWNER, mins=minutes_back)

        for row in cur.fetchall():
            action, cnt = row
            recent_errors += cnt
            if cnt > 5:
                anomalies.append(f"Thao tác lỗi: {action} thất bại {cnt} lần")
        cur.close()
        logger.info(f"DB errors: {recent_errors} thao tác lỗi")
    except Exception as exc:
        logger.warn(f"Không đọc được DBA_AUDIT_TRAIL: {exc}")

    # ── 3. Xác định mức rủi ro ────────────────────────────────────────────────
    risk = "LOW"
    if anomalies or recent_errors > 10 or fga_events > 50:
        risk = "MEDIUM"
    if recent_errors > 50 or len(anomalies) >= 3 or fga_events > 200:
        risk = "HIGH"

    risk_colors = {"LOW": "\033[32m", "MEDIUM": "\033[33m", "HIGH": "\033[31m"}
    rc = risk_colors.get(risk, "")
    logger.info(f"Mức rủi ro: {rc}{risk}\033[0m")

    if anomalies:
        logger.warn("Bất thường phát hiện:")
        for a in anomalies:
            logger.warn(f"  • {a}")
    else:
        logger.info("Không phát hiện bất thường.")

    return {
        "risk_level":    risk,
        "anomalies":     anomalies,
        "fga_events":    fga_events,
        "recent_errors": recent_errors,
        "fga_breakdown": fga_breakdown,
    }


# ═══════════════════════════════════════════════════════════════════════════════
# TÌM ORACLE HOME (cho RMAN)
# ═══════════════════════════════════════════════════════════════════════════════

def find_oracle_home(logger: Logger | None = None) -> Path | None:
    """
    Tự động tìm ORACLE_HOME theo thứ tự:
    1. Biến môi trường ORACLE_HOME
    2. Các đường dẫn cài đặt phổ biến (Linux/macOS)
    3. Lệnh 'which rman' hoặc 'which oracle'
    4. Docker container chạy Oracle
    """
    def _log(msg):
        if logger:
            logger.debug(msg)

    # 1. Biến môi trường
    oh = os.environ.get("ORACLE_HOME")
    if oh and Path(oh).exists():
        _log(f"ORACLE_HOME từ env: {oh}")
        return Path(oh)

    # 2. Đường dẫn cài đặt phổ biến
    common_paths = [
        "/opt/oracle/product/21c/dbhomeXE",
        "/opt/oracle/product/19c/dbhome_1",
        "/opt/oracle/product/18c/dbhomeXE",
        "/u01/app/oracle/product/21.3.0/dbhome_1",
        "/u01/app/oracle/product/19.0.0/dbhome_1",
        "/oracle/app/oracle/product/21c/dbhomeXE",
    ]
    for p in common_paths:
        if Path(p).exists():
            _log(f"ORACLE_HOME tìm thấy: {p}")
            return Path(p)

    # 3. Tìm qua PATH
    for binary in ["rman", "oracle", "sqlplus"]:
        try:
            result = subprocess.run(
                ["which", binary], capture_output=True, text=True, timeout=5
            )
            if result.returncode == 0 and result.stdout.strip():
                bin_path = Path(result.stdout.strip()).resolve()
                # bin_path = /oracle_home/bin/rman → parent.parent = oracle_home
                candidate = bin_path.parent.parent
                if (candidate / "bin" / "rman").exists():
                    _log(f"ORACLE_HOME qua PATH ({binary}): {candidate}")
                    return candidate
        except Exception:
            pass

    _log("Không tìm thấy ORACLE_HOME local.")
    return None


def find_oracle_docker_container(logger: Logger | None = None) -> str | None:
    """Tìm Docker container đang chạy Oracle."""
    def _log(msg):
        if logger:
            logger.debug(msg)

    try:
        result = subprocess.run(
            ["docker", "ps", "--format", "{{.Names}}\t{{.Image}}"],
            capture_output=True, text=True, timeout=10,
        )
        if result.returncode != 0:
            return None
        for line in result.stdout.splitlines():
            parts = line.split("\t")
            if len(parts) >= 2 and "oracle" in parts[1].lower():
                _log(f"Docker Oracle container: {parts[0]} ({parts[1]})")
                return parts[0]
    except Exception as exc:
        _log(f"Docker không khả dụng: {exc}")
    return None


# ═══════════════════════════════════════════════════════════════════════════════
# TIỆN ÍCH CHUNG
# ═══════════════════════════════════════════════════════════════════════════════

def load_config(logger: Logger) -> tuple[dict, str]:
    """Tìm .env, parse, trả về (cfg_dict, dsn_string)."""
    env_path = find_env_file()
    logger.info(f"File .env: {env_path}")
    cfg = parse_env(env_path)
    dsn = build_dsn(cfg)
    logger.info(f"DSN: {cfg.get('ORACLE_HOST')}:{cfg.get('ORACLE_PORT')}/{cfg.get('ORACLE_SERVICE_NAME')}")
    return cfg, dsn


def get_table_row_count(conn, table: str, schema: str = SCHEMA_OWNER) -> int:
    cur = conn.cursor()
    cur.execute(f"SELECT COUNT(*) FROM {schema}.{table}")
    count = cur.fetchone()[0]
    cur.close()
    return count


def write_manifest(path: Path, data: dict):
    with open(path, "w", encoding="utf-8") as f:
        json.dump(data, f, indent=2, ensure_ascii=False, default=str)


def read_manifest(path: Path) -> dict:
    with open(path, encoding="utf-8") as f:
        return json.load(f)


def find_latest_backup(backup_dir: Path, suffix: str = ".sql") -> tuple[Path | None, dict]:
    """Tìm file backup mới nhất có manifest .json đi kèm."""
    candidates = sorted(backup_dir.glob(f"backup_*{suffix}"), reverse=True)
    for f in candidates:
        meta = f.with_suffix(".json")
        if meta.exists():
            return f, read_manifest(meta)
    if candidates:
        return candidates[0], {}
    return None, {}
