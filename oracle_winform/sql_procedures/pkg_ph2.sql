--- =================================================
-- Package Audit
-- =================================================
CREATE OR REPLACE PACKAGE ADMIN_HOSPITAL.PKG_AUDIT
AUTHID CURRENT_USER
AS
    PROCEDURE sp_GetAuditTrailWithPagination(
        p_page_number   IN NUMBER,
        p_page_size     IN NUMBER,
        p_search_text   IN NVARCHAR2 DEFAULT NULL,
        p_search_date   IN NVARCHAR2 DEFAULT NULL,
        p_cursor        OUT SYS_REFCURSOR
    );
    
    PROCEDURE sp_GetAuditOptsWithPagination(
        p_page_number   IN NUMBER,
        p_page_size     IN NUMBER,
        p_search_text   IN NVARCHAR2 DEFAULT NULL,
        p_cursor        OUT SYS_REFCURSOR
    );

    PROCEDURE sp_GetFGAAuditTrailWithPagination(
        p_page_number   IN NUMBER,
        p_page_size     IN NUMBER,
        p_search_text   IN NVARCHAR2 DEFAULT NULL,
        p_search_date   IN NVARCHAR2 DEFAULT NULL,
        p_cursor        OUT SYS_REFCURSOR
    );
END PKG_AUDIT;
/

-- PKG_AUDIT - Package Body
CREATE OR REPLACE PACKAGE BODY ADMIN_HOSPITAL.PKG_AUDIT 
AS
PROCEDURE sp_GetAuditTrailWithPagination(
    p_page_number   IN NUMBER,
    p_page_size     IN NUMBER,
    p_search_text   IN NVARCHAR2 DEFAULT NULL,
    p_search_date   IN NVARCHAR2 DEFAULT NULL,
    p_cursor        OUT SYS_REFCURSOR
) AS
    v_offset        NUMBER;
    v_search_param  NVARCHAR2(200);
BEGIN
    IF p_page_number IS NULL OR p_page_number < 1 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Page number must be greater than 0');
    END IF;
    
    IF p_page_size IS NULL OR p_page_size < 1 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Page size must be greater than 0');
    END IF;
    
    v_offset := (p_page_number - 1) * p_page_size;
    v_search_param := '%' || UPPER(p_search_text) || '%';
    
    OPEN p_cursor FOR
        SELECT * FROM (
            SELECT
                SESSIONID,
                USERNAME,
                TIMESTAMP,
                OWNER,
                OBJ_NAME,
                ACTION_NAME,
                ROW_NUMBER() OVER (ORDER BY TIMESTAMP DESC) AS RN,
                COUNT(*) OVER () AS TOTAL_COUNT
            FROM SYS.DBA_AUDIT_TRAIL
            WHERE (p_search_text IS NULL 
                   OR UPPER(USERNAME) LIKE v_search_param
                   OR UPPER(OBJ_NAME) LIKE v_search_param
                   OR UPPER(ACTION_NAME) LIKE v_search_param)
                   AND (p_search_date IS NULL OR TO_CHAR(TIMESTAMP, 'YYYY-MM-DD') = p_search_date)
                   and OWNER = 'ADMIN_HOSPITAL'
        )
        WHERE RN > v_offset AND RN <= (v_offset + p_page_size)
        ORDER BY RN;
        
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-30001, 'Get audit trail with pagination error: ' || SQLERRM);
END sp_GetAuditTrailWithPagination;

-- PROCEDURE lấy danh sách Audit Options với phân trang và tìm kiếm
PROCEDURE sp_GetAuditOptsWithPagination(
    p_page_number   IN NUMBER,
    p_page_size     IN NUMBER,
    p_search_text   IN NVARCHAR2 DEFAULT NULL,
    p_cursor        OUT SYS_REFCURSOR
) AS
    v_offset        NUMBER;
    v_search_param  NVARCHAR2(200);
BEGIN
    -- 1. Kiểm tra tham số đầu vào
    IF p_page_number IS NULL OR p_page_number < 1 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Page number must be greater than 0');
    END IF;
    
    IF p_page_size IS NULL OR p_page_size < 1 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Page size must be greater than 0');
    END IF;
    
    -- 2. Tính toán phân trang và tham số tìm kiếm
    v_offset := (p_page_number - 1) * p_page_size;
    v_search_param := '%' || UPPER(p_search_text) || '%';
    
    -- 3. Mở Cursor trả về dữ liệu
    OPEN p_cursor FOR
        SELECT * FROM (
            SELECT
                OWNER,
                OBJECT_NAME,
                OBJECT_TYPE,
                SEL, UPD, INS, DEL, GRA, -- Các cột audit chính
                ALT, AUD, COM, IND, LOC, REN, EXE, CRE, REA, WRI, FBK,
                ROW_NUMBER() OVER (ORDER BY OWNER, OBJECT_NAME) AS RN,
                COUNT(*) OVER () AS TOTAL_COUNT
            FROM SYS.DBA_OBJ_AUDIT_OPTS
            WHERE (p_search_text IS NULL 
                   OR UPPER(OWNER) LIKE v_search_param
                   OR UPPER(OBJECT_NAME) LIKE v_search_param
                   OR UPPER(OBJECT_TYPE) LIKE v_search_param)
                  and OWNER = 'ADMIN_HOSPITAL'
        )
        WHERE RN > v_offset AND RN <= (v_offset + p_page_size)
        ORDER BY RN;
        
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-30001, 'Get standard audit with pagination error: ' || SQLERRM);
END sp_GetAuditOptsWithPagination;

-- PROCEDURE lấy danh sách FGA Audit Trail với phân trang và tìm kiếm
PROCEDURE sp_GetFGAAuditTrailWithPagination(
    p_page_number   IN NUMBER,
    p_page_size     IN NUMBER,
    p_search_text   IN NVARCHAR2 DEFAULT NULL,
    p_search_date   IN NVARCHAR2 DEFAULT NULL,
    p_cursor        OUT SYS_REFCURSOR
) AS
    v_offset        NUMBER;
    v_search_param  NVARCHAR2(200);
