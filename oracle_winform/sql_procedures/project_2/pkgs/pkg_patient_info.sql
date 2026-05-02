-- PKG_PATIENT_INFO - Package Specification
CREATE OR REPLACE PACKAGE ADMIN_HOSPITAL.PKG_PATIENT_INFO 
AUTHID CURRENT_USER
AS
    PROCEDURE sp_GetBenhNhanPersonalInfo(p_cursor OUT SYS_REFCURSOR);
    PROCEDURE sp_GetBenhNhanWithPagination(p_page_number IN NUMBER, p_page_size IN NUMBER, p_search_text IN VARCHAR2 DEFAULT NULL, p_cursor OUT SYS_REFCURSOR);
    PROCEDURE sp_GetBenhNhanById(p_ma_bn IN NUMBER, p_cursor OUT SYS_REFCURSOR);
    PROCEDURE sp_UpdateBenhNhanPersonalInfo(p_so_nha IN VARCHAR2 DEFAULT NULL, p_ten_duong IN NVARCHAR2 DEFAULT NULL, p_quan_huyen IN NVARCHAR2 DEFAULT NULL, p_tinh_tp IN NVARCHAR2 DEFAULT NULL, p_tien_su_benh IN CLOB DEFAULT NULL, p_tien_su_benh_gd IN CLOB DEFAULT NULL, p_di_ung_thuoc IN CLOB DEFAULT NULL);
    PROCEDURE sp_UpdateBenhNhanInfo(p_ma_bn IN NUMBER, p_ten_bn IN NVARCHAR2 DEFAULT NULL, p_phai IN NUMBER DEFAULT NULL, p_ngay_sinh IN DATE DEFAULT NULL, p_cccd IN VARCHAR2 DEFAULT NULL, p_so_nha IN VARCHAR2 DEFAULT NULL, p_ten_duong IN NVARCHAR2 DEFAULT NULL, p_quan_huyen IN NVARCHAR2 DEFAULT NULL, p_tinh_tp IN NVARCHAR2 DEFAULT NULL, p_tien_su_benh IN CLOB DEFAULT NULL, p_tien_su_benh_gd IN CLOB DEFAULT NULL, p_di_ung_thuoc IN CLOB DEFAULT NULL);
    PROCEDURE sp_DeleteBenhNhan(p_ma_bn IN NUMBER, p_force IN BOOLEAN DEFAULT FALSE);
END PKG_PATIENT_INFO;
/

