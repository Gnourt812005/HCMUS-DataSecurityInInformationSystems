-- PKG_USER_MANAGEMENT - Package Specification
CREATE OR REPLACE PACKAGE ADMIN_HOSPITAL.PKG_USER_MANAGEMENT 
AUTHID DEFINER
AS
    PROCEDURE sp_CreateNewUser(P_PASSWORD IN VARCHAR2, P_ROLE IN NUMBER, P_IDENTIFIER IN VARCHAR2);
    PROCEDURE sp_GetBenhNhanWithPagination(P_PAGE IN NUMBER, P_SIZE IN NUMBER, P_SEARCH IN VARCHAR2 DEFAULT NULL, P_CURSOR OUT SYS_REFCURSOR);
    PROCEDURE sp_GetNhanVienWithPagination(P_PAGE IN NUMBER, P_SIZE IN NUMBER, P_ROLE IN NUMBER, P_SEARCH IN VARCHAR2 DEFAULT NULL, P_CURSOR OUT SYS_REFCURSOR);
    PROCEDURE sp_UpdateNhanVienHierarchy(p_username IN VARCHAR2, p_chuc_vu IN VARCHAR2, p_ma_khoa IN VARCHAR2, p_chi_nhanh IN VARCHAR2);
END PKG_USER_MANAGEMENT;
/

-- PKG_USER_MANAGEMENT - Package Body
CREATE OR REPLACE PACKAGE BODY ADMIN_HOSPITAL.PKG_USER_MANAGEMENT AS

PROCEDURE sp_CreateNewUser (
    P_PASSWORD IN VARCHAR2,
    P_ROLE IN NUMBER,  -- 0 for điều phối viên, 1 for bác sĩ, 2 for kỹ thuật viên, 3 for bệnh nhân
    P_IDENTIFIER IN VARCHAR2 -- Used as CCCD/username
) 
AS 
    v_cccd VARCHAR2(100);
BEGIN
    IF P_ROLE = 3 THEN
        v_cccd := 'bn' || P_IDENTIFIER;
    ELSE
        v_cccd := 'nv' || P_IDENTIFIER;
    END IF;

    EXECUTE IMMEDIATE 'CREATE USER ' || v_cccd || ' IDENTIFIED BY "' || P_PASSWORD || '"';

    BEGIN
        IF P_ROLE = 0 THEN
            INSERT INTO ADMIN_HOSPITAL.NHAN_VIEN (HO_TEN, PHAI, NGAY_SINH, CCCD, QUE_QUAN, SO_DT, VAI_TRO, CHUYEN_KHOA)
            VALUES ('Điều phối viên', 0, TO_DATE('1990-01-01', 'YYYY-MM-DD'), P_IDENTIFIER, 'Unknown', '0000000000', 0, 'Điều phối');
            EXECUTE IMMEDIATE 'GRANT DIEU_PHOI_VIEN TO ' || v_cccd;
        ELSIF P_ROLE = 1 THEN
            INSERT INTO ADMIN_HOSPITAL.NHAN_VIEN (HO_TEN, PHAI, NGAY_SINH, CCCD, QUE_QUAN, SO_DT, VAI_TRO, CHUYEN_KHOA)
            VALUES ('Bác sĩ', 0, TO_DATE('1990-01-01', 'YYYY-MM-DD'), P_IDENTIFIER, 'Unknown', '0000000000', 1, 'Chuyên khoa');
            EXECUTE IMMEDIATE 'GRANT BAC_SI TO ' || v_cccd;
        ELSIF P_ROLE = 2 THEN
            INSERT INTO ADMIN_HOSPITAL.NHAN_VIEN (HO_TEN, PHAI, NGAY_SINH, CCCD, QUE_QUAN, SO_DT, VAI_TRO, CHUYEN_KHOA)
            VALUES ('Kỹ thuật viên', 0, TO_DATE('1990-01-01', 'YYYY-MM-DD'), P_IDENTIFIER, 'Unknown', '0000000000', 2, 'Kỹ thuật');
            EXECUTE IMMEDIATE 'GRANT KY_THUAT_VIEN TO ' || v_cccd;
        ELSIF P_ROLE = 3 THEN
            INSERT INTO ADMIN_HOSPITAL.BENH_NHAN (TEN_BN, PHAI, NGAY_SINH, CCCD, SO_NHA, TEN_DUONG, QUAN_HUYEN, TINH_TP)
            VALUES ('Bệnh nhân', 0, TO_DATE('1990-01-01', 'YYYY-MM-DD'), P_IDENTIFIER, '01', 'Đường A', 'Quận B', 'Tỉnh C');
            EXECUTE IMMEDIATE 'GRANT BENH_NHAN TO ' || v_cccd;
        ELSE
            RAISE_APPLICATION_ERROR(-20001, 'Invalid role: ' || P_ROLE);
        END IF;
        EXECUTE IMMEDIATE 'GRANT CREATE SESSION TO ' || v_cccd;
        EXECUTE IMMEDIATE 'GRANT UNLIMITED TABLESPACE TO ' || v_cccd;
        
        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN
            ROLLBACK;
            EXECUTE IMMEDIATE 'DROP USER ' || v_cccd || ' CASCADE';
            RAISE;
    END;
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001, 'Error creating user: ' || SQLERRM);
END sp_CreateNewUser;

PROCEDURE sp_GetBenhNhanWithPagination(
    P_PAGE IN NUMBER, 
    P_SIZE IN NUMBER, 
    P_SEARCH IN VARCHAR2 DEFAULT NULL, 
    P_CURSOR OUT SYS_REFCURSOR
)
AS
    V_OFFSET NUMBER;
    V_SEARCH_PARAM VARCHAR2(200);