BEGIN
    IF p_page_number IS NULL OR p_page_number < 1 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Page number must be greater than 0');
    END IF;
    
    IF p_page_size IS NULL OR p_page_size < 1 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Page size must be greater than 0');
    END IF;
    
    v_offset := (p_page_number - 1) * p_page_size;
    v_search_param := '%' || UPPER(p_search_text) || '%';
    
    OPEN p_cursor FOR
        SELECT * FROM (
            SELECT
                DB_USER,
                POLICY_NAME,
                OBJECT_SCHEMA,
                OBJECT_NAME,
                STATEMENT_TYPE,
                SQL_TEXT,
                TIMESTAMP,
                ROW_NUMBER() OVER (ORDER BY TIMESTAMP DESC) AS RN,
                COUNT(*) OVER () AS TOTAL_COUNT
            FROM SYS.DBA_FGA_AUDIT_TRAIL
            WHERE (p_search_text IS NULL 
                   OR UPPER(DB_USER) LIKE v_search_param
                   OR UPPER(OBJECT_NAME) LIKE v_search_param
                   OR UPPER(POLICY_NAME) LIKE v_search_param
                   OR UPPER(SQL_TEXT) LIKE v_search_param)
                   AND (p_search_date IS NULL OR TO_CHAR(TIMESTAMP, 'YYYY-MM-DD') = p_search_date)
                   AND OBJECT_SCHEMA = 'ADMIN_HOSPITAL'
        )
        WHERE RN > v_offset AND RN <= (v_offset + p_page_size)
        ORDER BY RN;
        
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-30001, 'Get FGA audit trail with pagination error: ' || SQLERRM);
END sp_GetFGAAuditTrailWithPagination;

END PKG_AUDIT;
/

--- =================================================
-- Package Nhan Vien
-- =================================================
-- PKG_EMPLOYEE_INFO - Package Specification
CREATE OR REPLACE PACKAGE ADMIN_HOSPITAL.PKG_EMPLOYEE_INFO 
AUTHID CURRENT_USER
AS
    PROCEDURE sp_GetNhanVienPersonalInfo(p_cursor OUT SYS_REFCURSOR);
    PROCEDURE sp_UpdateNhanVienPersonalInfo(p_que_quan IN NVARCHAR2 DEFAULT NULL, p_so_dt IN VARCHAR2 DEFAULT NULL);
END PKG_EMPLOYEE_INFO;
/

-- PKG_EMPLOYEE_INFO - Package Body
CREATE OR REPLACE PACKAGE BODY ADMIN_HOSPITAL.PKG_EMPLOYEE_INFO AS

    PROCEDURE sp_GetNhanVienPersonalInfo(p_cursor OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_cursor FOR
            SELECT MA_NV, HO_TEN, PHAI, NGAY_SINH, CCCD, QUE_QUAN, SO_DT, VAI_TRO, CHUYEN_KHOA
            FROM ADMIN_HOSPITAL.NhanVien_Xem_TTCaNhan;
    EXCEPTION
        WHEN OTHERS THEN RAISE_APPLICATION_ERROR(-20001, 'Get employee personal info error: ' || SQLERRM);
    END sp_GetNhanVienPersonalInfo;

    PROCEDURE sp_UpdateNhanVienPersonalInfo(p_que_quan IN NVARCHAR2 DEFAULT NULL, p_so_dt IN VARCHAR2 DEFAULT NULL) IS
        v_count NUMBER;
    BEGIN
        SELECT COUNT(*) INTO v_count FROM ADMIN_HOSPITAL.NhanVien_Xem_TTCaNhan;
        IF v_count = 0 THEN RAISE_APPLICATION_ERROR(-20001, 'Employee not found'); END IF;
        
        UPDATE ADMIN_HOSPITAL.NhanVien_Xem_TTCaNhan
        SET QUE_QUAN = COALESCE(p_que_quan, QUE_QUAN), SO_DT = COALESCE(p_so_dt, SO_DT);
        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN ROLLBACK; RAISE_APPLICATION_ERROR(-20001, 'Update employee info error: ' || SQLERRM);
    END sp_UpdateNhanVienPersonalInfo;

END PKG_EMPLOYEE_INFO;
/


--- =================================================
-- Package HSBA_DV
-- =================================================
-- PKG_MEDICAL_SERVICES_TECHNICIAN - Package Specification (an.sql procedures)
CREATE OR REPLACE PACKAGE ADMIN_HOSPITAL.PKG_HSBA_DV
AUTHID CURRENT_USER
AS
    PROCEDURE sp_GetHSBADV_KTVWithPagination(p_page_number IN NUMBER, p_page_size IN NUMBER, p_search_text IN VARCHAR2 DEFAULT NULL, p_cursor OUT SYS_REFCURSOR);
    PROCEDURE sp_GetHSBADV_Detail(p_ma_hsba IN NUMBER, p_cursor OUT SYS_REFCURSOR);
    PROCEDURE sp_UpdateKetQuaHsbaDv(p_ma_hsba IN NUMBER, p_loai_dv IN NVARCHAR2, p_ngay_dv IN DATE, p_ket_qua IN CLOB);
    PROCEDURE sp_UpdateMaKtvHsbaDv(p_ma_hsba IN NUMBER, p_loai_dv IN NVARCHAR2, p_ngay_dv IN DATE, p_ma_ktv IN NUMBER);
    PROCEDURE sp_InsertHsbaDv(p_ma_hsba IN NUMBER, p_loai_dv IN NVARCHAR2, p_ngay_dv IN DATE, p_ma_ktv IN NUMBER);
    PROCEDURE sp_DeleteHsbaDv(p_ma_hsba IN NUMBER, p_loai_dv IN NVARCHAR2, p_ngay_dv IN DATE);
END PKG_HSBA_DV;
/

-- PKG_HSBA_DV - Package Body
CREATE OR REPLACE PACKAGE BODY ADMIN_HOSPITAL.PKG_HSBA_DV AS

PROCEDURE sp_GetHSBADV_KTVWithPagination(
    p_page_number   IN NUMBER,
    p_page_size     IN NUMBER,
    p_search_text   IN VARCHAR2 DEFAULT NULL,
    p_cursor        OUT SYS_REFCURSOR
)
AS
    v_offset        NUMBER;
    v_search_param  VARCHAR2(200);
    v_sql           VARCHAR2(2000);
    v_is_ktv        NUMBER := 0;
BEGIN
    IF p_page_number IS NULL OR p_page_number < 1 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Page number must be greater than 0');
    END IF;

    IF p_page_size IS NULL OR p_page_size < 1 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Page size must be greater than 0');
    END IF;

    v_offset := (p_page_number - 1) * p_page_size;

    v_search_param := CASE
                        WHEN p_search_text IS NOT NULL
                        THEN '%' || UPPER(p_search_text) || '%'
                        ELSE '%'
                      END;
    
    -- Kiểm tra role của session hiện tại (SESSION_ROLES không cần grant thêm)
    SELECT COUNT(*) INTO v_is_ktv
    FROM SESSION_ROLES
    WHERE ROLE = 'KY_THUAT_VIEN';

    IF v_is_ktv > 0 THEN
        v_sql := 'SELECT * FROM (
                    SELECT
                        MA_HSBA, LOAI_DV, NGAY_DV, MA_KTV, KET_QUA,
                        ROW_NUMBER() OVER (ORDER BY NGAY_DV DESC, MA_HSBA DESC) AS RN,
                        COUNT(*) OVER () AS TOTAL_COUNT
                    FROM ADMIN_HOSPITAL.V_HSBA_DV_KTV
                    WHERE (:1 IS NULL OR UPPER(LOAI_DV) LIKE :2)
                )
                WHERE RN > :3 AND RN <= (:4 + :5)
                ORDER BY RN';
    ELSE
        v_sql := 'SELECT * FROM (
                    SELECT
                        MA_HSBA, LOAI_DV, NGAY_DV, MA_KTV, KET_QUA,
                        ROW_NUMBER() OVER (ORDER BY NGAY_DV DESC, MA_HSBA DESC) AS RN,
                        COUNT(*) OVER () AS TOTAL_COUNT
                    FROM ADMIN_HOSPITAL.HSBA_DV
                    WHERE (:1 IS NULL OR UPPER(LOAI_DV) LIKE :2)
                )
                WHERE RN > :3 AND RN <= (:4 + :5)
                ORDER BY RN';
    END IF;


    OPEN p_cursor FOR v_sql USING p_search_text, v_search_param, v_offset, v_offset, p_page_size;
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001, 'Error fetching data: ' || SQLERRM);
END sp_GetHSBADV_KTVWithPagination;