-- PKG_PATIENT_INFO - Package Body
CREATE OR REPLACE PACKAGE BODY ADMIN_HOSPITAL.PKG_PATIENT_INFO AS

    PROCEDURE sp_GetBenhNhanPersonalInfo(p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_cursor FOR
            SELECT MA_BN, TEN_BN, PHAI, NGAY_SINH, CCCD, SO_NHA, TEN_Duong, QUAN_HUYEN, TINH_TP, TIEN_SU_BENH, TIEN_SU_BENH_GD, DI_UNG_THUOC
            FROM ADMIN_HOSPITAL.BenhNhan_Xem_TTCaNhan;
    EXCEPTION
        WHEN OTHERS THEN RAISE_APPLICATION_ERROR(-20001, 'Get patient personal info error: ' || SQLERRM);
    END sp_GetBenhNhanPersonalInfo;

    PROCEDURE sp_GetBenhNhanWithPagination(p_page_number IN NUMBER, p_page_size IN NUMBER, p_search_text IN VARCHAR2 DEFAULT NULL, p_cursor OUT SYS_REFCURSOR) IS
        v_offset NUMBER;
        v_search_param VARCHAR2(200);
    BEGIN
        IF p_page_number IS NULL OR p_page_number < 1 THEN RAISE_APPLICATION_ERROR(-20001, 'Page number must be greater than 0'); END IF;
        IF p_page_size IS NULL OR p_page_size < 1 THEN RAISE_APPLICATION_ERROR(-20001, 'Page size must be greater than 0'); END IF;
        
        v_offset := (p_page_number - 1) * p_page_size;
        v_search_param := CASE WHEN p_search_text IS NOT NULL THEN '%' || p_search_text || '%' ELSE '%' END;
        
        OPEN p_cursor FOR
            SELECT * FROM (
                SELECT MA_BN, TEN_BN, PHAI, NGAY_SINH, CCCD, ROW_NUMBER() OVER (ORDER BY MA_BN DESC) AS RN, COUNT(*) OVER () AS TOTAL_COUNT
                FROM ADMIN_HOSPITAL.BENH_NHAN
                WHERE (p_search_text IS NULL OR UPPER(TEN_BN) LIKE UPPER(v_search_param) OR CCCD LIKE v_search_param)
            )
            WHERE RN > v_offset AND RN <= (v_offset + p_page_size)
            ORDER BY RN;
    EXCEPTION
        WHEN OTHERS THEN RAISE_APPLICATION_ERROR(-20001, 'Get BenhNhan with pagination error: ' || SQLERRM);
    END sp_GetBenhNhanWithPagination;

    PROCEDURE sp_GetBenhNhanById(p_ma_bn IN NUMBER, p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        IF p_ma_bn IS NULL THEN RAISE_APPLICATION_ERROR(-20001, 'Patient ID (MA_BN) cannot be null'); END IF;
        OPEN p_cursor FOR
            SELECT MA_BN, TEN_BN, PHAI, NGAY_SINH, CCCD, SO_NHA, TEN_Duong, QUAN_HUYEN, TINH_TP, TIEN_SU_BENH, TIEN_SU_BENH_GD, DI_UNG_THUOC
            FROM ADMIN_HOSPITAL.BENH_NHAN
            WHERE MA_BN = p_ma_bn;
    EXCEPTION
        WHEN OTHERS THEN RAISE_APPLICATION_ERROR(-20001, 'Get BenhNhan by id error: ' || SQLERRM);
    END sp_GetBenhNhanById;

    PROCEDURE sp_UpdateBenhNhanPersonalInfo(p_so_nha IN VARCHAR2 DEFAULT NULL, p_ten_duong IN NVARCHAR2 DEFAULT NULL, p_quan_huyen IN NVARCHAR2 DEFAULT NULL, p_tinh_tp IN NVARCHAR2 DEFAULT NULL, p_tien_su_benh IN CLOB DEFAULT NULL, p_tien_su_benh_gd IN CLOB DEFAULT NULL, p_di_ung_thuoc IN CLOB DEFAULT NULL) IS
        v_count NUMBER;
    BEGIN
        SELECT COUNT(*) INTO v_count FROM ADMIN_HOSPITAL.BenhNhan_Xem_TTCaNhan;
        IF v_count = 0 THEN RAISE_APPLICATION_ERROR(-20001, 'Patient not found'); END IF;
        
        UPDATE ADMIN_HOSPITAL.BenhNhan_Xem_TTCaNhan
        SET SO_NHA = COALESCE(p_so_nha, SO_NHA), TEN_Duong = COALESCE(p_ten_duong, TEN_Duong), QUAN_HUYEN = COALESCE(p_quan_huyen, QUAN_HUYEN), TINH_TP = COALESCE(p_tinh_tp, TINH_TP),
            TIEN_SU_BENH = COALESCE(p_tien_su_benh, TIEN_SU_BENH), TIEN_SU_BENH_GD = COALESCE(p_tien_su_benh_gd, TIEN_SU_BENH_GD), DI_UNG_THUOC = COALESCE(p_di_ung_thuoc, DI_UNG_THUOC);
        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN ROLLBACK; RAISE_APPLICATION_ERROR(-20001, 'Update personal info error: ' || SQLERRM);
    END sp_UpdateBenhNhanPersonalInfo;

    PROCEDURE sp_UpdateBenhNhanInfo(p_ma_bn IN NUMBER, p_ten_bn IN NVARCHAR2 DEFAULT NULL, p_phai IN NUMBER DEFAULT NULL, p_ngay_sinh IN DATE DEFAULT NULL, p_cccd IN VARCHAR2 DEFAULT NULL, p_so_nha IN VARCHAR2 DEFAULT NULL, p_ten_duong IN NVARCHAR2 DEFAULT NULL, p_quan_huyen IN NVARCHAR2 DEFAULT NULL, p_tinh_tp IN NVARCHAR2 DEFAULT NULL, p_tien_su_benh IN CLOB DEFAULT NULL, p_tien_su_benh_gd IN CLOB DEFAULT NULL, p_di_ung_thuoc IN CLOB DEFAULT NULL) IS
        v_count NUMBER;
        v_role VARCHAR2(30);
    BEGIN
        IF p_ma_bn IS NULL THEN RAISE_APPLICATION_ERROR(-20001, 'Patient ID (MA_BN) cannot be null'); END IF;

        SELECT COUNT(*) INTO v_count FROM ADMIN_HOSPITAL.BENH_NHAN WHERE MA_BN = p_ma_bn;
        IF v_count = 0 THEN RAISE_APPLICATION_ERROR(-20001, 'Patient with ID ' || p_ma_bn || ' does not exist'); END IF;
        
        -- GET ROLE FROM SYS_CONTEXT
        SELECT granted_role into v_role
        FROM user_role_privs;

        IF v_role IS NULL THEN
            RAISE_APPLICATION_ERROR(-20001, 'Current user does not have any role assigned');
        END IF;

        -- ROLE-BASED CONDITIONAL UPDATE
        IF v_role = 'DIEU_PHOI_VIEN' THEN
            -- Can update ALL fields
            UPDATE ADMIN_HOSPITAL.BENH_NHAN
            SET TEN_BN = COALESCE(p_ten_bn, TEN_BN),
                PHAI = COALESCE(p_phai, PHAI),
                NGAY_SINH = COALESCE(p_ngay_sinh, NGAY_SINH),
                CCCD = COALESCE(p_cccd, CCCD),
                SO_NHA = COALESCE(p_so_nha, SO_NHA), 
                TEN_Duong = COALESCE(p_ten_duong, TEN_Duong), 
                QUAN_HUYEN = COALESCE(p_quan_huyen, QUAN_HUYEN), 
                TINH_TP = COALESCE(p_tinh_tp, TINH_TP),
                TIEN_SU_BENH = COALESCE(p_tien_su_benh, TIEN_SU_BENH), 
                TIEN_SU_BENH_GD = COALESCE(p_tien_su_benh_gd, TIEN_SU_BENH_GD), 
                DI_UNG_THUOC = COALESCE(p_di_ung_thuoc, DI_UNG_THUOC)
            WHERE MA_BN = p_ma_bn;
        
        ELSIF v_role = 'BAC_SI' THEN
            IF p_ten_bn IS NOT NULL OR p_phai IS NOT NULL OR p_ngay_sinh IS NOT NULL OR p_cccd IS NOT NULL OR
               p_so_nha IS NOT NULL OR p_ten_duong IS NOT NULL OR p_quan_huyen IS NOT NULL OR p_tinh_tp IS NOT NULL THEN
                RAISE_APPLICATION_ERROR(-20002, 'Role ' || v_role || ' is not authorized to update personal/address fields');
            END IF;
            -- Can ONLY update medical history fields
            UPDATE ADMIN_HOSPITAL.BENH_NHAN
            SET TIEN_SU_BENH = COALESCE(p_tien_su_benh, TIEN_SU_BENH), 
                TIEN_SU_BENH_GD = COALESCE(p_tien_su_benh_gd, TIEN_SU_BENH_GD), 
                DI_UNG_THUOC = COALESCE(p_di_ung_thuoc, DI_UNG_THUOC)
            WHERE MA_BN = p_ma_bn;
        
        ELSE
            RAISE_APPLICATION_ERROR(-20002, 'Role ' || v_role || ' is not authorized to update patient info');
        END IF;        

        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN ROLLBACK; RAISE_APPLICATION_ERROR(-20001, 'Update patient information error: ' || SQLERRM);
    END sp_UpdateBenhNhanInfo;

    PROCEDURE sp_DeleteBenhNhan(p_ma_bn IN NUMBER, p_force IN BOOLEAN DEFAULT FALSE) IS
        v_count NUMBER;
        v_hsba_count NUMBER;
    BEGIN
        IF p_ma_bn IS NULL THEN RAISE_APPLICATION_ERROR(-20001, 'Patient ID (MA_BN) cannot be null'); END IF;
        
        SELECT COUNT(*) INTO v_count FROM ADMIN_HOSPITAL.BENH_NHAN WHERE MA_BN = p_ma_bn;
        IF v_count = 0 THEN RAISE_APPLICATION_ERROR(-20001, 'Patient with ID ' || p_ma_bn || ' does not exist'); END IF;
        
        SELECT COUNT(*) INTO v_hsba_count FROM ADMIN_HOSPITAL.HSBA WHERE MA_BN = p_ma_bn;
        IF v_hsba_count > 0 AND NOT p_force THEN
            RAISE_APPLICATION_ERROR(-20001, 'Cannot delete patient with ID ' || p_ma_bn || ' because they have ' || v_hsba_count || ' medical record(s). Use p_force=TRUE to force delete.');
        END IF;
        
        IF p_force AND v_hsba_count > 0 THEN
            DELETE FROM ADMIN_HOSPITAL.DON_THUOC WHERE MA_HSBA IN (SELECT MA_HSBA FROM ADMIN_HOSPITAL.HSBA WHERE MA_BN = p_ma_bn);
            DELETE FROM ADMIN_HOSPITAL.HSBA_DV WHERE MA_HSBA IN (SELECT MA_HSBA FROM ADMIN_HOSPITAL.HSBA WHERE MA_BN = p_ma_bn);
            DELETE FROM ADMIN_HOSPITAL.HSBA WHERE MA_BN = p_ma_bn;
        END IF;
        
        DELETE FROM ADMIN_HOSPITAL.BENH_NHAN WHERE MA_BN = p_ma_bn;
        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN ROLLBACK; RAISE_APPLICATION_ERROR(-20001, 'Delete patient error: ' || SQLERRM);
    END sp_DeleteBenhNhan;

END PKG_PATIENT_INFO;
/


GRANT CREATE USER TO ADMIN_HOSPITAL;
GRANT DROP USER TO ADMIN_HOSPITAL;
GRANT BENH_NHAN TO ADMIN_HOSPITAL WITH ADMIN OPTION;

CREATE OR REPLACE PACKAGE ADMIN_HOSPITAL.PKG_PATIENT_REGISTRATION
AUTHID DEFINER
AS
    PROCEDURE sp_CreatePatientUser(
        p_identifier IN VARCHAR2, 
        p_password IN VARCHAR2, 
        p_ten_bn IN NVARCHAR2 DEFAULT 'Bệnh nhân', 
        p_phai IN NUMBER DEFAULT 0, 
        p_ngay_sinh IN DATE DEFAULT TO_DATE('1990-01-01', 'YYYY-MM-DD'), 
        p_so_nha IN VARCHAR2 DEFAULT 'none', 
        p_ten_duong IN NVARCHAR2 DEFAULT 'none', 
        p_quan_huyen IN NVARCHAR2 DEFAULT 'none', 
        p_tinh_tp IN NVARCHAR2 DEFAULT 'none'
    );
END PKG_PATIENT_REGISTRATION;
/

CREATE OR REPLACE PACKAGE BODY ADMIN_HOSPITAL.PKG_PATIENT_REGISTRATION AS

PROCEDURE sp_CreatePatientUser (
    p_identifier IN VARCHAR2, -- Used as CCCD
    p_password IN VARCHAR2,
    p_ten_bn IN NVARCHAR2 DEFAULT 'Bệnh nhân',
    p_phai IN NUMBER DEFAULT 0,
    p_ngay_sinh IN DATE DEFAULT TO_DATE('1990-01-01', 'YYYY-MM-DD'),
    p_so_nha IN VARCHAR2 DEFAULT 'none',
    p_ten_duong IN NVARCHAR2 DEFAULT 'none',
    p_quan_huyen IN NVARCHAR2 DEFAULT 'none',
    p_tinh_tp IN NVARCHAR2 DEFAULT 'none'
) 
AS 
BEGIN
    DBMS_OUTPUT.PUT_LINE('Starting patient registration for ' || p_identifier);
    -- 1. Create the database user (DDL: commits implicitly)
    EXECUTE IMMEDIATE 'CREATE USER "' || p_identifier || '" IDENTIFIED BY "' || p_password || '"';

    BEGIN
        DBMS_OUTPUT.PUT_LINE('User ' || p_identifier || ' created successfully.');
        -- 2. Insert patient record
        INSERT INTO ADMIN_HOSPITAL.BENH_NHAN (TEN_BN, PHAI, NGAY_SINH, CCCD, SO_NHA, TEN_DUONG, QUAN_HUYEN, TINH_TP)
        VALUES (p_ten_bn, p_phai, p_ngay_sinh, p_identifier, p_so_nha, p_ten_duong, p_quan_huyen, p_tinh_tp);
        
        -- 3. Grant roles and privileges (DDL: commits implicitly)
        EXECUTE IMMEDIATE 'GRANT BENH_NHAN TO "' || p_identifier || '"';
        -- EXECUTE IMMEDIATE 'GRANT CREATE SESSION TO "' || p_identifier || '"';
        -- EXECUTE IMMEDIATE 'GRANT UNLIMITED TABLESPACE TO "' || p_identifier || '"';
        
        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN
            -- If any subsequent step fails, roll back the INSERT and clean up the created user
            ROLLBACK;
            EXECUTE IMMEDIATE 'DROP USER "' || p_identifier || '" CASCADE';
            RAISE;
    END;
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001, 'Error during patient registration: ' || SQLERRM);
END sp_CreatePatientUser;

END PKG_PATIENT_REGISTRATION;
/
