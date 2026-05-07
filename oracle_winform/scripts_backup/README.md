# Oracle Backup & Recovery — Hospital System

## Cài đặt (1 lần)

```bash
cd scripts
python3 -m venv venv
source venv/bin/activate
pip install oracledb
```

---

## Chạy demo

### Bước 0 — Kích hoạt Standard Audit (YC3.2) trước khi demo

```bash
docker exec -i oracle sqlplus ADMIN_HOSPITAL/Admin@123@//localhost:1521/XEPDB1 \
  < ../oracle_winform/sql_procedures/project_2/Audit/setup_standard_audit.sql
```

---

### Demo YC3 + YC4 — Chạy từng kịch bản

```bash
# Standard Audit — 5 ngữ cảnh (YC3.2)
python demo_runner.py --scenario std

# YC3a: UPDATE đơn thuốc → FGA ghi nhận (AUDIT_UPDATE_DON_THUOC)
python demo_runner.py --scenario yc3a

# YC3b: BAC_SI sửa HSBA của đúng bệnh nhân mình → FGA giám sát
python demo_runner.py --scenario yc3b

# YC3c: BAC_SI sửa HSBA KHÔNG phải của mình → SỰ CỐ → backup + phục hồi
python demo_runner.py --scenario yc3c

# YC3d: User trái phép làm DML trên HSBA_DV → SỰ CỐ → backup + phục hồi
python demo_runner.py --scenario yc3d

# YC4 bị động: Watcher tự phát hiện sự cố qua audit → tự backup + tự phục hồi
python demo_runner.py --scenario auto

# Chạy tất cả liên tiếp
python demo_runner.py --all
```

> Mỗi kịch bản **dừng lại** và in ra SQL để bạn chạy trong SQLPlus, sau đó nhấn Enter để tiếp tục.

---

### Backup thủ công (YC4 chủ động)

```bash
# Chạy cả 4 phương pháp cùng lúc
python run_all_backups.py

# Hoặc từng cái
python backup_m1_sqldump.py     # SQL Dump
python backup_m2_datapump.py    # Data Pump (expdp)
python backup_m3_rman.py        # RMAN
python backup_m4_flashback.py   # Flashback
```

---

### Backup tự động (YC4 — chạy nền theo lịch)

```bash
# Backup mỗi 1 giờ + giám sát audit trail (cảnh báo khi phát hiện sự kiện)
python backup_auto_watch.py &

# Backup mỗi 30 phút
python backup_auto_watch.py --interval 1800 &

# Test nhanh (chạy 1 lần rồi dừng)
python backup_auto_watch.py --once

# Dừng watcher
kill $(cat backup_watch.pid)
```

> Watcher KHÔNG backup khi có audit event — vì lúc đó dữ liệu đã bị thay đổi.
> Backup theo lịch đảm bảo luôn có bản sạch trước khi sự cố xảy ra.

---

### Restore thủ công

```bash
# Phục hồi dựa vào audit trail (tự tìm sự cố và phục hồi)
python recover_from_audit.py

# Xem danh sách sự cố trong audit trail
python recover_from_audit.py --list-incidents

# Restore từng phương pháp
python backup_m1_sqldump.py --restore
python backup_m2_datapump.py --restore
python backup_m4_flashback.py --restore
```

---

## Kết nối SQLPlus

```bash
docker exec -it oracle sqlplus ADMIN_HOSPITAL/Admin@123@//localhost:1521/XEPDB1

# Kết nối bằng BAC_SI (cho demo YC3b, YC3c, YC3d)
docker exec -it oracle sqlplus nv079101000001/Test@123@//localhost:1521/XEPDB1
```

---

## Xem log

```bash
ls ../backup_logs/                        # danh sách tất cả log
tail -50 ../backup_logs/demo_*.log        # log demo gần nhất
tail -f  ../backup_logs/auto_watch_*.log  # watcher realtime
cat ../backup_logs/report_*.json          # báo cáo JSON
```

---

## Cấu trúc file

```
scripts/
├── demo_runner.py          ← Chạy demo YC3 + YC4
├── run_all_backups.py      ← Backup chủ động (cả 4 phương pháp)
├── backup_auto_watch.py    ← Backup tự động theo audit trail
├── recover_from_audit.py   ← Phục hồi dựa vào audit trail
├── backup_m1_sqldump.py    ← M1: SQL Dump
├── backup_m2_datapump.py   ← M2: Data Pump (expdp/impdp)
├── backup_m3_rman.py       ← M3: RMAN
├── backup_m4_flashback.py  ← M4: Flashback Table
└── backup_common.py        ← Thư viện dùng chung
```
