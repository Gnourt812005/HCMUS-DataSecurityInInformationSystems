-- =================================================
-- AN: RBAC
-- =================================================
-----PROCEDURE. CHẠY BẰNG ADMIN_HOSPITAL----
-- Tạo view hsba_dv cho KTV
CREATE OR REPLACE VIEW ADMIN_HOSPITAL.V_HSBA_DV_KTV AS
SELECT * FROM ADMIN_HOSPITAL.HSBA_DV
WHERE MA_KTV = (
    SELECT MA_NV FROM ADMIN_HOSPITAL.NHAN_VIEN 
    WHERE 'NV' || CCCD = SYS_CONTEXT('USERENV', 'SESSION_USER')
);
-- Cấp quyền xem danh sách dịch vụ trên View
GRANT SELECT ON ADMIN_HOSPITAL.V_HSBA_DV_KTV TO KY_THUAT_VIEN;

-- Cấp quyền cập nhật trên cột KẾTQUẢ
GRANT UPDATE (KET_QUA) ON ADMIN_HOSPITAL.V_HSBA_DV_KTV TO KY_THUAT_VIEN;

-- =================================================
-- Quang: RBAC
-- =================================================
-- Tạo view cho BenhNhan và NhanVien
CREATE OR REPLACE VIEW ADMIN_HOSPITAL.BenhNhan_Xem_TTCaNhan AS
SELECT *
FROM ADMIN_HOSPITAL.BENH_NHAN
WHERE 'BN' || CCCD = SYS_CONTEXT('USERENV', 'CURRENT_USER');

GRANT SELECT ON ADMIN_HOSPITAL.BenhNhan_Xem_TTCaNhan TO BENH_NHAN;

GRANT UPDATE (SO_NHA, TEN_Duong, QUAN_HUYEN, TINH_TP, TIEN_SU_BENH, TIEN_SU_BENH_GD, DI_UNG_THUOC) ON ADMIN_HOSPITAL.BenhNhan_Xem_TTCaNhan TO BENH_NHAN;


CREATE OR REPLACE VIEW ADMIN_HOSPITAL.NhanVien_Xem_TTCaNhan AS
SELECT *
FROM ADMIN_HOSPITAL.NHAN_VIEN
WHERE 'NV' || CCCD = SYS_CONTEXT('USERENV', 'CURRENT_USER');

GRANT SELECT ON ADMIN_HOSPITAL.NhanVien_Xem_TTCaNhan TO BAC_SI, KY_THUAT_VIEN, DIEU_PHOI_VIEN;

GRANT UPDATE (QUE_QUAN, SO_DT) ON ADMIN_HOSPITAL.NhanVien_Xem_TTCaNhan TO BAC_SI, KY_THUAT_VIEN, DIEU_PHOI_VIEN;

-- =================================================
-- Bao: VPD
-- =================================================
-- 1) Grant quyền cho điều phối viên
GRANT CREATE SESSION TO DIEU_PHOI_VIEN;

GRANT SELECT, INSERT, UPDATE ON ADMIN_HOSPITAL.BENH_NHAN TO DIEU_PHOI_VIEN;

GRANT SELECT, INSERT ON ADMIN_HOSPITAL.HSBA TO DIEU_PHOI_VIEN;
GRANT UPDATE (MA_BS, MA_KHOA) ON ADMIN_HOSPITAL.HSBA TO DIEU_PHOI_VIEN;

GRANT SELECT ON ADMIN_HOSPITAL.HSBA_DV TO DIEU_PHOI_VIEN;
GRANT UPDATE (MA_KTV) ON ADMIN_HOSPITAL.HSBA_DV TO DIEU_PHOI_VIEN;

-- 2) Kiểm tra session có phải điều phối viên
CREATE OR REPLACE FUNCTION ADMIN_HOSPITAL.COORD_VPD_RULE(
    P_SCHEMA IN VARCHAR2,
    P_OBJECT IN VARCHAR2
)
RETURN VARCHAR2
AS
    X_CCCD    VARCHAR2(100);
    X_VAI_TRO NUMBER(1);
