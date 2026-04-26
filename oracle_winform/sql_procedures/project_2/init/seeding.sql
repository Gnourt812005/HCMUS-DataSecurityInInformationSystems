-- 20 Điều phối viên
-- 100 Bác sĩ
-- 50 Kỹ thuật viên
-- 100000 Bệnh nhân (Tạm thời seed 100 bệnh nhân)

-- RUN as ADMIN_HOSPITAL to create users and assign roles

ALTER SESSION SET CURRENT_SCHEMA = ADMIN_HOSPITAL;
/
SET SERVEROUTPUT ON;

BEGIN
    DBMS_OUTPUT.PUT_LINE('Seeding 20 Điều phối viên...');
    FOR i IN 1..20 LOOP
        -- DBMS_OUTPUT.PUT_LINE('Creating Điều phối viên ' || '079100' || TO_CHAR(i, 'FM000000'));    
        ADMIN_HOSPITAL.CREATE_NEW_USER('Test@123', 0, '079100' || TO_CHAR(i, 'FM000000'));
    END LOOP;

    DBMS_OUTPUT.PUT_LINE('Seeding 100 Bác sĩ...');
    FOR i IN 1..100 LOOP
        ADMIN_HOSPITAL.CREATE_NEW_USER('Test@123', 1, '079101' || TO_CHAR(i, 'FM000000'));
    END LOOP;

    DBMS_OUTPUT.PUT_LINE('Seeding 50 Kỹ thuật viên...');
    FOR i IN 1..50 LOOP
        ADMIN_HOSPITAL.CREATE_NEW_USER('Test@123', 2, '079102' || TO_CHAR(i, 'FM000000'));
    END LOOP;

    DBMS_OUTPUT.PUT_LINE('Seeding 100000 Bệnh nhân...');
    FOR i IN 1..100 LOOP
        ADMIN_HOSPITAL.CREATE_NEW_USER('Test@123', 3, '079103' || TO_CHAR(i, 'FM000000'));
    END LOOP;
    
    
    COMMIT;
    DBMS_OUTPUT.PUT_LINE('Seeding completed successfully!');
EXCEPTION
    WHEN OTHERS THEN
        DBMS_OUTPUT.PUT_LINE('Error during seeding: ' || SQLERRM);
        ROLLBACK;
END;
/

SET SERVEROUTPUT ON;

DECLARE
    CURSOR c_staff IS 
        SELECT CCCD FROM NHAN_VIEN 
        WHERE CCCD LIKE '079100%' OR CCCD LIKE '079101%' OR CCCD LIKE '079102%'
        ORDER BY CCCD;

    TYPE t_char_array IS TABLE OF VARCHAR2(10);
    v_khoas t_char_array := t_char_array('TH', 'TK', 'TM');
    v_cns   t_char_array := t_char_array('HCM', 'HN', 'HP');
    
    v_count       NUMBER := 0;
    v_ld_per_unit NUMBER := 3; -- Số lãnh đạo mỗi khoa/chi nhánh
    
    v_current_chucvu VARCHAR2(10);
    v_current_khoa   VARCHAR2(10);
    v_current_cn     VARCHAR2(10);
    
    -- Biến điều hướng phân bổ LD
    v_cn_idx   NUMBER := 1;
    v_khoa_idx NUMBER := 1;
    v_ld_count NUMBER := 0;
