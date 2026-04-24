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
        SELECT COUNT(*) INTO v_count FROM ADMIN_HOSPITAL.NhanVien_CapNhat_TTCaNhan;
        IF v_count = 0 THEN RAISE_APPLICATION_ERROR(-20001, 'Employee not found'); END IF;
        
        UPDATE ADMIN_HOSPITAL.NhanVien_CapNhat_TTCaNhan
        SET QUE_QUAN = COALESCE(p_que_quan, QUE_QUAN), SO_DT = COALESCE(p_so_dt, SO_DT);
        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN ROLLBACK; RAISE_APPLICATION_ERROR(-20001, 'Update employee info error: ' || SQLERRM);
    END sp_UpdateNhanVienPersonalInfo;

END PKG_EMPLOYEE_INFO;
/