PROCEDURE sp_GetHSBADV_Detail(
    p_ma_hsba   IN NUMBER,
    p_cursor    OUT SYS_REFCURSOR
)
AS
    v_sql       VARCHAR2(1000);
    v_is_ktv    NUMBER := 0;
BEGIN
    IF p_ma_hsba IS NULL THEN
        RAISE_APPLICATION_ERROR(-20001, 'Lỗi: Thiếu thông tin định danh (Mã HSBA).');
    END IF;

    -- Kiểm tra role của session hiện tại (SESSION_ROLES không cần grant thêm)
    SELECT COUNT(*) INTO v_is_ktv
    FROM SESSION_ROLES
    WHERE ROLE = 'KY_THUAT_VIEN';

    IF v_is_ktv > 0 THEN
        -- KTV: query qua view, chỉ thấy record của mình
        v_sql := 'SELECT MA_HSBA, LOAI_DV, NGAY_DV, MA_KTV, KET_QUA
                  FROM ADMIN_HOSPITAL.V_HSBA_DV_KTV
                  WHERE MA_HSBA = :1';
    ELSE
        -- Các role khác: query trực tiếp từ bảng, VPD tự áp dụng
        v_sql := 'SELECT MA_HSBA, LOAI_DV, NGAY_DV, MA_KTV, KET_QUA
                  FROM ADMIN_HOSPITAL.HSBA_DV
                  WHERE MA_HSBA = :1';
    END IF;

    OPEN p_cursor FOR v_sql USING p_ma_hsba;

EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001, 'Lỗi hệ thống khi lấy chi tiết dịch vụ: ' || SQLERRM);
END sp_GetHSBADV_Detail;

PROCEDURE sp_UpdateKetQuaHsbaDv(
    p_ma_hsba   IN NUMBER,
    p_loai_dv   IN NVARCHAR2,
    p_ngay_dv   IN DATE,
    p_ket_qua   IN CLOB
)
AS
    v_sql       VARCHAR2(2000);
BEGIN
    IF p_ma_hsba IS NULL OR p_loai_dv IS NULL OR p_ngay_dv IS NULL THEN
        RAISE_APPLICATION_ERROR(-20001, 'Primary key fields cannot be null');
    END IF;

    v_sql := 'UPDATE ADMIN_HOSPITAL.V_HSBA_DV_KTV SET KET_QUA = :1 
              WHERE MA_HSBA = :2 AND LOAI_DV = :3 AND TRUNC(NGAY_DV) = TRUNC(CAST(:4 AS DATE))';

    EXECUTE IMMEDIATE v_sql USING p_ket_qua, p_ma_hsba, p_loai_dv, p_ngay_dv;

    IF SQL%ROWCOUNT = 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Record not found or access denied on View.');
    END IF;
    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20001, 'Error updating KET_QUA: ' || SQLERRM);
END sp_UpdateKetQuaHsbaDv;

PROCEDURE sp_UpdateMaKtvHsbaDv(
    p_ma_hsba   IN NUMBER,
    p_loai_dv   IN NVARCHAR2,
    p_ngay_dv   IN DATE,
    p_ma_ktv    IN NUMBER
)
AS
    v_sql       VARCHAR2(2000);
    v_vai_tro   NUMBER;
BEGIN
    IF p_ma_hsba IS NULL OR p_loai_dv IS NULL OR p_ngay_dv IS NULL THEN
        RAISE_APPLICATION_ERROR(-20001, 'Primary key fields cannot be null');
    END IF;

    IF p_ma_ktv IS NULL THEN
        RAISE_APPLICATION_ERROR(-20001, 'Ma KTV cannot be null');
    END IF;

    -- Kiểm tra nhân viên được chỉ định có phải KTV (VAI_TRO = 2) không
    BEGIN
        EXECUTE IMMEDIATE
            'SELECT VAI_TRO FROM ADMIN_HOSPITAL.NHAN_VIEN WHERE MA_NV = :1'
            INTO v_vai_tro USING p_ma_ktv;
    EXCEPTION
        WHEN NO_DATA_FOUND THEN
            RAISE_APPLICATION_ERROR(-20001, 'Nhan vien MA_KTV = ' || p_ma_ktv || ' khong ton tai.');
    END;

    IF v_vai_tro != 2 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Nhan vien MA_KTV = ' || p_ma_ktv || ' khong phai Ky thuat vien (VAI_TRO = 2).');
    END IF;

    v_sql := 'UPDATE ADMIN_HOSPITAL.HSBA_DV SET MA_KTV = :1
              WHERE MA_HSBA = :2 AND LOAI_DV = :3 AND TRUNC(NGAY_DV) = TRUNC(:4)';

    EXECUTE IMMEDIATE v_sql USING p_ma_ktv, p_ma_hsba, p_loai_dv, p_ngay_dv;

    IF SQL%ROWCOUNT = 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Record not found.');
    END IF;
    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20001, 'Error updating MA_KTV: ' || SQLERRM);
END sp_UpdateMaKtvHsbaDv;

