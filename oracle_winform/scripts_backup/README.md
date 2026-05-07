# Oracle Backup & Recovery — Demo YC3 + YC4

## Yêu cầu

- Docker đang chạy Oracle XE (`docker ps` thấy container `oracle`)
- WinForms đã build và kết nối được DB
- Python 3.10+

---

## Bước 0 — Cài đặt (chỉ làm 1 lần)

```bash
cd oracle_winform/scripts_backup

python3 -m venv venv
source venv/bin/activate      # macOS/Linux
# venv\Scripts\activate       # Windows

pip install oracledb
```

---

## Bước 1 — Cài Audit (chỉ làm 1 lần)

Chạy 2 file SQL bằng SYS để tạo FGA policies và Standard Audit:

```bash
# FGA policies (YC3a/b/c/d)
docker exec -i oracle sqlplus -S \"/ as sysdba\" @/opt/oracle/scripts/bao.sql

# Standard Audit (YC3.2)
docker exec -i oracle sqlplus -S \"/ as sysdba\" @/opt/oracle/scripts/setup_standard_audit.sql
```

> Nếu chạy từ máy host, copy file vào container trước:
> ```bash
> docker cp ../sql_procedures/project_2/Audit/bao.sql oracle:/tmp/bao.sql
> docker cp ../sql_procedures/project_2/Audit/setup_standard_audit.sql oracle:/tmp/setup_standard_audit.sql
> docker exec -i oracle sqlplus -S "/ as sysdba" @/tmp/bao.sql
> docker exec -i oracle sqlplus -S "/ as sysdba" @/tmp/setup_standard_audit.sql
> ```

---

## Bước 2 — Khởi động Watcher (backup tự động)

Mở **Terminal riêng**, để chạy nền suốt buổi demo:

```bash
cd oracle_winform/scripts_backup
source venv/bin/activate
python backup_auto_watch.py --interval 300
```

Đợi thấy dòng này rồi mới làm tiếp:
```
[INFO ] Backup hoàn tất
```

> `--interval 300` = backup mỗi 5 phút. Backup đầu tiên chạy ngay khi khởi động.
> Backup được lưu tại `oracle_winform/backups/m1_sqldump/`

---

## Bước 3 — Demo YC3a: Bác sĩ sửa đơn thuốc (WinForms)

**Mở WinForms**, đăng nhập bằng tài khoản bác sĩ:
- Username: `nv079101000001`
- Password: `Test@123`

Thực hiện:
1. Vào **Hồ sơ bệnh án** → chọn bệnh nhân
2. Chọn tab **Đơn thuốc**
3. Chọn 1 đơn thuốc đã có → nhấn **Sửa**
4. Thay đổi **Liều dùng** hoặc **Tên thuốc** → nhấn **Lưu**

→ FGA tự động ghi nhận sự kiện `AUDIT_UPDATE_DON_THUOC`

---

## Bước 4 — Xem Audit Trail (WinForms)

Đổi sang tài khoản admin:
- Username: `ADMIN_HOSPITAL`
- Password: `Admin@123`

Vào tab **Kiểm Toán** → **FGA Audit Trail**

→ Thấy sự kiện vừa tạo:
- Policy: `AUDIT_UPDATE_DON_THUOC`
- User: `NV079101000001`
- Action: `UPDATE`
- Bảng: `DON_THUOC`

---

## Bước 5 — Restore dữ liệu (Terminal)

```bash
cd oracle_winform/scripts_backup
source venv/bin/activate

# Xem danh sách sự cố trong audit trail
python recover_from_audit.py --list-incidents

# Chạy restore (tự tìm sự cố và phục hồi)
python recover_from_audit.py
```

Script tự thực hiện 2 chiến lược theo thứ tự:
- **Chiến lược A — Flashback Table**: hoàn tác về trước thời điểm sự cố (chỉ dùng được trong 15 phút)
- **Chiến lược B — SQL Dump Restore**: restore từ file backup tạo ở Bước 2

---

## Chạy nhanh (không dùng WinForms)

```bash
source venv/bin/activate

# Backup thủ công 4 phương pháp
python run_all_backups.py

# Tạo sự cố audit (tự động qua Python)
python demo_runner.py --scenario yc3a   # UPDATE DON_THUOC
python demo_runner.py --scenario yc3b   # BAC_SI sửa đúng HSBA của mình

# Xem audit trail
python demo_runner.py --scenario std

# Restore
python recover_from_audit.py
```

---

## Xem log

```bash
ls ../backup_logs/                         # tất cả log
tail -f ../backup_logs/auto_watch_*.log    # watcher realtime
cat ../backup_logs/recovery_*.log          # log restore gần nhất
```

---

## Tóm tắt file

| File | Mô tả |
|------|--------|
| `run_all_backups.py` | Backup thủ công 4 phương pháp cùng lúc |
| `backup_auto_watch.py` | Backup tự động theo lịch (chạy nền) |
| `recover_from_audit.py` | Restore dựa vào audit trail |
| `demo_runner.py` | Chạy từng kịch bản demo |
| `backup_m1_sqldump.py` | M1: SQL Dump |
| `backup_m2_datapump.py` | M2: Data Pump (expdp/impdp) |
| `backup_m3_rman.py` | M3: RMAN |
| `backup_m4_flashback.py` | M4: Flashback Table |
