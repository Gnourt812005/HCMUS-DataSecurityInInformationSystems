-- =====================================================================
-- 1. PROCEDURE: sp_GetBenhNhanWithPagination
-- Description: Fetch patient (BENH_NHAN) data with page pagination
-- Parameters:
--   p_page_number: Page number (starting from 1)
--   p_page_size: Number of records per page
--   p_search_text: Optional search text (searches in TEN_BN and CCCD)
--   p_cursor: OUT cursor with result set
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_GetBenhNhanWithPagination(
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
                        THEN '%' || p_search_text || '%' 
                        ELSE '%' 
                      END;
    
    -- Return only list UI fields + TOTAL_COUNT
    OPEN p_cursor FOR
        SELECT * FROM (
            SELECT
                MA_BN,
                TEN_BN,
                PHAI,
                NGAY_SINH,
                CCCD,
                ROW_NUMBER() OVER (ORDER BY MA_BN DESC) AS RN,
                COUNT(*) OVER () AS TOTAL_COUNT
            FROM ADMIN_HOSPITAL.BENH_NHAN
            WHERE (p_search_text IS NULL 
                   OR UPPER(TEN_BN) LIKE UPPER(v_search_param)
                   OR CCCD LIKE v_search_param)
        )
        WHERE RN > v_offset AND RN <= (v_offset + p_page_size)
        ORDER BY RN;
        
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001, 'Get BenhNhan with pagination error: ' || SQLERRM);
END sp_GetBenhNhanWithPagination;
/

-- =====================================================================
-- PROCEDURE: sp_GetBenhNhanById
-- Description: Get full patient information by MA_BN
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_GetBenhNhanById(
    p_ma_bn     IN NUMBER,
    p_cursor    OUT SYS_REFCURSOR
) AUTHID CURRENT_USER
AS
BEGIN
    IF p_ma_bn IS NULL THEN
        RAISE_APPLICATION_ERROR(-20001, 'Patient ID (MA_BN) cannot be null');
    END IF;

    OPEN p_cursor FOR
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
            TIEN_SU_BENH,
            TIEN_SU_BENH_GD,
            DI_UNG_THUOC
        FROM ADMIN_HOSPITAL.BENH_NHAN
        WHERE MA_BN = p_ma_bn;

EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001, 'Get BenhNhan by id error: ' || SQLERRM);
END sp_GetBenhNhanById;
/

-- =====================================================================
-- 2. PROCEDURE: sp_UpdateBenhNhanInfo
-- Description: Update patient personal information (address, etc.)
-- Parameters:
--   p_ma_bn: Patient ID (MA_BN)
--   p_so_nha: House number
--   p_ten_duong: Street name
--   p_quan_huyen: District
--   p_tinh_tp: Province
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_UpdateBenhNhanInfo(
    p_ma_bn         IN NUMBER,
    p_so_nha        IN VARCHAR2,
    p_ten_duong     IN NVARCHAR2,
    p_quan_huyen    IN NVARCHAR2,
    p_tinh_tp       IN NVARCHAR2
) AUTHID CURRENT_USER
AS
    v_count         NUMBER;
BEGIN
    -- Validate patient ID
    IF p_ma_bn IS NULL THEN
        RAISE_APPLICATION_ERROR(-20001, 'Patient ID (MA_BN) cannot be null');
    END IF;
    
    -- Check if patient exists
    SELECT COUNT(*) INTO v_count
    FROM ADMIN_HOSPITAL.BENH_NHAN
    WHERE MA_BN = p_ma_bn;
    
    IF v_count = 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Patient with ID ' || p_ma_bn || ' does not exist');
    END IF;
    
    -- Update patient information
    UPDATE ADMIN_HOSPITAL.BENH_NHAN
    SET 
        SO_NHA = COALESCE(p_so_nha, SO_NHA),
        TEN_Duong = COALESCE(p_ten_duong, TEN_Duong),
        QUAN_HUYEN = COALESCE(p_quan_huyen, QUAN_HUYEN),
        TINH_TP = COALESCE(p_tinh_tp, TINH_TP)
    WHERE MA_BN = p_ma_bn;
    
    COMMIT;
    
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20001, 'Update patient information error: ' || SQLERRM);
END sp_UpdateBenhNhanInfo;
/