PROCEDURE sp_InsertHsbaDv(
    p_ma_hsba IN NUMBER,
    p_loai_dv IN NVARCHAR2,
    p_ngay_dv IN DATE,
    p_ma_ktv IN NUMBER
)
AS
    v_sql VARCHAR2(2000);
BEGIN
    IF p_ma_hsba IS NULL OR p_loai_dv IS NULL OR p_ngay_dv IS NULL THEN
        RAISE_APPLICATION_ERROR(-20001, 'All insert fields are required and cannot be null.');
    END IF;
    v_sql := 'INSERT INTO ADMIN_HOSPITAL.HSBA_DV (MA_HSBA, LOAI_DV, NGAY_DV, MA_KTV) VALUES (:1, :2, :3, :4)';
    EXECUTE IMMEDIATE v_sql USING p_ma_hsba, p_loai_dv, p_ngay_dv, p_ma_ktv;
    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20001, 'Error inserting HSBA_DV: ' || SQLERRM);
END sp_InsertHsbaDv;

PROCEDURE sp_DeleteHsbaDv(
    p_ma_hsba IN NUMBER,
    p_loai_dv IN NVARCHAR2,
    p_ngay_dv IN DATE
)
AS
    v_sql VARCHAR2(2000);
BEGIN
    IF p_ma_hsba IS NULL OR p_loai_dv IS NULL OR p_ngay_dv IS NULL THEN
        RAISE_APPLICATION_ERROR(-20001, 'Primary key fields cannot be null for deletion.');
    END IF;

    v_sql := 'DELETE FROM ADMIN_HOSPITAL.HSBA_DV WHERE MA_HSBA = :1 AND LOAI_DV = :2 AND NGAY_DV = :3';
    EXECUTE IMMEDIATE v_sql USING p_ma_hsba, p_loai_dv, p_ngay_dv;
    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20001, 'Error deleting HSBA_DV: ' || SQLERRM);
END sp_DeleteHsbaDv;

END PKG_HSBA_DV;
/


--- =================================================
-- Package HSBA
-- =================================================
-- PKG_MEDICAL_RECORD - Package Specification (dat.sql procedures)
CREATE OR REPLACE PACKAGE ADMIN_HOSPITAL.PKG_MEDICAL_RECORD 
AUTHID CURRENT_USER
AS
    PROCEDURE sp_InsertHSBA(P_MA_BN IN NUMBER, P_NGAY IN DATE, P_CHAN_DOAN IN CLOB, P_DIEU_TRI IN CLOB, P_MA_BS IN NUMBER, P_MA_KHOA IN VARCHAR2, P_KET_LUAN IN CLOB, O_MA_HSBA OUT NUMBER);
    PROCEDURE sp_GetHSBAWithPagination(P_PAGE_NUMBER IN NUMBER, P_PAGE_SIZE IN NUMBER, P_SEARCH_TEXT IN VARCHAR2 DEFAULT NULL, P_SEARCH_DATE IN VARCHAR2 DEFAULT NULL, P_CURSOR OUT SYS_REFCURSOR);
    PROCEDURE sp_UpdateHSBA(P_MA_HSBA NUMBER, P_CHAN_DOAN CLOB, P_DIEU_TRI CLOB, P_KET_LUAN CLOB);
    PROCEDURE sp_GetHSBAById(P_MA_HSBA IN NUMBER, P_CURSOR OUT SYS_REFCURSOR);
    PROCEDURE sp_DeleteHSBA(P_MA_HSBA IN NUMBER, P_FORCE IN NUMBER DEFAULT 0);
    PROCEDURE sp_AllocateDoctor(P_MA_HSBA IN NUMBER, P_MA_BS IN NUMBER, P_MA_KHOA IN VARCHAR2);
END PKG_MEDICAL_RECORD;
/

-- PKG_MEDICAL_RECORD - Package Body
CREATE OR REPLACE PACKAGE BODY ADMIN_HOSPITAL.PKG_MEDICAL_RECORD AS

PROCEDURE sp_InsertHSBA(
    P_MA_BN IN NUMBER,
    P_NGAY IN DATE,
    P_CHAN_DOAN IN CLOB,
    P_DIEU_TRI IN CLOB,
    P_MA_BS IN NUMBER,
    P_MA_KHOA IN VARCHAR2,
    P_KET_LUAN IN CLOB,
    O_MA_HSBA OUT NUMBER
) 
AS
    L_COUNT NUMBER;
BEGIN
    SELECT COUNT(*) INTO L_COUNT FROM ADMIN_HOSPITAL.NHAN_VIEN WHERE MA_NV = P_MA_BS AND VAI_TRO = 1;
    IF L_COUNT = 0 THEN
        RAISE_APPLICATION_ERROR(-20006, 'Invalid P_MA_BS: ' || SQLERRM);
    END IF;

    INSERT INTO ADMIN_HOSPITAL.HSBA(MA_BN, NGAY, CHAN_DOAN, DIEU_TRI, MA_BS, MA_KHOA, KET_LUAN)
    VALUES (P_MA_BN, P_NGAY, P_CHAN_DOAN, P_DIEU_TRI, P_MA_BS, P_MA_KHOA, P_KET_LUAN)
    RETURNING MA_HSBA INTO O_MA_HSBA;
    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20001, 'Error creating HSBA: ' || SQLERRM);
END sp_InsertHSBA;

PROCEDURE sp_GetHSBAWithPagination(
    P_PAGE_NUMBER IN NUMBER,
    P_PAGE_SIZE IN NUMBER,
    P_SEARCH_TEXT IN VARCHAR2 DEFAULT NULL,
    P_SEARCH_DATE IN VARCHAR2 DEFAULT NULL,
    P_CURSOR OUT SYS_REFCURSOR    
) 
AS
    V_OFFSET NUMBER;
    V_SEARCH_PARAM VARCHAR(200);
