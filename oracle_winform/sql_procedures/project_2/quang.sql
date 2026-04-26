-- =====================================================================
-- 1. PROCEDURE: sp_InsertThongBao
-- Description: Insert a new notification
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_InsertThongBao (
    p_noi_dung IN CLOB,
    p_ngaygio  IN DATE,
    p_diadiem  IN NVARCHAR2,
    p_ols_label IN VARCHAR2
) AUTHID CURRENT_USER AS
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
/

-- =====================================================================
-- 2. PROCEDURE: sp_GetThongBaoWithPagination
-- Description: Fetch notifications with pagination and search
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_GetThongBaoWithPagination(
    p_page_number   IN NUMBER,
    p_page_size     IN NUMBER,
    p_search_text   IN NVARCHAR2 DEFAULT NULL,
    p_search_date   IN NVARCHAR2 DEFAULT NULL,
    p_cursor        OUT SYS_REFCURSOR
) AUTHID CURRENT_USER
AS
    v_offset        NUMBER;
    v_search_param  NVARCHAR2(200);
BEGIN
    -- Validate input parameters
    IF p_page_number IS NULL OR p_page_number < 1 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Page number must be greater than 0');
    END IF;
    
    IF p_page_size IS NULL OR p_page_size < 1 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Page size must be greater than 0');
    END IF;
    
    -- Calculate offset for pagination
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
                   -- Search in location (DIADIEM)
                   OR UPPER(DIADIEM) LIKE v_search_param
                   -- Safe search on CLOB content (NOI_DUNG)
                   OR DBMS_LOB.INSTR(UPPER(NOI_DUNG), UPPER(p_search_text)) > 0)
                   AND (p_search_date IS NULL OR TO_CHAR(NGAYGIO, 'YYYY-MM-DD') = p_search_date)
        )
        WHERE RN > v_offset AND RN <= (v_offset + p_page_size)
        ORDER BY RN;
        
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-30001, 'Get ThongBao with pagination error: ' || SQLERRM);
END sp_GetThongBaoWithPagination;
/

-- =====================================================================
-- 3. PROCEDURE: sp_UpdateThongBao
-- Description: Update a notification by its ID (MA_TB)
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_UpdateThongBao (
    p_ma_tb    IN NUMBER,
    p_noi_dung IN CLOB,
    p_ngaygio  IN DATE,
    p_diadiem  IN NVARCHAR2
) AUTHID CURRENT_USER AS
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
/

-- =====================================================================
-- 4. PROCEDURE: sp_DeleteThongBao
-- Description: Delete a notification by its ID (MA_TB)
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_DeleteThongBao (
    p_ma_tb IN NUMBER
) AUTHID CURRENT_USER AS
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
/

GRANT SELECT ON DBA_OBJ_AUDIT_OPTS TO ADMIN_HOSPITAL;
GRANT SELECT ON DBA_AUDIT_TRAIL TO ADMIN_HOSPITAL;

-- =====================================================================
-- 5. PROCEDURE: sp_GetAuditTrailWithPagination
-- Description: Fetch audit trail data with pagination and search
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_GetAuditTrailWithPagination(
    p_page_number   IN NUMBER,
    p_page_size     IN NUMBER,
    p_search_text   IN NVARCHAR2 DEFAULT NULL,
    p_search_date   IN NVARCHAR2 DEFAULT NULL,
    p_cursor        OUT SYS_REFCURSOR
) AUTHID CURRENT_USER AS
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
        )
        WHERE RN > v_offset AND RN <= (v_offset + p_page_size)
        ORDER BY RN;
        
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-30001, 'Get audit trail with pagination error: ' || SQLERRM);
END sp_GetAuditTrailWithPagination;
/

-- PROCEDURE lấy danh sách Audit Options với phân trang và tìm kiếm
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_GetAuditOptsWithPagination(
    p_page_number   IN NUMBER,
    p_page_size     IN NUMBER,
    p_search_text   IN NVARCHAR2 DEFAULT NULL,
    p_cursor        OUT SYS_REFCURSOR
) AUTHID CURRENT_USER AS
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
        )
        WHERE RN > v_offset AND RN <= (v_offset + p_page_size)
        ORDER BY RN;
        
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-30001, 'Get standard audit with pagination error: ' || SQLERRM);
END sp_GetAuditOptsWithPagination;
/