BEGIN
    X_CCCD := SYS_CONTEXT('USERENV', 'SESSION_USER');

    BEGIN
        SELECT VAI_TRO INTO X_VAI_TRO
        FROM ADMIN_HOSPITAL.NHAN_VIEN
        WHERE 'NV' || CCCD = X_CCCD;
    EXCEPTION
        WHEN NO_DATA_FOUND THEN
            RETURN '1=0';
    END;

    IF X_VAI_TRO = 0 THEN
        RETURN '1=1';
    ELSIF X_VAI_TRO = 1 THEN
        RETURN '1=1';
    ELSIF X_VAI_TRO = 2 THEN
        RETURN '1=1';
    ELSE
        RETURN '1=0';
    END IF;

END;
/

-- 3) Policy cho BENH_NHAN: điều phối viên được xem/thêm/sửa
BEGIN
    BEGIN
        DBMS_RLS.DROP_POLICY(
            OBJECT_SCHEMA => 'ADMIN_HOSPITAL',
            OBJECT_NAME   => 'BENH_NHAN',
            POLICY_NAME   => 'COORD_BENH_NHAN_POLICY'
        );
    EXCEPTION
        WHEN OTHERS THEN NULL;
    END;

    DBMS_RLS.ADD_POLICY(
        OBJECT_SCHEMA   => 'ADMIN_HOSPITAL',
        OBJECT_NAME     => 'BENH_NHAN',
        POLICY_NAME     => 'COORD_BENH_NHAN_POLICY',
        FUNCTION_SCHEMA => 'ADMIN_HOSPITAL',
        POLICY_FUNCTION => 'COORD_VPD_RULE',
        STATEMENT_TYPES => 'INSERT',
        UPDATE_CHECK    => TRUE
    );
END;
/

-- 4) Policy cho HSBA: điều phối viên tạo mới HSBA + cập nhật MA_BS, MA_KHOA
BEGIN
    BEGIN
        DBMS_RLS.DROP_POLICY(
            OBJECT_SCHEMA => 'ADMIN_HOSPITAL',
            OBJECT_NAME   => 'HSBA',
            POLICY_NAME   => 'COORD_HSBA_POLICY'
        );
    EXCEPTION
        WHEN OTHERS THEN NULL;
    END;

    DBMS_RLS.ADD_POLICY(
        OBJECT_SCHEMA      => 'ADMIN_HOSPITAL',
        OBJECT_NAME        => 'HSBA',
        POLICY_NAME        => 'COORD_HSBA_POLICY',
        POLICY_FUNCTION    => 'COORD_VPD_RULE',
        STATEMENT_TYPES    => 'INSERT,UPDATE',
        SEC_RELEVANT_COLS  => 'MA_BS,MA_KHOA',
        UPDATE_CHECK       => TRUE
    );
END;
/

-- 5) Policy cho HSBA_DV: điều phối viên cập nhật MA_KTV
BEGIN
    BEGIN
        DBMS_RLS.DROP_POLICY(
            OBJECT_SCHEMA => 'ADMIN_HOSPITAL',
            OBJECT_NAME   => 'HSBA_DV',
            POLICY_NAME   => 'COORD_HSBA_DV_POLICY'
        );
    EXCEPTION
        WHEN OTHERS THEN NULL;
    END;

    DBMS_RLS.ADD_POLICY(
        OBJECT_SCHEMA      => 'ADMIN_HOSPITAL',
        OBJECT_NAME        => 'HSBA_DV',
        POLICY_NAME        => 'COORD_HSBA_DV_POLICY',
        POLICY_FUNCTION    => 'COORD_VPD_RULE',
        STATEMENT_TYPES    => 'UPDATE',
        SEC_RELEVANT_COLS  => 'MA_KTV',
        UPDATE_CHECK       => TRUE
    );
END;
/

COMMIT;
/

-- =================================================
-- Dat: VPD
-- =================================================
----xóa function
--DROP FUNCTION VIEW_HSBA_RULE;   
--DROP FUNCTION THEM_XOA_HSBA_DV_RULE;
--DROP FUNCTION BENH_NHAN_RULE;

----XÓA LỊCH SỬ AUDIT
--BEGIN
--DBMS_AUDIT_MGMT.CLEAN_AUDIT_TRAIL(
--    AUDIT_TRAIL_TYPE => DBMS_AUDIT_MGMT.AUDIT_TRAIL_UNIFIED,
--    USE_LAST_ARCH_TIMESTAMP => FALSE
--);END;
--/
--
----KIỂM TRA LỊCH SỬ UPDATE
--SELECT event_timestamp, dbusername, sql_text, fga_policy_name 
--FROM UNIFIED_AUDIT_TRAIL 
--WHERE fga_policy_name IN ('FGA_HSBA', 'FGA_DON_THUOC')
--ORDER BY event_timestamp DESC;