BEGIN
    IF (P_PAGE_NUMBER IS NULL OR P_PAGE_NUMBER < 1) THEN
        RAISE_APPLICATION_ERROR(-20002, 'Page number must be greater than 0');
    ELSIF P_PAGE_SIZE IS NULL OR P_PAGE_SIZE < 1 THEN
        RAISE_APPLICATION_ERROR(-20002, 'Page size must be greater than 0');
    END IF;
    
    V_OFFSET := (P_PAGE_NUMBER - 1) * P_PAGE_SIZE;
    
    V_SEARCH_PARAM := CASE
                        WHEN P_SEARCH_TEXT IS NOT NULL
                        THEN '%' || UPPER(P_SEARCH_TEXT) || '%'
                        ELSE '%'
                        END;
    OPEN P_CURSOR FOR
        SELECT * FROM(
            SELECT
                MA_HSBA,
                MA_BN,
                NGAY,
                CHAN_DOAN,
                DIEU_TRI,
                MA_BS,
                MA_KHOA,
                KET_LUAN,
                ROW_NUMBER() OVER (ORDER BY MA_HSBA DESC) AS RN,
                COUNT(*) OVER () AS TOTAL_COUNT
            FROM ADMIN_HOSPITAL.HSBA
            WHERE (
                P_SEARCH_TEXT IS NULL
                OR DBMS_LOB.INSTR(UPPER(CHAN_DOAN), UPPER(P_SEARCH_TEXT)) > 0
                OR DBMS_LOB.INSTR(UPPER(DIEU_TRI), UPPER(P_SEARCH_TEXT)) > 0
                OR DBMS_LOB.INSTR(UPPER(KET_LUAN), UPPER(P_SEARCH_TEXT)) > 0
            )
            AND (P_SEARCH_DATE IS NULL OR TO_CHAR(NGAY, 'YYYY-MM-DD') = P_SEARCH_DATE)
        )
        WHERE RN > V_OFFSET AND RN <= V_OFFSET + P_PAGE_SIZE
        ORDER BY RN;
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20002, 'Get HSBA with pagination error: ' || SQLERRM);
END sp_GetHSBAWithPagination;

PROCEDURE sp_UpdateHSBA(
    P_MA_HSBA NUMBER,
    P_CHAN_DOAN CLOB,
    P_DIEU_TRI CLOB,
    P_KET_LUAN CLOB
)
AS
BEGIN
    UPDATE ADMIN_HOSPITAL.HSBA
    SET CHAN_DOAN = P_CHAN_DOAN,
        DIEU_TRI = P_DIEU_TRI,
        KET_LUAN = P_KET_LUAN
    WHERE MA_HSBA = P_MA_HSBA;
    
    IF SQL%ROWCOUNT = 0 THEN
        RAISE_APPLICATION_ERROR(-20003, 'MA_HSBA not found to update.');
    END IF;
    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20003, 'Error updating HSBA: ' || SQLERRM);
END sp_UpdateHSBA;

PROCEDURE sp_GetHSBAById(
    P_MA_HSBA IN NUMBER,
    P_CURSOR OUT SYS_REFCURSOR
)
AS
BEGIN
    IF P_MA_HSBA IS NULL THEN 
        RAISE_APPLICATION_ERROR(-20004, 'Medical history ID (MA_HSBA) cannot be null');
    END IF;
    OPEN P_CURSOR FOR
        SELECT *
        FROM ADMIN_HOSPITAL.HSBA
        WHERE MA_HSBA = P_MA_HSBA;
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20004, 'Get HSBA by id error: ' || SQLERRM);
END sp_GetHSBAById;

PROCEDURE sp_DeleteHSBA(
    P_MA_HSBA IN NUMBER,
    P_FORCE IN NUMBER DEFAULT 0
)
AS
    V_COUNT         NUMBER;
    V_HSBA_DV_COUNT NUMBER;
    V_DON_THUOC_COUNT NUMBER;
BEGIN
    IF P_MA_HSBA IS NULL THEN
        RAISE_APPLICATION_ERROR(-20005, 'Medical History ID (MA_HSBA) cannot be null');
    END IF;
    
    SELECT COUNT(*) INTO V_COUNT
    FROM ADMIN_HOSPITAL.HSBA
    WHERE MA_HSBA = P_MA_HSBA;
    
    IF V_COUNT = 0 THEN
        RAISE_APPLICATION_ERROR(-20005, 'Medical History ID ' || P_MA_HSBA || ' does not exist');
    END IF;
    
    SELECT COUNT(*) INTO V_HSBA_DV_COUNT
    FROM ADMIN_HOSPITAL.HSBA_DV
    WHERE MA_HSBA = P_MA_HSBA;
    
    SELECT COUNT(*) INTO V_DON_THUOC_COUNT
    FROM ADMIN_HOSPITAL.DON_THUOC
    WHERE MA_HSBA = P_MA_HSBA;
    
    IF (V_HSBA_DV_COUNT > 0 OR V_DON_THUOC_COUNT > 0) AND P_FORCE = 0 THEN
        RAISE_APPLICATION_ERROR(-20005, 
            'Cannot delete Medical History ID ' || P_MA_HSBA || ' because they have ' ||
            V_HSBA_DV_COUNT || ' medical record service(s) or ' || V_DON_THUOC_COUNT || 'prescription(s). Use p_force=TRUE to force delete.');
    END IF;
    
    IF P_FORCE = 1 AND (V_HSBA_DV_COUNT > 0 OR V_DON_THUOC_COUNT > 0) THEN
        DELETE FROM ADMIN_HOSPITAL.HSBA_DV WHERE MA_HSBA = P_MA_HSBA;
        DELETE FROM ADMIN_HOSPITAL.DON_THUOC WHERE MA_HSBA = P_MA_HSBA;
    END IF;
    
    DELETE FROM ADMIN_HOSPITAL.HSBA WHERE MA_HSBA = P_MA_HSBA;
    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20005, 'Delete patient error: ' || SQLERRM);
END sp_DeleteHSBA;

PROCEDURE sp_AllocateDoctor(
    P_MA_HSBA IN NUMBER,
    P_MA_BS IN NUMBER,
    P_MA_KHOA IN VARCHAR2
)
AS
    L_COUNT NUMBER;
BEGIN
    SELECT COUNT(*) INTO L_COUNT FROM ADMIN_HOSPITAL.NHAN_VIEN WHERE MA_NV = P_MA_BS AND VAI_TRO = 1;
    IF L_COUNT = 0 THEN
        RAISE_APPLICATION_ERROR(-20006, 'Invalid P_MA_BS: ' || SQLERRM);
    END IF;

    UPDATE ADMIN_HOSPITAL.HSBA
    SET MA_BS = P_MA_BS,
        MA_KHOA = P_MA_KHOA
    WHERE MA_HSBA = P_MA_HSBA;

    IF SQL%ROWCOUNT = 0 THEN
        RAISE_APPLICATION_ERROR(-20006, 'MA_HSBA not found to allocate doctor.');
    END IF;
    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20006, 'Error allocating doctor to HSBA: ' || SQLERRM);
END sp_AllocateDoctor;

END PKG_MEDICAL_RECORD;
/


