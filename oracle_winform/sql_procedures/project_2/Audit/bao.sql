-- =========================================================================
-- 1. TẠO CÁC CHÍNH SÁCH KIỂM TOÁN (Thực thi bởi SYS hoặc DBA)
-- =========================================================================

-- Xóa các policy cũ nếu tồn tại để tránh lỗi khi chạy lại
BEGIN
    DBMS_FGA.DROP_POLICY(object_schema => 'ADMIN_HOSPITAL', object_name => 'DON_THUOC', policy_name => 'AUDIT_UPDATE_DON_THUOC');
EXCEPTION WHEN OTHERS THEN NULL;
END;
/
BEGIN
    DBMS_FGA.DROP_POLICY(object_schema => 'ADMIN_HOSPITAL', object_name => 'HSBA', policy_name => 'AUDIT_VALID_UPDATE_HSBA');
EXCEPTION WHEN OTHERS THEN NULL;
END;
/
BEGIN
    DBMS_FGA.DROP_POLICY(object_schema => 'ADMIN_HOSPITAL', object_name => 'HSBA', policy_name => 'AUDIT_INVALID_UPDATE_HSBA');
EXCEPTION WHEN OTHERS THEN NULL;
END;
/
BEGIN
    DBMS_FGA.DROP_POLICY(object_schema => 'ADMIN_HOSPITAL', object_name => 'HSBA_DV', policy_name => 'AUDIT_INVALID_DML_HSBA_DV');
EXCEPTION WHEN OTHERS THEN NULL;
END;
/

-- Tạo các chính sách kiểm toán mới
BEGIN
    -- a. Hành vi cập nhật trên thuộc tính MA_HSBA, NGAY_DT, TEN_THUOC, LIEU_DUNG của quan hệ DON_THUOC
    DBMS_FGA.ADD_POLICY(
        object_schema   => 'ADMIN_HOSPITAL',
        object_name     => 'DON_THUOC',
        policy_name     => 'AUDIT_UPDATE_DON_THUOC',
        audit_column    => 'MA_HSBA, NGAY_DT, TEN_THUOC, LIEU_DUNG',
        audit_condition => NULL,
        statement_types => 'UPDATE'
    );

    -- b. Hành vi của người dùng thuộc vai trò “Y sĩ / Bác sĩ” đã cập nhật thành công 
    -- trên các trường CHAN_DOAN, DIEU_TRI, KET_LUAN của HSBA mà y sĩ/ bác sĩ đó điều trị.
    DBMS_FGA.ADD_POLICY(
        object_schema   => 'ADMIN_HOSPITAL',
        object_name     => 'HSBA',
        policy_name     => 'AUDIT_VALID_UPDATE_HSBA',
        audit_column    => 'CHAN_DOAN, DIEU_TRI, KET_LUAN',
        audit_condition => 'MA_BS = (SELECT MA_NV FROM ADMIN_HOSPITAL.NHAN_VIEN WHERE CCCD = SYS_CONTEXT(''USERENV'', ''SESSION_USER''))',
        statement_types => 'UPDATE'
    );

    -- c. Hành vi của người dùng cập nhật bất hợp pháp trên các trường CHAN_DOAN, DIEU_TRI, KET_LUAN.
    -- (Cập nhật HSBA không do mình phụ trách)
    DBMS_FGA.ADD_POLICY(
        object_schema   => 'ADMIN_HOSPITAL',
        object_name     => 'HSBA',
        policy_name     => 'AUDIT_INVALID_UPDATE_HSBA',
        audit_column    => 'CHAN_DOAN, DIEU_TRI, KET_LUAN',
        audit_condition => 'MA_BS != (SELECT MA_NV FROM ADMIN_HOSPITAL.NHAN_VIEN WHERE CCCD = SYS_CONTEXT(''USERENV'', ''SESSION_USER''))',
        statement_types => 'UPDATE'
    );

    -- d. Hành vi thêm, xóa, sửa bất hợp pháp trên quan hệ HSBA_DV.
    -- (Giả định bất kỳ ai không phải ADMIN_HOSPITAL thực hiện DML đều bị audit)
    DBMS_FGA.ADD_POLICY(
        object_schema   => 'ADMIN_HOSPITAL',
        object_name     => 'HSBA_DV',
        policy_name     => 'AUDIT_INVALID_DML_HSBA_DV',
        audit_condition => 'SYS_CONTEXT(''USERENV'', ''SESSION_USER'') != ''ADMIN_HOSPITAL''',
        statement_types => 'INSERT, UPDATE, DELETE'
    );
