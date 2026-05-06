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

-- Viết sp phục vụ câu b và c
CREATE OR REPLACE FUNCTION ADMIN_HOSPITAL.GET_CURRENT_MA_BS
RETURN NUMBER 
AUTHID DEFINER
AS
    v_ma_nv NUMBER;
BEGIN
    SELECT MA_NV INTO v_ma_nv 
    FROM ADMIN_HOSPITAL.NHAN_VIEN 
    WHERE 'NV' || CCCD = SYS_CONTEXT('USERENV', 'SESSION_USER') AND VAI_TRO = 1;
    RETURN v_ma_nv;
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
        audit_condition => 'MA_BS = ADMIN_HOSPITAL.GET_CURRENT_MA_BS()',
        statement_types => 'UPDATE'
    );

    -- c. Hành vi của người dùng cập nhật bất hợp pháp trên các trường CHAN_DOAN, DIEU_TRI, KET_LUAN
    DBMS_FGA.ADD_POLICY(
        object_schema   => 'ADMIN_HOSPITAL',
        object_name     => 'HSBA',
        policy_name     => 'AUDIT_INVALID_UPDATE_HSBA',
        audit_column    => 'CHAN_DOAN, DIEU_TRI, KET_LUAN',
        audit_condition => 'MA_BS != ADMIN_HOSPITAL.GET_CURRENT_MA_BS()',
        statement_types => 'UPDATE'
    );

    -- d. Hành vi thêm, xóa, sửa bất hợp pháp trên quan hệ HSBA_DV.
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
-- 2. ĐỌC XUẤT DỮ LIỆU KIỂM TOÁN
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
