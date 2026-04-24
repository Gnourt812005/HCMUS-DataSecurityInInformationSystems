-- 0. sp_GetBenhNhanPersonalInfo
-- Get patient personal info via BenhNhan_Xem_TTCaNhan view
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_GetBenhNhanPersonalInfo(
    p_cursor OUT SYS_REFCURSOR
) AUTHID CURRENT_USER
AS
BEGIN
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
        FROM ADMIN_HOSPITAL.BenhNhan_Xem_TTCaNhan;

EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001, 'Get patient personal info error: ' || SQLERRM);
END sp_GetBenhNhanPersonalInfo;
/

-- 0b. sp_GetNhanVienPersonalInfo
-- Get employee personal info via NhanVien_Xem_TTCaNhan view
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_GetNhanVienPersonalInfo(
    p_cursor OUT SYS_REFCURSOR
) AUTHID CURRENT_USER
AS
BEGIN
    OPEN p_cursor FOR
        SELECT
            MA_NV,
            HO_TEN,
            PHAI,
            NGAY_SINH,
            CCCD,
            QUE_QUAN,
            SO_DT,
            VAI_TRO,
            CHUYEN_KHOA
        FROM ADMIN_HOSPITAL.NhanVien_Xem_TTCaNhan;

EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001, 'Get employee personal info error: ' || SQLERRM);
END sp_GetNhanVienPersonalInfo;
/

-- 1. sp_GetBenhNhanWithPagination
-- Fetch patient data with pagination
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

-- 1b. sp_GetBenhNhanById
-- Get full patient information by MA_BN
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

-- 2. sp_UpdateBenhNhanPersonalInfo
-- Patient updates own personal information via view
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_UpdateBenhNhanPersonalInfo(
    p_so_nha        IN VARCHAR2 DEFAULT NULL,
    p_ten_duong     IN NVARCHAR2 DEFAULT NULL,
    p_quan_huyen    IN NVARCHAR2 DEFAULT NULL,
    p_tinh_tp       IN NVARCHAR2 DEFAULT NULL,
    p_tien_su_benh  IN CLOB DEFAULT NULL,
    p_tien_su_benh_gd IN CLOB DEFAULT NULL,
    p_di_ung_thuoc  IN CLOB DEFAULT NULL
) AUTHID CURRENT_USER
AS
    v_count         NUMBER;
BEGIN
    SELECT COUNT(*) INTO v_count
    FROM ADMIN_HOSPITAL.BenhNhan_CapNhat_TTCaNhan;
    
    IF v_count = 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Patient not found');
    END IF;
    
    UPDATE ADMIN_HOSPITAL.BenhNhan_CapNhat_TTCaNhan
    SET 
        SO_NHA = COALESCE(p_so_nha, SO_NHA),
        TEN_Duong = COALESCE(p_ten_duong, TEN_Duong),
        QUAN_HUYEN = COALESCE(p_quan_huyen, QUAN_HUYEN),
        TINH_TP = COALESCE(p_tinh_tp, TINH_TP),
        TIEN_SU_BENH = COALESCE(p_tien_su_benh, TIEN_SU_BENH),
        TIEN_SU_BENH_GD = COALESCE(p_tien_su_benh_gd, TIEN_SU_BENH_GD),
        DI_UNG_THUOC = COALESCE(p_di_ung_thuoc, DI_UNG_THUOC);
    
    COMMIT;
    
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20001, 'Update personal info error: ' || SQLERRM);
END sp_UpdateBenhNhanPersonalInfo;
/

-- 2b. sp_UpdateBenhNhanInfo
-- Coordinator/Admin updates patient information by MA_BN
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_UpdateBenhNhanInfo(
    p_ma_bn         IN NUMBER,
    p_so_nha        IN VARCHAR2 DEFAULT NULL,
    p_ten_duong     IN NVARCHAR2 DEFAULT NULL,
    p_quan_huyen    IN NVARCHAR2 DEFAULT NULL,
    p_tinh_tp       IN NVARCHAR2 DEFAULT NULL
) AUTHID CURRENT_USER
AS
    v_count         NUMBER;
BEGIN
    IF p_ma_bn IS NULL THEN
        RAISE_APPLICATION_ERROR(-20001, 'Patient ID (MA_BN) cannot be null');
    END IF;
    
    SELECT COUNT(*) INTO v_count
    FROM ADMIN_HOSPITAL.BENH_NHAN
    WHERE MA_BN = p_ma_bn;
    
    IF v_count = 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Patient with ID ' || p_ma_bn || ' does not exist');
    END IF;
    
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

-- 3. sp_UpdateNhanVienPersonalInfo
-- Employee updates own personal information via view
CREATE OR REPLACE PROCEDURE ADMIN_HOSPITAL.sp_UpdateNhanVienPersonalInfo(
    p_que_quan      IN NVARCHAR2 DEFAULT NULL,
    p_so_dt         IN VARCHAR2 DEFAULT NULL
) AUTHID CURRENT_USER
AS
    v_count         NUMBER;
BEGIN
    SELECT COUNT(*) INTO v_count
    FROM ADMIN_HOSPITAL.NhanVien_CapNhat_TTCaNhan;
    
    IF v_count = 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Employee not found');
    END IF;
    
    UPDATE ADMIN_HOSPITAL.NhanVien_CapNhat_TTCaNhan
    SET 
        QUE_QUAN = COALESCE(p_que_quan, QUE_QUAN),
        SO_DT = COALESCE(p_so_dt, SO_DT);
    
    COMMIT;
    
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE_APPLICATION_ERROR(-20001, 'Update employee info error: ' || SQLERRM);
END sp_UpdateNhanVienPersonalInfo;
/

-- 4. sp_DeleteBenhNhan
-- Delete patient record by ID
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