--GRANT QUYỀN TRÊN BẢNG ĐỂ ÁP DỤNG VPD
GRANT CREATE SESSION TO BAC_SI;
GRANT SELECT, UPDATE(CHAN_DOAN, DIEU_TRI, KET_LUAN) ON ADMIN_HOSPITAL.HSBA TO BAC_SI;
GRANT SELECT, INSERT, DELETE ON ADMIN_HOSPITAL.HSBA_DV TO BAC_SI;
GRANT SELECT, UPDATE(TIEN_SU_BENH, TIEN_SU_BENH_GD, DI_UNG_THUOC) ON ADMIN_HOSPITAL.BENH_NHAN TO BAC_SI;
GRANT SELECT, UPDATE, DELETE, INSERT ON ADMIN_HOSPITAL.DON_THUOC TO BAC_SI;
GRANT SELECT ON ADMIN_HOSPITAL.NHAN_VIEN TO DIEU_PHOI_VIEN; -- CẤP QUYỀN SELECT CHO ĐIỀU PHỐI VIÊN KIỂM TRA P_MA_BS CÓ PHẢI LÀ MA_BS KHÔNG TRONG sp_InsertHSBA
-- GRANT CREATE SESSION TO "079101000051";
-- GRANT SELECT ON ADMIN_HOSPITAL.HSBA TO "079101000051";
-- GRANT UPDATE, DELETE ON ADMIN_HOSPITAL.HSBA_DV TO "079101000051";
-- GRANT UPDATE(CHAN_DOAN, DIEU_TRI, KET_LUAN) ON ADMIN_HOSPITAL.HSBA TO "079101000051";
-- GRANT SELECT, UPDATE(TIEN_SU_BENH, TIEN_SU_BENH_GD, DI_UNG_THUOC) ON BENH_NHAN TO "079101000051";
-- GRANT SELECT, UPDATE(TEN_THUOC, LIEU_DUNG), DELETE, INSERT ON DON_THUOC TO "079101000051";

--a. Xem các hồ sơ bệnh án mà bác sĩ/ y sĩ đó đã điều trị. (HSBA)
CREATE OR REPLACE FUNCTION VIEW_HSBA_RULE (
P_SCHEMA IN VARCHAR2,
P_OBJECT IN VARCHAR2)
RETURN VARCHAR2
AS
X_CCCD VARCHAR2(100);
X_VAI_TRO NUMBER(1);
X_MA_NV NUMBER;
BEGIN
    X_CCCD := SYS_CONTEXT('USERENV', 'SESSION_USER');
    BEGIN
        SELECT VAI_TRO, MA_NV INTO X_VAI_TRO, X_MA_NV
        FROM ADMIN_HOSPITAL.NHAN_VIEN
        WHERE 'NV' || CCCD = X_CCCD;
        
        IF X_VAI_TRO = 1 THEN
            RETURN 'MA_BS = ' || X_MA_NV;
        ELSIF X_VAI_TRO = 0 THEN
            RETURN '1=1';
        ELSE
            RETURN '1=0';
        END IF;
    EXCEPTION
        WHEN NO_DATA_FOUND THEN
            RETURN '1=0';
        WHEN OTHERS THEN
            RETURN '1=0';
    END;
END;
/

BEGIN 
    BEGIN 
        DBMS_RLS.DROP_POLICY(
            OBJECT_SCHEMA => 'ADMIN_HOSPITAL',
            OBJECT_NAME => 'HSBA',
            POLICY_NAME => 'VIEW_HSBA_RULE'
        );
    EXCEPTION
        WHEN OTHERS THEN NULL;
    END;

DBMS_RLS.ADD_POLICY(
    OBJECT_SCHEMA => 'ADMIN_HOSPITAL',
    OBJECT_NAME => 'HSBA',
    POLICY_NAME => 'VIEW_HSBA_RULE',
    POLICY_FUNCTION => 'VIEW_HSBA_RULE',
    STATEMENT_TYPES => 'SELECT'
); END;
/
COMMIT;

