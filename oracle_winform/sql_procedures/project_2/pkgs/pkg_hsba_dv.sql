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