-- =====================================================================
-- 3. PROCEDURE: sp_UpdateNhanVienInfo
-- Description: Update employee personal information
-- Parameters:
--   p_ma_nv: Employee ID (MA_NV)
--   p_que_quan: Home province
--   p_so_dt: Phone number
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_UpdateNhanVienInfo(
    p_ma_nv         IN NUMBER,
    p_que_quan      IN NVARCHAR2,
    p_so_dt         IN VARCHAR2
) AUTHID CURRENT_USER
AS
    v_count         NUMBER;
BEGIN
    -- Validate employee ID
    IF p_ma_nv IS NULL THEN
        RAISE_APPLICATION_ERROR(-20001, 'Employee ID (MA_NV) cannot be null');
    END IF;
    
    -- Check if employee exists
    SELECT COUNT(*) INTO v_count
    FROM ADMIN_HOSPITAL.NHAN_VIEN
    WHERE MA_NV = p_ma_nv;
    
    IF v_count = 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Employee with ID ' || p_ma_nv || ' does not exist');
    END IF;
    
    -- Update employee information
    UPDATE ADMIN_HOSPITAL.NHAN_VIEN
    SET 
        QUE_QUAN = COALESCE(p_que_quan, QUE_QUAN),
        SO_DT = COALESCE(p_so_dt, SO_DT)
    WHERE MA_NV = p_ma_nv;
    
    COMMIT;
    
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20001, 'Update employee information error: ' || SQLERRM);
END sp_UpdateNhanVienInfo;
/

-- =====================================================================
-- 4. PROCEDURE: sp_DeleteBenhNhan
-- Description: Delete patient record by ID
-- Parameters:
--   p_ma_bn: Patient ID (MA_BN)
--   p_force: Force delete even if patient has related records (default FALSE)
-- =====================================================================
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_DeleteBenhNhan(
    p_ma_bn         IN NUMBER,
    p_force         IN BOOLEAN DEFAULT FALSE
) AUTHID CURRENT_USER
AS
    v_count         NUMBER;
    v_hsba_count    NUMBER;
BEGIN
    -- Validate patient ID
    IF p_ma_bn IS NULL THEN
        RAISE_APPLICATION_ERROR(-20001, 'Patient ID (MA_BN) cannot be null');
    END IF;
    
    -- Check if patient exists
    SELECT COUNT(*) INTO v_count
    FROM ADMIN_HOSPITAL.BENH_NHAN
    WHERE MA_BN = p_ma_bn;
    
    IF v_count = 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Patient with ID ' || p_ma_bn || ' does not exist');
    END IF;
    
    -- Check if patient has related medical records (HSBA)
    SELECT COUNT(*) INTO v_hsba_count
    FROM ADMIN_HOSPITAL.HSBA
    WHERE MA_BN = p_ma_bn;
    
    IF v_hsba_count > 0 AND NOT p_force THEN
        RAISE_APPLICATION_ERROR(-20001, 
            'Cannot delete patient with ID ' || p_ma_bn || ' because they have ' ||
            v_hsba_count || ' medical record(s). Use p_force=TRUE to force delete.');
    END IF;
    
    -- If force delete, delete related records first
    IF p_force AND v_hsba_count > 0 THEN
        -- Delete related prescription records
        DELETE FROM ADMIN_HOSPITAL.DON_THUOC
        WHERE MA_HSBA IN (
            SELECT MA_HSBA FROM ADMIN_HOSPITAL.HSBA WHERE MA_BN = p_ma_bn
        );
        
        -- Delete related medical service records
        DELETE FROM ADMIN_HOSPITAL.HSBA_DV
        WHERE MA_HSBA IN (
            SELECT MA_HSBA FROM ADMIN_HOSPITAL.HSBA WHERE MA_BN = p_ma_bn
        );
        
        -- Delete medical records
        DELETE FROM ADMIN_HOSPITAL.HSBA
        WHERE MA_BN = p_ma_bn;
    END IF;
    
    -- Delete patient record
    DELETE FROM ADMIN_HOSPITAL.BENH_NHAN
    WHERE MA_BN = p_ma_bn;
    
    COMMIT;
    
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20001, 'Delete patient error: ' || SQLERRM);
END sp_DeleteBenhNhan;
/