--b. Thêm, xóa dòng trên quan hệ HSBA_DV, là các dịch vụ cần thực hiện thêm liên quan hồ sơ bệnh án mà Bác sĩ/ y sĩ phụ trách,
--giúp Bác sĩ/ y sĩ có chẩn đoán chính xác trong quá trình điều trị bệnh. (HSBA_DV)
CREATE OR REPLACE FUNCTION THEM_XOA_HSBA_DV_RULE(
P_SCHEMA IN VARCHAR2,
P_OBJECT IN VARCHAR2)
RETURN VARCHAR2
AS
X_CCCD VARCHAR2(100);
X_VAI_TRO NUMBER(1);
X_MA_NV NUMBER;
X_MA_HSBA NUMBER;
BEGIN
    X_CCCD := SYS_CONTEXT('USERENV', 'SESSION_USER');
    BEGIN
        SELECT MA_NV, VAI_TRO INTO X_MA_NV, X_VAI_TRO
        FROM ADMIN_HOSPITAL.NHAN_VIEN
        WHERE 'NV' || CCCD = X_CCCD;
    EXCEPTION
        WHEN NO_DATA_FOUND THEN RETURN '1=0';
    END;

    IF X_VAI_TRO = 1 THEN    
        RETURN 'MA_HSBA IN (SELECT MA_HSBA FROM HSBA WHERE MA_BS = ' || X_MA_NV || ')';
    ELSIF X_VAI_TRO = 0 THEN
        RETURN '1=1';
    ELSIF X_VAI_TRO = 2 THEN
        RETURN '1=1';
    ELSE
        RETURN '1=0';
    END IF;
END;
/

BEGIN 
    BEGIN 
        DBMS_RLS.DROP_POLICY(
            OBJECT_SCHEMA => 'ADMIN_HOSPITAL',
            OBJECT_NAME => 'HSBA_DV',
            POLICY_NAME => 'THEM_XOA_HSBA_DV_RULE');
    EXCEPTION
        WHEN OTHERS THEN NULL;
    END;
DBMS_RLS.ADD_POLICY(
    OBJECT_SCHEMA => 'ADMIN_HOSPITAL',
    OBJECT_NAME => 'HSBA_DV',
    POLICY_NAME => 'THEM_XOA_HSBA_DV_RULE',
    POLICY_FUNCTION => 'THEM_XOA_HSBA_DV_RULE',
    STATEMENT_TYPES => 'SELECT,INSERT,DELETE',
    UPDATE_CHECK => TRUE
); END;
/
--c. Cập nhật giá trị các trường CHẨNĐOÁN, ĐIỀUTRỊ, KẾTLUẬN liên quan các hồ sơ bệnh án mà bác sĩ/ y sĩ phụ trách. 
--Các hành vi cập nhật trên các trường này đều được hệ thống ghi vết. (HSBA)
BEGIN 
    BEGIN 
        DBMS_RLS.DROP_POLICY(
            OBJECT_SCHEMA => 'ADMIN_HOSPITAL',
            OBJECT_NAME => 'HSBA',
            POLICY_NAME => 'UPDATE_HSBA'
        ); 
    EXCEPTION
        WHEN OTHERS THEN NULL;
    END;
    
DBMS_RLS.ADD_POLICY(
    OBJECT_SCHEMA => 'ADMIN_HOSPITAL',
    OBJECT_NAME => 'HSBA',
    POLICY_NAME => 'UPDATE_HSBA',
    POLICY_FUNCTION => 'VIEW_HSBA_RULE',
    STATEMENT_TYPES => 'UPDATE',
    UPDATE_CHECK => TRUE
); END;
/
COMMIT;
--d. Được xem danh sách bệnh nhân liên quan đến các hồ sơ bệnh án mà y sĩ, bác sĩ  đã điều trị. 
--Được cập nhật giá trị các trường TIỀNSỬBỆNH TIỀNSỬBỆNHGĐ, DỊỨNGTHUỐC của các bệnh nhân (BỆNHNHÂN) mà bác sĩ/ y sĩ điều trị. (BENH_NHAN)
CREATE OR REPLACE FUNCTION BENH_NHAN_RULE(
P_SCHEMA IN VARCHAR2,
P_OBJECT IN VARCHAR2)
RETURN VARCHAR2
AS
X_CCCD VARCHAR2(100);
X_MA_NV NUMBER;
X_VAI_TRO NUMBER;
BEGIN
    X_CCCD := SYS_CONTEXT('USERENV', 'SESSION_USER');

    BEGIN
        SELECT MA_NV, VAI_TRO INTO X_MA_NV, X_VAI_TRO
        FROM ADMIN_HOSPITAL.NHAN_VIEN
        WHERE 'NV' || CCCD = X_CCCD;
    
        IF X_VAI_TRO = 1 THEN
            RETURN 'MA_BN IN (SELECT MA_BN FROM HSBA WHERE MA_BS = ' || X_MA_NV || ')';
        END IF;
    
        IF X_VAI_TRO = 0 THEN 
            RETURN '1=1';
        ELSE
            RETURN '1=0';
        END IF;

    EXCEPTION
        WHEN NO_DATA_FOUND THEN RETURN '1=1';
    END;