--- =================================================
-- Package Notification
-- =================================================
-- PKG_NOTIFICATION - Package Specification (quang.sql procedures)
CREATE OR REPLACE PACKAGE ADMIN_HOSPITAL.PKG_NOTIFICATION 
AUTHID CURRENT_USER
AS
    PROCEDURE sp_InsertThongBao(p_noi_dung IN CLOB, p_ngaygio IN DATE, p_diadiem IN NVARCHAR2, p_ols_label IN VARCHAR2);
    PROCEDURE sp_GetThongBaoWithPagination(p_page_number IN NUMBER, p_page_size IN NUMBER, p_search_text IN NVARCHAR2 DEFAULT NULL, p_search_date IN NVARCHAR2 DEFAULT NULL, p_cursor OUT SYS_REFCURSOR);
    PROCEDURE sp_UpdateThongBao(p_ma_tb IN NUMBER, p_noi_dung IN CLOB, p_ngaygio IN DATE, p_diadiem IN NVARCHAR2);
    PROCEDURE sp_DeleteThongBao(p_ma_tb IN NUMBER);
END PKG_NOTIFICATION;
/

-- PKG_NOTIFICATION - Package Body
CREATE OR REPLACE PACKAGE BODY ADMIN_HOSPITAL.PKG_NOTIFICATION AS

PROCEDURE sp_InsertThongBao (
    p_noi_dung IN CLOB,
    p_ngaygio  IN DATE,
    p_diadiem  IN NVARCHAR2,
    p_ols_label IN VARCHAR2
)  AS
    v_label_text   VARCHAR2(500);
BEGIN
    IF p_noi_dung IS NULL OR DBMS_LOB.GETLENGTH(p_noi_dung) = 0 THEN
        RAISE_APPLICATION_ERROR(-20013, 'Noi dung cannot be empty.');
    END IF;

    IF p_ngaygio IS NULL THEN
        RAISE_APPLICATION_ERROR(-20014, 'Ngay gio cannot be empty.');
    END IF;

    IF p_diadiem IS NULL OR TRIM(p_diadiem) IS NULL THEN
        RAISE_APPLICATION_ERROR(-20015, 'Dia diem cannot be empty.');
    END IF;

    IF p_ols_label IS NULL OR TRIM(p_ols_label) IS NULL THEN
        RAISE_APPLICATION_ERROR(-20016, 'OLS label cannot be empty.');
    END IF;

    v_label_text := UPPER(TRIM(p_ols_label));

    INSERT INTO ADMIN_HOSPITAL.THONGBAO (NOI_DUNG, NGAYGIO, DIADIEM, OLS_THONGBAO)
    VALUES (p_noi_dung, p_ngaygio, p_diadiem, CHAR_TO_LABEL('ACCESS_THONGBAO', v_label_text));
    
    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20002, 'Error inserting ThongBao: ' || SQLERRM);
END sp_InsertThongBao;

PROCEDURE sp_GetThongBaoWithPagination(
    p_page_number   IN NUMBER,
    p_page_size     IN NUMBER,
    p_search_text   IN NVARCHAR2 DEFAULT NULL,
    p_search_date   IN NVARCHAR2 DEFAULT NULL,
    p_cursor        OUT SYS_REFCURSOR
) 
AS
    v_offset        NUMBER;
    v_search_param  NVARCHAR2(200);
BEGIN
    IF p_page_number IS NULL OR p_page_number < 1 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Page number must be greater than 0');
    END IF;
    
    IF p_page_size IS NULL OR p_page_size < 1 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Page size must be greater than 0');
    END IF;
    
    v_offset := (p_page_number - 1) * p_page_size;
    v_search_param := '%' || UPPER(p_search_text) || '%';
    
    OPEN p_cursor FOR
        SELECT * FROM (
            SELECT
                MA_TB,
                NOI_DUNG,
                NGAYGIO,
                DIADIEM,
                ROW_NUMBER() OVER (ORDER BY NGAYGIO DESC) AS RN,
                COUNT(*) OVER () AS TOTAL_COUNT
            FROM ADMIN_HOSPITAL.THONGBAO
            WHERE (p_search_text IS NULL 
                   OR UPPER(DIADIEM) LIKE v_search_param
                   OR DBMS_LOB.INSTR(UPPER(NOI_DUNG), UPPER(p_search_text)) > 0)
                   AND (p_search_date IS NULL OR TO_CHAR(NGAYGIO, 'YYYY-MM-DD') = p_search_date)
        )
        WHERE RN > v_offset AND RN <= (v_offset + p_page_size)
        ORDER BY RN;
        
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-30001, 'Get ThongBao with pagination error: ' || SQLERRM);
END sp_GetThongBaoWithPagination;

PROCEDURE sp_UpdateThongBao (
    p_ma_tb    IN NUMBER,
    p_noi_dung IN CLOB,
    p_ngaygio  IN DATE,
    p_diadiem  IN NVARCHAR2
)  AS
BEGIN
    UPDATE ADMIN_HOSPITAL.THONGBAO
    SET NOI_DUNG = p_noi_dung,
        NGAYGIO  = p_ngaygio,
        DIADIEM  = p_diadiem
    WHERE MA_TB = p_ma_tb;
    
    IF SQL%ROWCOUNT = 0 THEN
        RAISE_APPLICATION_ERROR(-20003, 'ThongBao not found to update.');
    END IF;

    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20004, 'Error updating ThongBao: ' || SQLERRM);
END sp_UpdateThongBao;

PROCEDURE sp_DeleteThongBao (
    p_ma_tb IN NUMBER
)  AS
BEGIN
    DELETE FROM ADMIN_HOSPITAL.THONGBAO
    WHERE MA_TB = p_ma_tb;
    
    IF SQL%ROWCOUNT = 0 THEN
        RAISE_APPLICATION_ERROR(-20003, 'ThongBao not found to delete.');
    END IF;

    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20005, 'Error deleting ThongBao: ' || SQLERRM);
END sp_DeleteThongBao;

END PKG_NOTIFICATION;
/


--- =================================================
-- Package BenhNhan
-- =================================================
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
    v_cccd VARCHAR2(100);
BEGIN
    IF NOT REGEXP_LIKE(p_identifier, '^[0-9]{12}$') THEN
        RAISE_APPLICATION_ERROR(-20002, 'Identifier (CCCD) must be exactly 12 digits and contain only numbers.');
    END IF;

    v_cccd := 'bn' || p_identifier;
    DBMS_OUTPUT.PUT_LINE('Starting patient registration for ' || v_cccd);
    EXECUTE IMMEDIATE 'CREATE USER ' || v_cccd || ' IDENTIFIED BY "' || p_password || '"';

    BEGIN
        DBMS_OUTPUT.PUT_LINE('User ' || v_cccd || ' created successfully.');
        INSERT INTO ADMIN_HOSPITAL.BENH_NHAN (TEN_BN, PHAI, NGAY_SINH, CCCD, SO_NHA, TEN_DUONG, QUAN_HUYEN, TINH_TP)
        VALUES (p_ten_bn, p_phai, p_ngay_sinh, p_identifier, p_so_nha, p_ten_duong, p_quan_huyen, p_tinh_tp);
        
        EXECUTE IMMEDIATE 'GRANT BENH_NHAN TO ' || v_cccd;
        
        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN
            ROLLBACK;
            EXECUTE IMMEDIATE 'DROP USER ' || v_cccd || ' CASCADE';
            RAISE;
    END;
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001, 'Error during patient registration: ' || SQLERRM);
END sp_CreatePatientUser;

