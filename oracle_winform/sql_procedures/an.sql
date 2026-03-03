CREATE OR REPLACE PROCEDURE sp_CreateUser(
    p_username IN VARCHAR2,
    p_password IN VARCHAR2
)
    IS
    v_sql VARCHAR2(500);
    v_valid_username VARCHAR2(128);
BEGIN

    v_valid_username := DBMS_ASSERT.SIMPLE_SQL_NAME(p_username);

    v_sql :=
            'CREATE USER ' || v_valid_username ||
            ' IDENTIFIED BY "' || p_password || '"' ||
            ' DEFAULT TABLESPACE USERS TEMPORARY TABLESPACE TEMP';

    EXECUTE IMMEDIATE v_sql;

    EXECUTE IMMEDIATE
        'GRANT CREATE SESSION TO ' || v_valid_username;

EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001,
                                'sp_CreateUser failed: ' || SQLERRM);
END;
/

CREATE OR REPLACE PROCEDURE sp_DropUser(
    p_username IN VARCHAR2
)
    IS
    v_sql VARCHAR2(200);
    v_valid_username VARCHAR2(128);
BEGIN

    v_valid_username := DBMS_ASSERT.SIMPLE_SQL_NAME(p_username);

    v_sql := 'DROP USER ' || v_valid_username || ' CASCADE';

    EXECUTE IMMEDIATE v_sql;

EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20002,
                                'sp_DropUser failed: ' || SQLERRM);
END;
/

CREATE OR REPLACE PROCEDURE sp_AlterUser(
    p_username IN VARCHAR2,
    p_password IN VARCHAR2
)
    IS
    v_sql VARCHAR2(500);
    v_valid_username VARCHAR2(128);
BEGIN

    v_valid_username := DBMS_ASSERT.SIMPLE_SQL_NAME(p_username);

    v_sql :=
            'ALTER USER ' || v_valid_username ||
            ' IDENTIFIED BY "' || p_password || '"';

    EXECUTE IMMEDIATE v_sql;

EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20003,
                                'sp_AlterUser failed: ' || SQLERRM);
END;
/

CREATE OR REPLACE PROCEDURE sp_GetUsers(
    p_cursor OUT SYS_REFCURSOR
)
    IS
BEGIN

    OPEN p_cursor FOR
        SELECT
            username,
            created,
            default_tablespace,
            profile,
            account_status
        FROM dba_users
        ORDER BY username;

EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20004,
                                'sp_GetUsers failed: ' || SQLERRM);
END;
/


CREATE OR REPLACE PROCEDURE sp_GrantToUser (
    p_username   IN VARCHAR2,
    p_privilege  IN VARCHAR2,
    p_with_option IN NUMBER
)
AUTHID CURRENT_USER
IS
    v_sql VARCHAR2(500);
BEGIN
    
    v_sql := 'GRANT ' || p_privilege || ' TO ' || DBMS_ASSERT.SIMPLE_SQL_NAME(p_username);

    IF p_with_option = 1 THEN
        v_sql := v_sql || ' WITH GRANT OPTION';
    END IF;

    EXECUTE IMMEDIATE v_sql;
END;
/

-- BEGIN
--     -- Gọi procedure để gán quyền kèm theo WITH GRANT OPTION (số 1)
--     sp_GrantToUser('NV_KETOAN_01', 'SELECT ON DBSNMP.BSLN_METRIC_DEFAULTS', 1);
--     COMMIT;
-- END;
-- /
-- -- 3. Xem kết quả (Bằng chứng Task 2)
-- SELECT grantee, privilege, grantable
-- FROM dba_tab_privs
-- WHERE grantee = 'NV_KETOAN_01'
--   AND table_name = 'BSLN_METRIC_DEFAULTS';