END;
/

BEGIN
    BEGIN
        DBMS_RLS.DROP_POLICY(
            OBJECT_SCHEMA => 'ADMIN_HOSPITAL',
            OBJECT_NAME => 'BENH_NHAN',
            POLICY_NAME => 'BENH_NHAN_RULE'
        );
    EXCEPTION
        WHEN OTHERS THEN NULL;
    END;

    DBMS_RLS.ADD_POLICY(
        OBJECT_SCHEMA => 'ADMIN_HOSPITAL',
        OBJECT_NAME => 'BENH_NHAN',
        POLICY_NAME => 'BENH_NHAN_RULE',
        POLICY_FUNCTION => 'BENH_NHAN_RULE',
        STATEMENT_TYPES => 'SELECT, UPDATE'
    ); 
END;
/
COMMIT;
--e. Thêm, xóa, cập nhật trên quan hệ ĐƠNTHUỐC liên quan đến các hồ sơ bệnh án mà y sĩ hoặc bác sĩ đó điều trị. 
--Việc điều chỉnh đơn thuốc liên quan đến tên thuốc (TÊN THUỐC), liều dùng (LIỀU DÙNG) sẽ được ghi vết sau khi đơn thuốc đã được tạo. (DON_THUOC và HSBA)
BEGIN
    BEGIN
        DBMS_RLS.DROP_POLICY(
            OBJECT_SCHEMA => 'ADMIN_HOSPITAL',
            OBJECT_NAME => 'DON_THUOC',
            POLICY_NAME => 'VPD_DON_THUOC'
        );
    EXCEPTION
        WHEN OTHERS THEN NULL;
    END;

    DBMS_RLS.ADD_POLICY(
        OBJECT_SCHEMA => 'ADMIN_HOSPITAL',
        OBJECT_NAME => 'DON_THUOC',
        POLICY_NAME => 'VPD_DON_THUOC',
        POLICY_FUNCTION => 'THEM_XOA_HSBA_DV_RULE',
        STATEMENT_TYPES => 'SELECT,INSERT,UPDATE,DELETE',
        UPDATE_CHECK => TRUE
    );
END;
/

-- TẠO VPD ĐỂ CHO ĐIỀU PHỐI VIÊN CHỈ ĐƯỢC KIỂM TRA P_MA_BS CÓ PHẢI LÀ MA_BS KHÔNG TRONG sp_InsertHSBA
-- CẬP NHẬT: MỞ RỘNG CHO PHÉP ĐPV XEM THÊM KTV ĐỂ KIỂM TRA MÃ KTV CÓ HỢP LỆ KHÔNG TRONG sp_UpdateMaKtvHsbaDv
CREATE OR REPLACE FUNCTION DPV_NV_RULE(
P_SCHEMA IN VARCHAR2,
P_OBJECT IN VARCHAR2)
RETURN VARCHAR2
AS
    X_CCCD VARCHAR2(100);
    X_VAI_TRO NUMBER;
BEGIN
    X_CCCD := SYS_CONTEXT('USERENV', 'SESSION_USER');
    
    -- Lấy đúng vai trò của người dùng đang đăng nhập
    BEGIN
        SELECT VAI_TRO INTO X_VAI_TRO FROM ADMIN_HOSPITAL.NHAN_VIEN WHERE 'NV' || CCCD = X_CCCD;
    EXCEPTION
        WHEN NO_DATA_FOUND THEN RETURN '1=1';
    END;

    -- Nếu là Điều phối viên (0) thì xem được toàn bộ nhân viên
    IF X_VAI_TRO = 0 THEN
        RETURN '1=1';
    ELSE
        -- Các vai trò khác chỉ xem được chính vai trò của mình
        RETURN 'VAI_TRO = ' || X_VAI_TRO;
    END IF;