END PKG_PATIENT_REGISTRATION;
/



--- =================================================
-- Package Don Thuoc
-- =================================================
-- PKG_PRESCRIPTION - Package Specification (bao.sql procedures)
CREATE OR REPLACE PACKAGE ADMIN_HOSPITAL.PKG_PRESCRIPTION 
AUTHID CURRENT_USER
AS
    PROCEDURE sp_GetDonThuocWithPagination(P_MA_HSBA IN NUMBER, P_PAGE_NUMBER IN NUMBER, P_PAGE_SIZE IN NUMBER, P_SEARCH_TEXT IN VARCHAR2 DEFAULT NULL, P_SEARCH_DATE IN VARCHAR2 DEFAULT NULL, P_CURSOR OUT SYS_REFCURSOR);
    PROCEDURE sp_GetDonThuocByKey(P_MA_HSBA IN NUMBER, P_NGAY_DT IN DATE, P_TEN_THUOC IN NVARCHAR2, P_CURSOR OUT SYS_REFCURSOR);
    PROCEDURE sp_InsertDonThuoc(P_MA_HSBA IN NUMBER, P_NGAY_DT IN DATE, P_TEN_THUOC IN NVARCHAR2, P_LIEU_DUNG IN CLOB);
    PROCEDURE sp_UpdateDonThuoc(P_MA_HSBA IN NUMBER, P_NGAY_DT_OLD IN DATE, P_TEN_THUOC_OLD IN NVARCHAR2, P_NGAY_DT IN DATE DEFAULT NULL, P_TEN_THUOC IN NVARCHAR2 DEFAULT NULL, P_LIEU_DUNG IN CLOB DEFAULT NULL);
    PROCEDURE sp_DeleteDonThuoc(P_MA_HSBA IN NUMBER, P_NGAY_DT IN DATE, P_TEN_THUOC IN NVARCHAR2);
END PKG_PRESCRIPTION;
/

-- PKG_PRESCRIPTION - Package Body
CREATE OR REPLACE PACKAGE BODY ADMIN_HOSPITAL.PKG_PRESCRIPTION AS

PROCEDURE sp_GetDonThuocWithPagination(
    P_MA_HSBA IN NUMBER,
    P_PAGE_NUMBER IN NUMBER,
    P_PAGE_SIZE IN NUMBER,
    P_SEARCH_TEXT IN VARCHAR2 DEFAULT NULL,
    P_SEARCH_DATE IN VARCHAR2 DEFAULT NULL,
    P_CURSOR OUT SYS_REFCURSOR
) 
AS
    V_OFFSET NUMBER;
    V_SEARCH_PARAM VARCHAR2(200);
BEGIN
    IF P_MA_HSBA IS NULL THEN
        RAISE_APPLICATION_ERROR(-20101, 'MA_HSBA cannot be null');
    END IF;

    IF P_PAGE_NUMBER IS NULL OR P_PAGE_NUMBER < 1 THEN
        RAISE_APPLICATION_ERROR(-20101, 'Page number must be greater than 0');
    END IF;

    IF P_PAGE_SIZE IS NULL OR P_PAGE_SIZE < 1 THEN
        RAISE_APPLICATION_ERROR(-20101, 'Page size must be greater than 0');
    END IF;

    V_OFFSET := (P_PAGE_NUMBER - 1) * P_PAGE_SIZE;
    V_SEARCH_PARAM := CASE
                        WHEN P_SEARCH_TEXT IS NOT NULL THEN '%' || UPPER(P_SEARCH_TEXT) || '%'
                        ELSE '%'
                      END;

    OPEN P_CURSOR FOR
        SELECT * FROM (
            SELECT
                MA_HSBA,
                NGAY_DT,
                TEN_THUOC,
                LIEU_DUNG,
                ROW_NUMBER() OVER (ORDER BY NGAY_DT DESC, TEN_THUOC) AS RN,
                COUNT(*) OVER () AS TOTAL_COUNT
            FROM ADMIN_HOSPITAL.DON_THUOC
            WHERE MA_HSBA = P_MA_HSBA
              AND (P_SEARCH_TEXT IS NULL
                   OR UPPER(TEN_THUOC) LIKE V_SEARCH_PARAM
                   OR DBMS_LOB.INSTR(UPPER(LIEU_DUNG), UPPER(P_SEARCH_TEXT)) > 0)
              AND (P_SEARCH_DATE IS NULL OR TO_CHAR(NGAY_DT, 'YYYY-MM-DD') = P_SEARCH_DATE)
        )
        WHERE RN > V_OFFSET AND RN <= V_OFFSET + P_PAGE_SIZE
        ORDER BY RN;
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20101, 'Get DonThuoc with pagination error: ' || SQLERRM);
END sp_GetDonThuocWithPagination;

PROCEDURE sp_GetDonThuocByKey(
    P_MA_HSBA IN NUMBER,
    P_NGAY_DT IN DATE,
    P_TEN_THUOC IN NVARCHAR2,
    P_CURSOR OUT SYS_REFCURSOR
) 
AS
BEGIN
    IF P_MA_HSBA IS NULL OR P_NGAY_DT IS NULL OR P_TEN_THUOC IS NULL THEN
        RAISE_APPLICATION_ERROR(-20102, 'MA_HSBA, NGAY_DT, TEN_THUOC cannot be null');
    END IF;

    OPEN P_CURSOR FOR
        SELECT MA_HSBA, NGAY_DT, TEN_THUOC, LIEU_DUNG
        FROM ADMIN_HOSPITAL.DON_THUOC
        WHERE MA_HSBA = P_MA_HSBA
          AND NGAY_DT = P_NGAY_DT
          AND TEN_THUOC = P_TEN_THUOC;
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20102, 'Get DonThuoc by key error: ' || SQLERRM);
END sp_GetDonThuocByKey;

PROCEDURE sp_InsertDonThuoc(
    P_MA_HSBA IN NUMBER,
    P_NGAY_DT IN DATE,
    P_TEN_THUOC IN NVARCHAR2,
    P_LIEU_DUNG IN CLOB
) 
AS
    V_COUNT NUMBER;