BEGIN
    DBMS_OUTPUT.PUT_LINE('Starting to update Hierarchy and Labels...');

    FOR r IN c_staff LOOP
        v_count := v_count + 1;

        IF v_count = 1 THEN
            v_current_chucvu := 'GD';
            v_current_khoa   := 'TH'; 
            v_current_cn     := 'HCM';
        
        -- 2. Phân bổ Lãnh đạo (LD)
        -- Điều kiện: 3 chi nhánh * 3 khoa, mỗi khoa có 3 LD (Tổng 27 người)
        ELSIF v_cn_idx <= 3 AND v_ld_count < (3 * 3 * v_ld_per_unit) THEN
            v_current_chucvu := 'LD';
            v_current_khoa   := v_khoas(v_khoa_idx);
            v_current_cn     := v_cns(v_cn_idx);
            
            v_ld_count := v_ld_count + 1;
            
            -- Chuyển sang khoa tiếp theo hoặc chi nhánh tiếp theo sau khi đủ 3 LD
            IF MOD(v_ld_count, v_ld_per_unit) = 0 THEN
                v_khoa_idx := v_khoa_idx + 1;
                IF v_khoa_idx > 3 THEN
                    v_khoa_idx := 1;
                    v_cn_idx := v_cn_idx + 1;
                END IF;
            END IF;

        -- 3. Còn lại là Nhân viên (NV)
        ELSE
            v_current_chucvu := 'NV';
            -- Phân bổ xoay vòng Khoa và Chi nhánh cho NV để data đẹp
            v_current_khoa := v_khoas(MOD(v_count, 3) + 1);
            v_current_cn   := v_cns(MOD(v_count, 3) + 1);
        END IF;

        -- Gọi procedure cập nhật nhãn
        BEGIN
            ADMIN_HOSPITAL.sp_UpdateUserHierarchyAndLabel(
                p_username => r.CCCD,
                p_chucvu   => v_current_chucvu,
                p_khoa     => v_current_khoa,
                p_cn       => v_current_cn
            );
        EXCEPTION
            WHEN OTHERS THEN
                DBMS_OUTPUT.PUT_LINE('Error updating user ' || r.CCCD || ': ' || SQLERRM);
        END;
    END LOOP;

    COMMIT;
    DBMS_OUTPUT.PUT_LINE('Update Hierarchy and Labels completed!');
    DBMS_OUTPUT.PUT_LINE('Total staff processed: ' || v_count);
    DBMS_OUTPUT.PUT_LINE('Total LD assigned: ' || v_ld_count);
END;
/


-- =====================================================================
-- Seeding HSBA (Medical Records)
-- =====================================================================
SET SERVEROUTPUT ON;
BEGIN
    DBMS_OUTPUT.PUT_LINE('Seeding 50 HSBA records...');
    FOR i IN 1..50 LOOP
        INSERT INTO ADMIN_HOSPITAL.HSBA (MA_BN, NGAY, CHAN_DOAN, DIEU_TRI, MA_BS, MA_KHOA, KET_LUAN)
        VALUES (
            i,                                          -- MA_BN (Patient 1-50)
            SYSDATE - DBMS_RANDOM.VALUE(0, 100),      -- NGAY (random date in past 100 days)
            'Chẩn đoán mẫu ',                    -- CHAN_DOAN
            'Điều trị với thuốc và theo dõi',         -- DIEU_TRI
            MOD(i, 100) + 21,                           -- MA_BS (Doctor 21-120)
            'KHOA',                   -- MA_KHOA (Department 1-5)
            'Bệnh nhân hồi phục tốt'                   -- KET_LUAN
        );
    END LOOP;
    
    COMMIT;
    DBMS_OUTPUT.PUT_LINE('Seeding 50 HSBA records completed!');
EXCEPTION
    WHEN OTHERS THEN
        DBMS_OUTPUT.PUT_LINE('Error seeding HSBA: ' || SQLERRM);
        ROLLBACK;
END;
/

