/*-- Tạo view hsba_dv cho KTV
CREATE OR REPLACE VIEW ADMIN_HOSPITAL.V_HSBA_DV_KTV AS
SELECT * FROM ADMIN_HOSPITAL.HSBA_DV
WHERE MA_KTV = (
    SELECT MA_NV FROM ADMIN_HOSPITAL.NHAN_VIEN 
    WHERE CCCD = SYS_CONTEXT('USERENV', 'SESSION_USER')
);
-- Cấp quyền xem danh sách dịch vụ trên View
GRANT SELECT ON ADMIN_HOSPITAL.V_HSBA_DV_KTV TO KY_THUAT_VIEN;

-- Cấp quyền cập nhật trên cột KẾTQUẢ
GRANT UPDATE (KET_QUA) ON ADMIN_HOSPITAL.V_HSBA_DV_KTV TO KY_THUAT_VIEN;



ALTER SESSION SET CURRENT_SCHEMA = ADMIN_HOSPITAL;
-- =====================================================================
-- 1. PROCEDURE: sp_GetHsbaDvKtvWithPagination
-- Description: Fetch medical services assigned to the logged-in KTV with pagination
-- Parameters:
--   p_page_number: Page number (starting from 1)
--   p_page_size: Number of records per page
--   p_search_text: Optional search text (searches in LOAI_DV)
--   p_cursor: OUT cursor with result set
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_GetHSBADV_KTVWithPagination(
    p_page_number   IN NUMBER,
    p_page_size     IN NUMBER,
    p_search_text   IN VARCHAR2 DEFAULT NULL,
    p_cursor        OUT SYS_REFCURSOR
) AUTHID CURRENT_USER
AS
    v_offset        NUMBER;
    v_search_param  VARCHAR2(200);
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
    
    -- Prepare search parameter
    v_search_param := CASE 
                        WHEN p_search_text IS NOT NULL 
                        THEN '%' || UPPER(p_search_text) || '%' 
                        ELSE '%' 
                      END;
    
    -- Query from RBAC View (V_HSBA_DV_KTV), NOT the base table
    OPEN p_cursor FOR
        SELECT * FROM (
            SELECT 
                MA_HSBA,
                LOAI_DV,
                NGAY_DV,
                MA_KTV,
                KET_QUA,
                ROW_NUMBER() OVER (ORDER BY NGAY_DV DESC, MA_HSBA DESC) AS RN,
                COUNT(*) OVER () AS TOTAL_COUNT
            FROM ADMIN_HOSPITAL.V_HSBA_DV_KTV
            WHERE (p_search_text IS NULL OR UPPER(LOAI_DV) LIKE v_search_param)
        )
        WHERE RN > v_offset AND RN <= (v_offset + p_page_size)
        ORDER BY RN;
        
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001, 'Get HSBA_DV with pagination error: ' || SQLERRM);
END sp_GetHSBADV_KTVWithPagination;
/

-- =====================================================================
-- 2. PROCEDURE: sp_UpdateKetQuaHsbaDv
-- Description: Update KET_QUA for a specific medical service
-- Parameters:
--   p_ma_hsba: Medical Record ID
--   p_loai_dv: Service Type
--   p_ngay_dv: Service Date
--   p_ket_qua: The result entered by KTV
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_UpdateKetQuaHsbaDv(
    p_ma_hsba   IN NUMBER,
    p_loai_dv   IN NVARCHAR2,
    p_ngay_dv   IN DATE,
    p_ket_qua   IN CLOB
) AUTHID CURRENT_USER
AS
    v_count     NUMBER;
BEGIN
    -- Validate primary key inputs
    IF p_ma_hsba IS NULL OR p_loai_dv IS NULL OR p_ngay_dv IS NULL THEN
        RAISE_APPLICATION_ERROR(-20001, 'Primary key fields cannot be null');
    END IF;
    
    -- Check if record exists in the KTV's allowed view
    SELECT COUNT(*) INTO v_count
    FROM ADMIN_HOSPITAL.V_HSBA_DV_KTV
    WHERE MA_HSBA = p_ma_hsba AND LOAI_DV = p_loai_dv AND NGAY_DV = p_ngay_dv;
    
    IF v_count = 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Service record not found or you do not have permission to edit it.');
    END IF;

    -- Update via View to enforce RBAC
    UPDATE ADMIN_HOSPITAL.V_HSBA_DV_KTV
    SET KET_QUA = p_ket_qua
    WHERE MA_HSBA = p_ma_hsba 
      AND LOAI_DV = p_loai_dv 
      AND NGAY_DV = p_ngay_dv;
      
    COMMIT;
    
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20001, 'Update KET_QUA error: ' || SQLERRM);
END sp_UpdateKetQuaHsbaDv;
/

-- Cấp quyền cho Role KTV
GRANT EXECUTE ON ADMIN_HOSPITAL.sp_GetHSBADV_KTVWithPagination TO KY_THUAT_VIEN;
GRANT EXECUTE ON ADMIN_HOSPITAL.sp_UpdateKetQuaHsbaDv TO KY_THUAT_VIEN;
*/