BEGIN
    IF P_PAGE IS NULL OR P_PAGE < 1 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Page number must be greater than 0');
    END IF;
    
    IF P_SIZE IS NULL OR P_SIZE < 1 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Page size must be greater than 0');
    END IF;
    
    V_OFFSET := (P_PAGE - 1) * P_SIZE;
    V_SEARCH_PARAM := CASE 
                        WHEN P_SEARCH IS NOT NULL 
                        THEN '%' || UPPER(P_SEARCH) || '%' 
                        ELSE '%' 
                      END;
    
    OPEN P_CURSOR FOR
        SELECT * FROM (
            SELECT
                MA_BN,
                TEN_BN,
                PHAI,
                NGAY_SINH,
                CCCD,
                SO_NHA,
                TEN_Duong,
                QUAN_HUYEN,
                TINH_TP,
                ROW_NUMBER() OVER (ORDER BY MA_BN DESC) AS RN,
                COUNT(*) OVER () AS TOTAL_COUNT
            FROM ADMIN_HOSPITAL.BENH_NHAN
            WHERE (P_SEARCH IS NULL 
                   OR UPPER(TEN_BN) LIKE V_SEARCH_PARAM
                   OR CCCD LIKE V_SEARCH_PARAM)
        )
        WHERE RN > V_OFFSET AND RN <= (V_OFFSET + P_SIZE)
        ORDER BY RN;
        
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001, 'Get BenhNhan with pagination error: ' || SQLERRM);
END sp_GetBenhNhanWithPagination;

PROCEDURE sp_GetNhanVienWithPagination(
    P_PAGE IN NUMBER,
    P_SIZE IN NUMBER,
    P_ROLE IN NUMBER,
    P_SEARCH IN VARCHAR2 DEFAULT NULL,
    P_CURSOR OUT SYS_REFCURSOR
) 
AS
    V_OFFSET NUMBER;
    V_SEARCH_PARAM VARCHAR2(200);
BEGIN
    IF P_PAGE IS NULL OR P_PAGE < 1 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Page number must be greater than 0');
    END IF;
    
    IF P_SIZE IS NULL OR P_SIZE < 1 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Page size must be greater than 0');
    END IF;
    
    V_OFFSET := (P_PAGE - 1) * P_SIZE;
    V_SEARCH_PARAM := CASE 
                        WHEN P_SEARCH IS NOT NULL 
                        THEN '%' || UPPER(P_SEARCH) || '%' 
                        ELSE '%' 
                      END;
    
    OPEN P_CURSOR FOR
        SELECT * FROM (
            SELECT
                MA_NV,
                HO_TEN,
                PHAI,
                NGAY_SINH,
                CCCD,
                VAI_TRO,
                CHUYEN_KHOA,
                QUE_QUAN,
                SO_DT,
                CHUC_VU,
                MA_KHOA,
                CHI_NHANH,
                ROW_NUMBER() OVER (ORDER BY MA_NV DESC) AS RN,
                COUNT(*) OVER () AS TOTAL_COUNT
            FROM ADMIN_HOSPITAL.NHAN_VIEN
            WHERE (P_SEARCH IS NULL 
                   OR UPPER(HO_TEN) LIKE V_SEARCH_PARAM
                   OR CCCD LIKE V_SEARCH_PARAM)
              AND (P_ROLE IS NULL OR VAI_TRO = P_ROLE)
        )
        WHERE RN > V_OFFSET AND RN <= (V_OFFSET + P_SIZE)
        ORDER BY RN;
        
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001, 'Get NhanVien with pagination error: ' || SQLERRM);
END sp_GetNhanVienWithPagination;

PROCEDURE sp_UpdateNhanVienHierarchy(
    p_username  IN VARCHAR2, 
    p_chuc_vu    IN VARCHAR2,
    p_ma_khoa      IN VARCHAR2,
    p_chi_nhanh        IN VARCHAR2
) 
AS
    v_label_string VARCHAR2(100);
    v_count        NUMBER;
BEGIN
    IF p_chuc_vu NOT IN ('GD', 'LD', 'NV') THEN
        RAISE_APPLICATION_ERROR(-20010, 'Invalid input');
    END IF;

    IF p_ma_khoa NOT IN ('TH', 'TK', 'TM') THEN
        RAISE_APPLICATION_ERROR(-20011, 'Invalid input');
    END IF;

    IF p_chi_nhanh NOT IN ('HCM', 'HP', 'HN') THEN
        RAISE_APPLICATION_ERROR(-20012, 'Invalid input');
    END IF;

    SELECT COUNT(*) INTO v_count FROM ALL_USERS WHERE USERNAME = UPPER(p_username);
    IF v_count = 0 THEN
        RAISE_APPLICATION_ERROR(-20013, 'Invalid input');
    END IF;

    UPDATE ADMIN_HOSPITAL.NHAN_VIEN 
    SET CHUC_VU = p_chuc_vu,
        MA_KHOA = p_ma_khoa,
        CHI_NHANH = p_chi_nhanh
    WHERE CCCD = p_username;

    v_label_string := p_chuc_vu || ':' || p_ma_khoa || ':' || p_chi_nhanh;

    SA_USER_ADMIN.SET_USER_LABELS (
        policy_name => 'ACCESS_THONGBAO',
        user_name   => UPPER(p_username),
        max_read_label => v_label_string
    );

    COMMIT;
    
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20003, 'Error updating NhanVien: ' || SQLERRM);
END sp_UpdateNhanVienHierarchy;

END PKG_USER_MANAGEMENT;
/