-- =====================================================================
-- Seeding HSBA_DV (Medical Services)
-- =====================================================================
SET SERVEROUTPUT ON;
BEGIN
    DBMS_OUTPUT.PUT_LINE('Seeding HSBA_DV records...');
    DECLARE
        v_ma_hsba NUMBER;
        v_loai_dv_arr SYS.ODCIVARCHAR2LIST := SYS.ODCIVARCHAR2LIST('Xét nghiệm máu', 'Chụp X-Quang', 'Siêu âm', 'CT Scan', 'MRI');
    BEGIN
        FOR i IN 1..50 LOOP
            FOR j IN 1..3 LOOP
                INSERT INTO ADMIN_HOSPITAL.HSBA_DV (MA_HSBA, LOAI_DV, NGAY_DV, MA_KTV, KET_QUA)
                VALUES (
                    i,                                                    -- MA_HSBA
                    v_loai_dv_arr(MOD(j-1, v_loai_dv_arr.COUNT) + 1),    -- LOAI_DV
                    SYSDATE - DBMS_RANDOM.VALUE(0, 50),                 -- NGAY_DV
                    MOD(i + j, 50) + 121,                                 -- MA_KTV (Technician 121-170)
                    CASE WHEN MOD(j, 3) = 0 THEN 'Bình thường' ELSE 'Cần theo dõi' END  -- KET_QUA
                );
            END LOOP;
        END LOOP;
    END;
    
    COMMIT;
    DBMS_OUTPUT.PUT_LINE('Seeding HSBA_DV records completed!');
EXCEPTION
    WHEN OTHERS THEN
        DBMS_OUTPUT.PUT_LINE('Error seeding HSBA_DV: ' || SQLERRM);
        ROLLBACK;
END;
/

-- =====================================================================
-- Seeding DON_THUOC (Prescriptions)
-- =====================================================================
SET SERVEROUTPUT ON;
BEGIN
    DBMS_OUTPUT.PUT_LINE('Seeding DON_THUOC records...');
    DECLARE
        v_ten_thuoc_arr SYS.ODCIVARCHAR2LIST := SYS.ODCIVARCHAR2LIST(
            'Paracetamol', 'Amoxicillin', 'Ibuprofen', 'Metformin', 'Atorvastatin', 
            'Aspirin', 'Omeprazole', 'Lisinopril', 'Amlodipine', 'Metoprolol'
        );
    BEGIN
        FOR i IN 1..50 LOOP
            FOR j IN 1..2 LOOP
                INSERT INTO ADMIN_HOSPITAL.DON_THUOC (MA_HSBA, NGAY_DT, TEN_THUOC, LIEU_DUNG)
                VALUES (
                    i,                                                    -- MA_HSBA
                    SYSDATE - DBMS_RANDOM.VALUE(0, 30),                 -- NGAY_DT
                    v_ten_thuoc_arr(MOD(i + j - 2, v_ten_thuoc_arr.COUNT) + 1),  -- TEN_THUOC
                    'Uống ' || (MOD(j, 3) + 1) || ' viên, ' || (MOD(j, 2) + 2) || ' lần/ngày'  -- LIEU_DUNG
                );
            END LOOP;
        END LOOP;
    END;
    
    COMMIT;
    DBMS_OUTPUT.PUT_LINE('Seeding DON_THUOC records completed!');
EXCEPTION
    WHEN OTHERS THEN
        DBMS_OUTPUT.PUT_LINE('Error seeding DON_THUOC: ' || SQLERRM);
        ROLLBACK;
END;
/


-- ALTER SESSION SET CURRENT_SCHEMA = ADMIN_HOSPITAL;
-- /

-- DELETE FROM ADMIN_HOSPITAL.NHAN_VIEN
-- WHERE REGEXP_LIKE(CCCD, '^(079100|079101|079102)[0-9]{6}$');

-- DELETE FROM ADMIN_HOSPITAL.BENH_NHAN
-- WHERE REGEXP_LIKE(CCCD, '^(079103)[0-9]{6}$');

-- COMMIT;

-- SET SERVEROUTPUT ON;
-- BEGIN
--   FOR u IN (
--     SELECT username
--     FROM dba_users
--     WHERE REGEXP_LIKE(username, '^(079100|079101|079102|079103)[0-9]{6}$')
--   ) LOOP
--     EXECUTE IMMEDIATE 'DROP USER "' || u.username || '" CASCADE';
--     DBMS_OUTPUT.PUT_LINE('Dropped user: ' || u.username);
--   END LOOP;
-- END;

-- /
-- SELECT * FROM dba_users
-- WHERE REGEXP_LIKE(username, '^(079100|079101|079102|079103)[0-9]{6}$');