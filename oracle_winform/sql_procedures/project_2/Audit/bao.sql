-- 1. TẠO CÁC CHÍNH SÁCH KIỂM TOÁN (Thực thi bởi SYS hoặc DBA)
BEGIN
    -- a. Policy kiểm toán hành vi cập nhật trên DONTHUOC của Y sĩ/Bác sĩ
    DBMS_FGA.ADD_POLICY(
        object_schema   => 'ADMIN_HOSPITAL',
        object_name     => 'DONTHUOC',
        policy_name     => 'AUDIT_UPDATE_DONTHUOC',
        audit_column    => 'MAHSBA, NGAYDT, TENTHUOC, LIEUDUNG',
        audit_condition => NULL,
        statement_types => 'UPDATE'
    );

    -- b. Policy kiểm toán hành vi CẬP NHẬT THÀNH CÔNG trên HSBA bởi Bác sĩ điều trị
    -- Giả sử bảng HSBA có cột MANV (hoặc MABS) đánh dấu Bác sĩ phụ trách.
    DBMS_FGA.ADD_POLICY(
        object_schema   => 'ADMIN_HOSPITAL',
        object_name     => 'HSBA',
        policy_name     => 'AUDIT_VALID_UPDATE_HSBA',
        audit_column    => 'CHANDOAN, DIEUTRI, KETLUAN',
        audit_condition => 'MANV = SYS_CONTEXT(''USERENV'', ''SESSION_USER'')',
        statement_types => 'UPDATE'
    );

    -- c. Policy kiểm toán hành vi CẬP NHẬT BẤT HỢP PHÁP trên HSBA 
    -- Nghĩa là người thực hiện cập nhật KHÔNG phải là bác sĩ điều trị cho HSBA đó
    DBMS_FGA.ADD_POLICY(
        object_schema   => 'ADMIN_HOSPITAL',
        object_name     => 'HSBA',
        policy_name     => 'AUDIT_INVALID_UPDATE_HSBA',
        audit_column    => 'CHANDOAN, DIEUTRI, KETLUAN',
        audit_condition => 'MANV != SYS_CONTEXT(''USERENV'', ''SESSION_USER'')',
        statement_types => 'UPDATE'
    );

    -- d. Policy kiểm toán thao tác bất hợp pháp (INSERT, UPDATE, DELETE) trên HSBA_DV
    -- Giả sử chỉ có role nhất định (ví dụ ADMIN_HOSPITAL) mới được phép, nếu user khác thao tác sẽ dính audit
    DBMS_FGA.ADD_POLICY(
        object_schema   => 'ADMIN_HOSPITAL',
        object_name     => 'HSBA_DV',
        policy_name     => 'AUDIT_INVALID_DML_HSBADV',
        audit_condition => 'SYS_CONTEXT(''USERENV'', ''SESSION_USER'') != ''ADMIN_HOSPITAL''',
        statement_types => 'INSERT, UPDATE, DELETE'
    );
END;
/

-- =========================================================================
-- 2. TẠO TÌNH HUỐNG SINH LOG KIỂM TOÁN
-- =========================================================================
-- (LƯU Ý: Bạn cần đăng nhập bằng user '079101000001' (được gán Role Y SĨ/BÁC SĨ) vào chạy các lệnh sau)

-- a. Bác sĩ chỉnh sửa đơn thuốc sau khi đơn thuốc đã được tạo xong
UPDATE ADMIN_HOSPITAL.DONTHUOC 
SET LIEUDUNG = '2 vien/ngay' 
WHERE MAHSBA = 'BA001' AND TENTHUOC = 'Paracetamol';

-- b. Bác sĩ tự cập nhật ca bệnh do chính mình phụ trách hoàn toàn hợp pháp
UPDATE ADMIN_HOSPITAL.HSBA 
SET CHANDOAN = 'Viêm họng hạt', KETLUAN = 'Cho uống thuốc và tái khám' 
WHERE MAHSBA = 'BA001'; -- BA001 đang gắn MANV phụ trách là '079101000001'

-- c. Cập nhật bất hợp pháp HSBA (User lén vào cập nhật HSBA của y/bác sĩ khác)
UPDATE ADMIN_HOSPITAL.HSBA 
SET DIEUTRI = 'Phẫu thuật' 
WHERE MAHSBA = 'BA002'; -- BA002 có MANV của bác sĩ khác

-- d. Xóa/Thêm/Chỉnh sửa HSBA_DV không đúng thẩm quyền
DELETE FROM ADMIN_HOSPITAL.HSBA_DV WHERE MAHSBA = 'BA001';
UPDATE ADMIN_HOSPITAL.HSBA_DV SET THANHTIEN = 0 WHERE MAHSBA = 'BA001';
COMMIT;

-- =========================================================================
-- 3. ĐỌC XUẤT DỮ LIỆU KIỂM TOÁN (Thực thi bởi Admin/DBA)
-- =========================================================================
/*
-- Đăng nhập bằng tài khoản SYSDBA hoặc DBA có quyền để xem kết quả kiểm toán FGA
SELECT 
    DB_USER AS "User Thực Hiện",               
    POLICY_NAME AS "Loại Kiểm toán (a/b/c/d)",           
    OBJECT_SCHEMA AS "Schema",         
    OBJECT_NAME AS "Bảng",           
    STATEMENT_TYPE AS "Hành động (I/U/D)",        
    SQL_TEXT AS "Câu truy vấn đã thực thi",              
    TO_CHAR(TIMESTAMP, 'DD/MM/YYYY HH24:MI:SS') AS "Thời gian"              
FROM DBA_FGA_AUDIT_TRAIL
WHERE OBJECT_SCHEMA = 'ADMIN_HOSPITAL'
ORDER BY TIMESTAMP DESC;
*/