END;
/

-- =========================================================================
-- 2. TẠO TÌNH HUỐNG SINH LOG KIỂM TOÁN
-- =========================================================================
-- Chèn dữ liệu mẫu (Thực hiện bởi ADMIN_HOSPITAL)
/*
INSERT INTO ADMIN_HOSPITAL.NHAN_VIEN (MA_NV, HO_TEN, VAI_TRO, CCCD) VALUES (101, 'Bac si Test A', 1, 'BS001');
INSERT INTO ADMIN_HOSPITAL.NHAN_VIEN (MA_NV, HO_TEN, VAI_TRO, CCCD) VALUES (102, 'Bac si Test B', 1, 'BS002');
INSERT INTO ADMIN_HOSPITAL.BENH_NHAN (MA_BN, TEN_BN, CCCD, NGAY_SINH) VALUES (101, 'Benh nhan Test', 'BN001', TO_DATE('1990-01-01', 'YYYY-MM-DD'));
INSERT INTO ADMIN_HOSPITAL.HSBA (MA_HSBA, MA_BN, NGAY, MA_BS, MA_KHOA) VALUES (101, 101, SYSDATE, 101, 'TH');
INSERT INTO ADMIN_HOSPITAL.HSBA (MA_HSBA, MA_BN, NGAY, MA_BS, MA_KHOA) VALUES (102, 101, SYSDATE, 102, 'TH');
INSERT INTO ADMIN_HOSPITAL.DON_THUOC (MA_HSBA, NGAY_DT, TEN_THUOC, LIEU_DUNG) VALUES (101, SYSDATE, 'Paracetamol', '1 vien/ngay');
INSERT INTO ADMIN_HOSPITAL.HSBA_DV (MA_HSBA, LOAI_DV, NGAY_DV, KET_QUA) VALUES (101, 'Xet nghiem', SYSDATE, 'Am tinh');
COMMIT;
*/

-- Các câu lệnh giả lập hành vi để tạo log
-- a. Cập nhật đơn thuốc
UPDATE ADMIN_HOSPITAL.DON_THUOC SET LIEU_DUNG = '2 vien/ngay' WHERE MA_HSBA = 101;

-- b. Bác sĩ điều trị cập nhật HSBA (Hợp lệ - Nếu user login là BS001)
UPDATE ADMIN_HOSPITAL.HSBA SET CHAN_DOAN = 'Sot sieu vi' WHERE MA_HSBA = 101;

-- c. Bác sĩ cập nhật HSBA của người khác (Bất hợp pháp - Nếu user login là BS001 nhưng sửa MA_HSBA 102)
UPDATE ADMIN_HOSPITAL.HSBA SET CHAN_DOAN = 'Sot xuat huyet' WHERE MA_HSBA = 102;

-- d. Thao tác bất hợp pháp trên HSBA_DV
DELETE FROM ADMIN_HOSPITAL.HSBA_DV WHERE MA_HSBA = 101;

COMMIT;

-- =========================================================================
-- 3. ĐỌC XUẤT DỮ LIỆU KIỂM TOÁN (Thực thi bởi Admin/DBA)
-- =========================================================================
SELECT 
    DB_USER AS "User Thực Hiện",               
    POLICY_NAME AS "Chính sách kiểm toán",           
    OBJECT_SCHEMA AS "Schema",         
    OBJECT_NAME AS "Bảng",           
    STATEMENT_TYPE AS "Hành động",        
    SQL_TEXT AS "Câu lệnh SQL",              
    TO_CHAR(TIMESTAMP, 'DD/MM/YYYY HH24:MI:SS') AS "Thời gian"              
FROM DBA_FGA_AUDIT_TRAIL
WHERE OBJECT_SCHEMA = 'ADMIN_HOSPITAL'
ORDER BY TIMESTAMP DESC;
