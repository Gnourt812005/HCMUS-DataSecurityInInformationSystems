ALTER SESSION SET CURRENT_SCHEMA = ADMIN_HOSPITAL;

--- Procedure for create new user and sync with table BENH_NHAN or NHAN_VIEN
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.CREATE_NEW_USER (
    P_PASSWORD IN VARCHAR2,
    P_ROLE IN NUMBER,  -- 0 for điều phối viên, 1 for bác sĩ, 2 for kỹ thuật viên, 3 for bệnh nhân
    P_IDENTIFIER IN VARCHAR2 -- Used as CCCD/username
) AUTHID CURRENT_USER
AS 
    v_cccd VARCHAR2(100);
BEGIN
    IF P_ROLE = 3 THEN
        v_cccd := 'bn' || P_IDENTIFIER;
    ELSE
        v_cccd := 'nv' || P_IDENTIFIER;
    END IF;

    EXECUTE IMMEDIATE 'CREATE USER ' || v_cccd || ' IDENTIFIED BY "' || P_PASSWORD || '"';

    IF P_ROLE = 0 THEN
        INSERT INTO ADMIN_HOSPITAL.NHAN_VIEN (HO_TEN, PHAI, NGAY_SINH, CCCD, QUE_QUAN, SO_DT, VAI_TRO, CHUYEN_KHOA)
        VALUES (N'Điều phối viên', 0, TO_DATE('1990-01-01', 'YYYY-MM-DD'), P_IDENTIFIER, 'Unknown', '0000000000', 0, N'Điều phối');
        EXECUTE IMMEDIATE 'GRANT DIEU_PHOI_VIEN TO ' || v_cccd;
    ELSIF P_ROLE = 1 THEN
        INSERT INTO ADMIN_HOSPITAL.NHAN_VIEN (HO_TEN, PHAI, NGAY_SINH, CCCD, QUE_QUAN, SO_DT, VAI_TRO, CHUYEN_KHOA)
        VALUES (N'Bác sĩ', 0, TO_DATE('1990-01-01', 'YYYY-MM-DD'), P_IDENTIFIER, 'Unknown', '0000000000', 1, N'Chuyên khoa');
        EXECUTE IMMEDIATE 'GRANT BAC_SI TO ' || v_cccd;
    ELSIF P_ROLE = 2 THEN
        INSERT INTO ADMIN_HOSPITAL.NHAN_VIEN (HO_TEN, PHAI, NGAY_SINH, CCCD, QUE_QUAN, SO_DT, VAI_TRO, CHUYEN_KHOA)
        VALUES (N'Kỹ thuật viên', 0, TO_DATE('1990-01-01', 'YYYY-MM-DD'), P_IDENTIFIER, 'Unknown', '0000000000', 2, N'Kỹ thuật');
        EXECUTE IMMEDIATE 'GRANT KY_THUAT_VIEN TO ' || v_cccd;
    ELSIF P_ROLE = 3 THEN
        INSERT INTO ADMIN_HOSPITAL.BENH_NHAN (TEN_BN, PHAI, NGAY_SINH, CCCD, SO_NHA, TEN_DUONG, QUAN_HUYEN, TINH_TP)
        VALUES (N'Bệnh nhân', 0, TO_DATE('1990-01-01', 'YYYY-MM-DD'), P_IDENTIFIER, '01', N'Đường A', N'Quận B', N'Tỉnh C');
        EXECUTE IMMEDIATE 'GRANT BENH_NHAN TO ' || v_cccd;
    ELSE
        RAISE_APPLICATION_ERROR(-20001, 'Invalid role: ' || P_ROLE);
    END IF;
    EXECUTE IMMEDIATE 'GRANT CREATE SESSION TO ' || v_cccd;
    EXECUTE IMMEDIATE 'GRANT UNLIMITED TABLESPACE TO ' || v_cccd;

    
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001, 'Error creating user: ' || SQLERRM);
END;
/

CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_UpdateUserHierarchyAndLabel (
    p_username  IN VARCHAR2, 
    p_chucvu    IN VARCHAR2,
    p_khoa      IN VARCHAR2,
    p_cn        IN VARCHAR2
) 
AUTHID CURRENT_USER AS
    v_label_string VARCHAR2(100);
    v_count        NUMBER;
BEGIN
    IF p_chucvu NOT IN ('GD', 'LD', 'NV') THEN
        RAISE_APPLICATION_ERROR(-20010, 'Invalid input');
    END IF;

    IF p_khoa NOT IN ('TH', 'TK', 'TM') THEN
        RAISE_APPLICATION_ERROR(-20011, 'Invalid input');
    END IF;

    IF p_cn NOT IN ('HCM', 'HP', 'HN') THEN
        RAISE_APPLICATION_ERROR(-20012, 'Invalid input');
    END IF;

    SELECT COUNT(*) INTO v_count FROM ALL_USERS WHERE USERNAME = UPPER(p_username);
    IF v_count = 0 THEN
        RAISE_APPLICATION_ERROR(-20013, 'Invalid input');
    END IF;

    UPDATE NHAN_VIEN 
    SET CHUC_VU = p_chucvu,
        MA_KHOA = p_khoa,
        CHI_NHANH = p_cn
    WHERE CCCD = p_username;

    v_label_string := p_chucvu || ':' || p_khoa || ':' || p_cn;

    SA_USER_ADMIN.SET_USER_LABELS (
        policy_name => 'ACCESS_THONGBAO',
        user_name   => UPPER(p_username),
        max_read_label => v_label_string
    );

    COMMIT;
    
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20003, 'Error creating BENH_NHAN: ' || SQLERRM);
END;
/