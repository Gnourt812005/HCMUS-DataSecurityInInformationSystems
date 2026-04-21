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