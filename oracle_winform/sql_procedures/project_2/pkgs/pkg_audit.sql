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