-----PROCEDURE. CHẠY BẰNG ADMIN_HOSPITAL----
-- Tạo view hsba_dv cho KTV
CREATE OR REPLACE VIEW ADMIN_HOSPITAL.V_HSBA_DV_KTV AS
SELECT * FROM ADMIN_HOSPITAL.HSBA_DV
WHERE MA_KTV = (
    SELECT MA_NV FROM ADMIN_HOSPITAL.NHAN_VIEN 
    WHERE CCCD = SYS_CONTEXT('USERENV', 'SESSION_USER')
);
-- Cấp quyền xem danh sách dịch vụ trên View
GRANT SELECT ON ADMIN_HOSPITAL.V_HSBA_DV_KTV TO KY_THUAT_VIEN;

-- Cấp quyền cập nhật trên cột KẾTQUẢ
GRANT UPDATE (KET_QUA) ON ADMIN_HOSPITAL.V_HSBA_DV_KTV TO KY_THUAT_VIEN;


ALTER SESSION SET CURRENT_SCHEMA = ADMIN_HOSPITAL;
-- =====================================================================
-- 1. PROCEDURE: sp_GetHsbaDvKtvWithPagination
-- Description: Fetch medical services assigned to the logged-in KTV with pagination
-- Parameters:
--   p_page_number: Page number (starting from 1)
--   p_page_size: Number of records per page
--   p_search_text: Optional search text (searches in LOAI_DV)
--   p_cursor: OUT cursor with result set
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_GetHSBADV_KTVWithPagination(
    p_page_number   IN NUMBER,
    p_page_size     IN NUMBER,
    p_search_text   IN VARCHAR2 DEFAULT NULL,
    p_cursor        OUT SYS_REFCURSOR
) AUTHID CURRENT_USER
AS
    v_offset        NUMBER;
    v_search_param  VARCHAR2(200);
    v_sql           VARCHAR2(2000);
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
    
    -- Prepare search parameter
    v_search_param := CASE 
                        WHEN p_search_text IS NOT NULL 
                        THEN '%' || UPPER(p_search_text) || '%' 
                        ELSE '%' 
                      END;
    
    -- Query from RBAC View (V_HSBA_DV_KTV), NOT the base table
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
    OPEN p_cursor FOR v_sql USING p_search_text, v_search_param, v_offset, v_offset, p_page_size;
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001, 'Error fetching data: ' || SQLERRM);
END sp_GetHSBADV_KTVWithPagination;
/
-- =====================================================================
-- 2. PROCEDURE: sp_GetHSBADV_Detail
-- Description: Lấy thông tin chi tiết của 1 dịch vụ cụ thể thông qua View bảo mật
-- Parameters:
--   p_ma_hsba: Mã hồ sơ bệnh án
--   p_loai_dv: Loại dịch vụ (NVARCHAR2)
--   p_ngay_dv: Ngày thực hiện dịch vụ (DATE)
--   p_cursor:  Con trỏ kết quả chứa 1 dòng dữ liệu
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_GetHSBADV_Detail(
    p_ma_hsba   IN NUMBER,
    p_loai_dv   IN NVARCHAR2,
    p_ngay_dv   IN DATE,
    p_cursor    OUT SYS_REFCURSOR
) AUTHID CURRENT_USER
AS
    v_sql       VARCHAR2(1000);
BEGIN
    -- Kiểm tra tham số đầu vào
    IF p_ma_hsba IS NULL OR p_loai_dv IS NULL OR p_ngay_dv IS NULL THEN
        RAISE_APPLICATION_ERROR(-20001, 'Lỗi: Thiếu thông tin định danh (Mã HSBA, Loại DV hoặc Ngày DV).');
    END IF;

    -- Sử dụng SQL Động để đảm bảo Role được kích hoạt khi truy vấn qua View
    -- Truy vấn qua V_HSBA_DV_KTV giúp ngăn chặn KTV xem trộm dữ liệu của người khác
    v_sql := 'SELECT MA_HSBA, LOAI_DV, NGAY_DV, MA_KTV, KET_QUA 
              FROM ADMIN_HOSPITAL.V_HSBA_DV_KTV 
              WHERE MA_HSBA = :1 AND LOAI_DV = :2 AND NGAY_DV = :3';

    OPEN p_cursor FOR v_sql USING p_ma_hsba, p_loai_dv, p_ngay_dv;

EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001, 'Lỗi hệ thống khi lấy chi tiết dịch vụ: ' || SQLERRM);
END sp_GetHSBADV_Detail;
/

-- =====================================================================
-- 3. PROCEDURE: sp_UpdateKetQuaHsbaDv
-- Description: Update KET_QUA for a specific medical service
-- Parameters:
--   p_ma_hsba: Medical Record ID
--   p_loai_dv: Service Type
--   p_ngay_dv: Service Date
--   p_ket_qua: The result entered by KTV
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_UpdateKetQuaHsbaDv(
    p_ma_hsba   IN NUMBER,
    p_loai_dv   IN NVARCHAR2,
    p_ngay_dv   IN DATE,
    p_ket_qua   IN CLOB
) AUTHID CURRENT_USER
AS
    v_count     NUMBER;
    v_sql       VARCHAR2(2000);
    v_sql_check VARCHAR2(2000);
BEGIN
    IF p_ma_hsba IS NULL OR p_loai_dv IS NULL OR p_ngay_dv IS NULL THEN
        RAISE_APPLICATION_ERROR(-20001, 'Primary key fields cannot be null');
    END IF;
    -- Check if the record exists and belongs to the logged-in KTV
    v_sql_check := 'SELECT COUNT(*) FROM ADMIN_HOSPITAL.V_HSBA_DV_KTV WHERE MA_HSBA = :1 AND LOAI_DV = :2 AND NGAY_DV = :3';
    EXECUTE IMMEDIATE v_sql_check INTO v_count USING p_ma_hsba, p_loai_dv, p_ngay_dv;

    IF v_count = 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Service record not found or you do not have permission to edit it.');
    END IF;

    -- Update via View to enforce RBAC
    v_sql := 'UPDATE ADMIN_HOSPITAL.V_HSBA_DV_KTV SET KET_QUA = :1 WHERE MA_HSBA = :2 AND LOAI_DV = :3 AND NGAY_DV = :4';
    EXECUTE IMMEDIATE v_sql USING p_ket_qua, p_ma_hsba, p_loai_dv, p_ngay_dv;
    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20001, 'Error updating KET_QUA: ' || SQLERRM);
END sp_UpdateKetQuaHsbaDv;
/

-- =====================================================================
-- 4. PROCEDURE: sp_InsertHsbaDv
-- Description: Insert a new medical service record 
-- Parameters:
--   p_ma_hsba: Medical Record ID
--   p_loai_dv: Service Type
--   p_ngay_dv: Service Date
--   p_ma_ktv: Technician ID assigned to the service
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_InsertHsbaDv(
    p_ma_hsba IN NUMBER, 
    p_loai_dv IN NVARCHAR2, 
    p_ngay_dv IN DATE, 
    p_ma_ktv IN NUMBER
) AUTHID CURRENT_USER 
AS
    v_sql VARCHAR2(2000);
BEGIN
    IF p_ma_hsba IS NULL OR p_loai_dv IS NULL OR p_ngay_dv IS NULL OR p_ma_ktv IS NULL THEN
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
/

-- =====================================================================
-- 5. PROCEDURE: sp_DeleteHsbaDv
-- Description: Delete a specific medical service record
-- Parameters:
--   p_ma_hsba: Medical Record ID
--   p_loai_dv: Service Type
--   p_ngay_dv: Service Date
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_DeleteHsbaDv(
    p_ma_hsba IN NUMBER, 
    p_loai_dv IN NVARCHAR2, 
    p_ngay_dv IN DATE
) AUTHID CURRENT_USER 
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
/
-- Cấp quyền cho Role KTV
GRANT EXECUTE ON ADMIN_HOSPITAL.sp_GetHSBADV_KTVWithPagination TO KY_THUAT_VIEN;
GRANT EXECUTE ON ADMIN_HOSPITAL.sp_UpdateKetQuaHsbaDv TO KY_THUAT_VIEN;
GRANT EXECUTE ON ADMIN_HOSPITAL.sp_GetHSBADV_Detail TO KY_THUAT_VIEN;