BEGIN
    IF P_MA_HSBA IS NULL OR P_NGAY_DT IS NULL OR P_TEN_THUOC IS NULL THEN
        RAISE_APPLICATION_ERROR(-20103, 'MA_HSBA, NGAY_DT, TEN_THUOC cannot be null');
    END IF;

    SELECT COUNT(*) INTO V_COUNT
    FROM ADMIN_HOSPITAL.HSBA
    WHERE MA_HSBA = P_MA_HSBA;

    IF V_COUNT = 0 THEN
        RAISE_APPLICATION_ERROR(-20103, 'HSBA does not exist for MA_HSBA = ' || P_MA_HSBA);
    END IF;

    INSERT INTO ADMIN_HOSPITAL.DON_THUOC(MA_HSBA, NGAY_DT, TEN_THUOC, LIEU_DUNG)
    VALUES (P_MA_HSBA, P_NGAY_DT, P_TEN_THUOC, P_LIEU_DUNG);

    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20103, 'Insert DonThuoc error: ' || SQLERRM);
END sp_InsertDonThuoc;

PROCEDURE sp_UpdateDonThuoc(
    P_MA_HSBA IN NUMBER,
    P_NGAY_DT_OLD IN DATE,
    P_TEN_THUOC_OLD IN NVARCHAR2,
    P_NGAY_DT IN DATE DEFAULT NULL,
    P_TEN_THUOC IN NVARCHAR2 DEFAULT NULL,
    P_LIEU_DUNG IN CLOB DEFAULT NULL
) 
AS
BEGIN
    IF P_MA_HSBA IS NULL OR P_NGAY_DT_OLD IS NULL OR P_TEN_THUOC_OLD IS NULL THEN
        RAISE_APPLICATION_ERROR(-20104, 'MA_HSBA, NGAY_DT, TEN_THUOC cannot be null');
    END IF;

    UPDATE ADMIN_HOSPITAL.DON_THUOC
    SET LIEU_DUNG = NVL(P_LIEU_DUNG, LIEU_DUNG),
        NGAY_DT = NVL(P_NGAY_DT, NGAY_DT),
        TEN_THUOC = NVL(P_TEN_THUOC, TEN_THUOC)
    WHERE MA_HSBA = P_MA_HSBA
      AND NGAY_DT = P_NGAY_DT_OLD
      AND TEN_THUOC = P_TEN_THUOC_OLD;

    IF SQL%ROWCOUNT = 0 THEN
        RAISE_APPLICATION_ERROR(-20104, 'DonThuoc not found to update');
    END IF;

    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20104, 'Update DonThuoc error: ' || SQLERRM);
END sp_UpdateDonThuoc;

PROCEDURE sp_DeleteDonThuoc(
    P_MA_HSBA IN NUMBER,
    P_NGAY_DT IN DATE,
    P_TEN_THUOC IN NVARCHAR2
) 
AS
BEGIN
    IF P_MA_HSBA IS NULL OR P_NGAY_DT IS NULL OR P_TEN_THUOC IS NULL THEN
        RAISE_APPLICATION_ERROR(-20105, 'MA_HSBA, NGAY_DT, TEN_THUOC cannot be null');
    END IF;

    DELETE FROM ADMIN_HOSPITAL.DON_THUOC
    WHERE MA_HSBA = P_MA_HSBA
      AND NGAY_DT = P_NGAY_DT
      AND TEN_THUOC = P_TEN_THUOC;

    IF SQL%ROWCOUNT = 0 THEN
        RAISE_APPLICATION_ERROR(-20105, 'DonThuoc not found to delete');
    END IF;

    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20105, 'Delete DonThuoc error: ' || SQLERRM);
END sp_DeleteDonThuoc;

END PKG_PRESCRIPTION;
/



--- =================================================
-- Package Quan ly User
-- =================================================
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
    IF NOT REGEXP_LIKE(p_identifier, '^[0-9]{12}$') THEN
        RAISE_APPLICATION_ERROR(-20002, 'Identifier (CCCD) must be exactly 12 digits and contain only numbers.');
    END IF;    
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

--- =================================================
-- Grant
-- =================================================
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_EMPLOYEE_INFO TO BENH_NHAN;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_HSBA_DV TO BENH_NHAN;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_MEDICAL_RECORD TO BENH_NHAN;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_NOTIFICATION TO BENH_NHAN;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_PATIENT_INFO TO BENH_NHAN;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_PRESCRIPTION TO BENH_NHAN;

GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_EMPLOYEE_INFO TO DIEU_PHOI_VIEN;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_HSBA_DV TO DIEU_PHOI_VIEN;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_MEDICAL_RECORD TO DIEU_PHOI_VIEN;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_NOTIFICATION TO DIEU_PHOI_VIEN;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_PATIENT_INFO TO DIEU_PHOI_VIEN;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_PRESCRIPTION TO DIEU_PHOI_VIEN;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_PATIENT_REGISTRATION TO DIEU_PHOI_VIEN;

GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_EMPLOYEE_INFO TO KY_THUAT_VIEN;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_HSBA_DV TO KY_THUAT_VIEN;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_MEDICAL_RECORD TO KY_THUAT_VIEN;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_NOTIFICATION TO KY_THUAT_VIEN;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_PATIENT_INFO TO KY_THUAT_VIEN;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_PRESCRIPTION TO KY_THUAT_VIEN;

GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_EMPLOYEE_INFO TO BAC_SI;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_HSBA_DV TO BAC_SI;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_MEDICAL_RECORD TO BAC_SI;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_NOTIFICATION TO BAC_SI;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_PATIENT_INFO TO BAC_SI;
GRANT EXECUTE ON ADMIN_HOSPITAL.PKG_PRESCRIPTION TO BAC_SI;

-- =================================================
-- Quang: Standard AUDIT
-- =================================================
AUDIT INSERT ON ADMIN_HOSPITAL.HSBA WHENEVER SUCCESSFUL;
AUDIT UPDATE ON ADMIN_HOSPITAL.BENH_NHAN WHENEVER SUCCESSFUL;
AUDIT SELECT ON ADMIN_HOSPITAL.V_HSBA_DV_KTV WHENEVER NOT SUCCESSFUL;
AUDIT UPDATE ON ADMIN_HOSPITAL.BenhNhan_Xem_TTCaNhan WHENEVER SUCCESSFUL;
AUDIT EXECUTE ON ADMIN_HOSPITAL.PKG_HSBA_DV WHENEVER SUCCESSFUL;
/