END;
/

BEGIN
    DBMS_RLS.DROP_POLICY(
        OBJECT_SCHEMA => 'ADMIN_HOSPITAL',
        OBJECT_NAME => 'NHAN_VIEN',
        POLICY_NAME => 'DPV_NV_RULE'
    );
EXCEPTION
    WHEN OTHERS THEN NULL;
END;
/
BEGIN DBMS_RLS.ADD_POLICY(
    OBJECT_SCHEMA => 'ADMIN_HOSPITAL',
    OBJECT_NAME => 'NHAN_VIEN',
    POLICY_NAME => 'DPV_NV_RULE',
    POLICY_FUNCTION => 'DPV_NV_RULE',
    STATEMENT_TYPES => 'SELECT'
);END;
/
COMMIT;

-- =================================================
-- Dat: OLS
-- =================================================
-- Chạy bằng ADMIN_HOSPITAL
SET ROLE LBAC_DBA IDENTIFIED BY lbacsys;
-- Xóa OLS
BEGIN
    BEGIN
        SA_POLICY_ADMIN.REMOVE_TABLE_POLICY(
            POLICY_NAME => 'ACCESS_THONGBAO',
            SCHEMA_NAME => 'ADMIN_HOSPITAL',
            TABLE_NAME => 'THONGBAO'
        );
    EXCEPTION
        WHEN OTHERS THEN NULL;
    END;

    BEGIN
        SA_SYSDBA.DISABLE_POLICY('ACCESS_THONGBAO');
    EXCEPTION
        WHEN OTHERS THEN NULL;
    END;

    BEGIN
        SA_SYSDBA.DROP_POLICY('ACCESS_THONGBAO');
    EXCEPTION
        WHEN OTHERS THEN NULL;
    END;
END;
/
-- Tạo OLS policy, kích hoạt OLS
EXECUTE SA_SYSDBA.CREATE_POLICY('ACCESS_THONGBAO', 'OLS_THONGBAO');
EXECUTE SA_SYSDBA.ENABLE_POLICY('ACCESS_THONGBAO');
GRANT ACCESS_THONGBAO_DBA TO ADMIN_HOSPITAL;
SET ROLE ACCESS_THONGBAO_DBA;

-- tạo LEVEL, COMPARTMENT, GROUP
BEGIN
    SA_COMPONENTS.CREATE_LEVEL('ACCESS_THONGBAO', 7000, 'GD', 'Ban Giám đốc');
    SA_COMPONENTS.CREATE_LEVEL('ACCESS_THONGBAO', 5000, 'LD', 'Lãnh đạo khoa');
    SA_COMPONENTS.CREATE_LEVEL('ACCESS_THONGBAO', 3000, 'NV', 'Nhân viên');
    
    SA_COMPONENTS.CREATE_COMPARTMENT('ACCESS_THONGBAO', 1000, 'TH', 'Khoa tiêu hóa');
    SA_COMPONENTS.CREATE_COMPARTMENT('ACCESS_THONGBAO', 500, 'TK', 'Khoa thần kinh');
    SA_COMPONENTS.CREATE_COMPARTMENT('ACCESS_THONGBAO', 200, 'TM', 'Khoa tim mạch');

    SA_COMPONENTS.CREATE_GROUP('ACCESS_THONGBAO', 3, 'HCM', 'Hồ Chí Minh'); 
    SA_COMPONENTS.CREATE_GROUP('ACCESS_THONGBAO', 2, 'HP', 'Hải Phòng'); 
    SA_COMPONENTS.CREATE_GROUP('ACCESS_THONGBAO', 1, 'HN', 'Hà Nội'); 
END;
/
-- Tạo các label để gán vào user và dữ liệu trong bảng thông báo
BEGIN
    SA_LABEL_ADMIN.CREATE_LABEL('ACCESS_THONGBAO', 9000, 'GD:TH,TK,TM:HCM,HP,HN'); -- u1
    SA_LABEL_ADMIN.CREATE_LABEL('ACCESS_THONGBAO', 7800, 'LD:TM:HCM'); -- u2,u6
    SA_LABEL_ADMIN.CREATE_LABEL('ACCESS_THONGBAO', 7500, 'LD:TK:HN'); -- u3
    SA_LABEL_ADMIN.CREATE_LABEL('ACCESS_THONGBAO', 3400, 'NV:TK:HCM'); -- u4
    SA_LABEL_ADMIN.CREATE_LABEL('ACCESS_THONGBAO', 3300, 'NV:TM:HCM'); -- u5
    SA_LABEL_ADMIN.CREATE_LABEL('ACCESS_THONGBAO', 8000, 'LD:TH,TK,TM:HCM,HP,HN'); -- u7
    SA_LABEL_ADMIN.CREATE_LABEL('ACCESS_THONGBAO', 3500, 'NV:TH:HN'); -- u8, t6
    
    SA_LABEL_ADMIN.CREATE_LABEL('ACCESS_THONGBAO', 3000, 'NV'); -- t1
    SA_LABEL_ADMIN.CREATE_LABEL('ACCESS_THONGBAO', 7000, 'GD'); -- t2
    SA_LABEL_ADMIN.CREATE_LABEL('ACCESS_THONGBAO', 5000, 'LD'); -- t3
    SA_LABEL_ADMIN.CREATE_LABEL('ACCESS_THONGBAO', 7300, 'LD:TH'); -- t4
    SA_LABEL_ADMIN.CREATE_LABEL('ACCESS_THONGBAO', 3600, 'NV:TH:HCM'); -- t5
    SA_LABEL_ADMIN.CREATE_LABEL('ACCESS_THONGBAO', 7900, 'LD:TH,TK:HP'); -- t7
    SA_LABEL_ADMIN.CREATE_LABEL('ACCESS_THONGBAO', 5200, 'LD:TH:HP'); -- t7
    SA_LABEL_ADMIN.CREATE_LABEL('ACCESS_THONGBAO', 5100, 'LD:TK:HP'); -- t7
END;
/
-- Áp dụng policy để gán dữ liệu
BEGIN SA_POLICY_ADMIN.APPLY_TABLE_POLICY(
    POLICY_NAME => 'ACCESS_THONGBAO',
    SCHEMA_NAME => 'ADMIN_HOSPITAL',
    TABLE_NAME => 'THONGBAO',
    TABLE_OPTIONS => 'NO_CONTROL'
);END;
/

-- Xóa và gán lại OLS policy để record áp dụng OLS
BEGIN SA_POLICY_ADMIN.REMOVE_TABLE_POLICY(
    POLICY_NAME => 'ACCESS_THONGBAO',
    SCHEMA_NAME => 'ADMIN_HOSPITAL',
    TABLE_NAME => 'THONGBAO'
); END;
/

BEGIN SA_POLICY_ADMIN.APPLY_TABLE_POLICY(
    POLICY_NAME => 'ACCESS_THONGBAO',
    SCHEMA_NAME => 'ADMIN_HOSPITAL',
    TABLE_NAME => 'THONGBAO',
    TABLE_OPTIONS => 'READ_CONTROL',
    PREDICATE => NULL
);END;
/
COMMIT;

GRANT SELECT ON ADMIN_HOSPITAL.THONGBAO TO BAC_SI;
GRANT SELECT ON ADMIN_HOSPITAL.THONGBAO TO DIEU_PHOI_VIEN;
GRANT SELECT ON ADMIN_HOSPITAL.THONGBAO TO KY_THUAT_VIEN;
COMMIT;

GRANT INSERT ON ADMIN_HOSPITAL.THONGBAO TO ADMIN_HOSPITAL;

---- Làm cho ADMIN_HOSPTIAL miễn nhiễm với OLS policy
-- Chạy bằng user lbacsys
BEGIN
 SA_USER_ADMIN.SET_USER_PRIVS (
   policy_name => 'ACCESS_THONGBAO',
   user_name   => 'ADMIN_HOSPITAL',
   privileges  => 'FULL'
 );
END;
/
SELECT * FROM ADMIN_HOSPITAL.THONGBAO;

-- =================================================
-- Bao: AUDIT
-- =================================================
-- 1. TẠO CÁC CHÍNH SÁCH KIỂM TOÁN (Thực thi bởi SYS hoặc DBA)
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