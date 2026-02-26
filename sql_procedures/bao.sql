-- 1. REVOKE OBJECT PRIVILEGE
CREATE OR REPLACE PROCEDURE sp_RevokeObjectPriv(
    p_grantee IN VARCHAR2,
    p_objname IN VARCHAR2,
    p_priv    IN VARCHAR2,
    p_status  OUT VARCHAR2,
    p_message OUT VARCHAR2
) IS
    v_sql VARCHAR2(1000);
    v_valid_grantee VARCHAR2(128);
    v_valid_objname VARCHAR2(200);
    v_valid_priv    VARCHAR2(128);
BEGIN
    -- Validate inputs to prevent SQL injection
    v_valid_grantee := DBMS_ASSERT.SIMPLE_SQL_NAME(p_grantee);
    v_valid_objname := DBMS_ASSERT.QUALIFIED_SQL_NAME(p_objname);
    v_valid_priv    := DBMS_ASSERT.SIMPLE_SQL_NAME(p_priv);

    v_sql := 'REVOKE ' || v_valid_priv || ' ON ' || v_valid_objname || ' FROM ' || v_valid_grantee;
    EXECUTE IMMEDIATE v_sql;

    p_status  := 'SUCCESS';
    p_message := 'Object privilege revoked successfully';
EXCEPTION
    WHEN OTHERS THEN
        p_status  := 'ERROR';
        p_message := SQLERRM;
END;

-- 2. GRANT ROLE TO USER
CREATE OR REPLACE PROCEDURE sp_GrantRole(
    p_grantee     IN VARCHAR2,
    p_role_name   IN VARCHAR2,
    p_with_admin  IN NUMBER,
    p_status      OUT VARCHAR2,
    p_message     OUT VARCHAR2
) IS
    v_sql VARCHAR2(500);
    v_valid_grantee VARCHAR2(128);
    v_valid_role    VARCHAR2(128);
BEGIN
    -- Validate inputs to prevent SQL injection
    v_valid_grantee := DBMS_ASSERT.SIMPLE_SQL_NAME(p_grantee);
    v_valid_role    := DBMS_ASSERT.SIMPLE_SQL_NAME(p_role_name);

    v_sql := 'GRANT ' || v_valid_role || ' TO ' || v_valid_grantee;
    IF p_with_admin = 1 THEN
        v_sql := v_sql || ' WITH ADMIN OPTION';
    END IF;

    EXECUTE IMMEDIATE v_sql;

    p_status  := 'SUCCESS';
    p_message := 'Role granted successfully';
EXCEPTION
    WHEN OTHERS THEN
        p_status  := 'ERROR';
        p_message := SQLERRM;
END;

-- 3. REVOKE ROLE FROM USER
CREATE OR REPLACE PROCEDURE sp_RevokeRole(
    p_grantee   IN VARCHAR2,
    p_role_name IN VARCHAR2,
    p_status    OUT VARCHAR2,
    p_message   OUT VARCHAR2
) IS
    v_valid_grantee VARCHAR2(128);
    v_valid_role    VARCHAR2(128);
BEGIN
    -- Validate inputs to prevent SQL injection
    v_valid_grantee := DBMS_ASSERT.SIMPLE_SQL_NAME(p_grantee);
    v_valid_role    := DBMS_ASSERT.SIMPLE_SQL_NAME(p_role_name);

    EXECUTE IMMEDIATE
        'REVOKE ' || v_valid_role || ' FROM ' || v_valid_grantee;

    p_status  := 'SUCCESS';
    p_message := 'Role revoked successfully';
EXCEPTION
    WHEN OTHERS THEN
        p_status  := 'ERROR';
        p_message := SQLERRM;
END;

-- 4. GRANT SYSTEM PRIVILEGE
CREATE OR REPLACE PROCEDURE sp_GrantSystemPriv(
    p_grantee     IN VARCHAR2,
    p_priv_name   IN VARCHAR2,
    p_with_admin  IN NUMBER,
    p_status      OUT VARCHAR2,
    p_message     OUT VARCHAR2
) IS
    v_sql VARCHAR2(500);
    v_valid_grantee VARCHAR2(128);
    v_valid_priv    VARCHAR2(128);
BEGIN
    -- Validate inputs to prevent SQL injection
    v_valid_grantee := DBMS_ASSERT.SIMPLE_SQL_NAME(p_grantee);
    v_valid_priv    := DBMS_ASSERT.SIMPLE_SQL_NAME(p_priv_name);

    v_sql := 'GRANT ' || v_valid_priv || ' TO ' || v_valid_grantee;
    IF p_with_admin = 1 THEN
        v_sql := v_sql || ' WITH ADMIN OPTION';
    END IF;

    EXECUTE IMMEDIATE v_sql;

    p_status  := 'SUCCESS';
    p_message := 'System privilege granted successfully';
EXCEPTION
    WHEN OTHERS THEN
        p_status  := 'ERROR';
        p_message := SQLERRM;
END;

-- 5. REVOKE SYSTEM PRIVILEGE
CREATE OR REPLACE PROCEDURE sp_RevokeSystemPriv(
    p_grantee   IN VARCHAR2,
    p_priv_name IN VARCHAR2,
    p_status    OUT VARCHAR2,
    p_message   OUT VARCHAR2
) IS
    v_valid_grantee VARCHAR2(128);
    v_valid_priv    VARCHAR2(128);
BEGIN
    -- Validate inputs to prevent SQL injection
    v_valid_grantee := DBMS_ASSERT.SIMPLE_SQL_NAME(p_grantee);
    v_valid_priv    := DBMS_ASSERT.SIMPLE_SQL_NAME(p_priv_name);

    EXECUTE IMMEDIATE
        'REVOKE ' || v_valid_priv || ' FROM ' || v_valid_grantee;

    p_status  := 'SUCCESS';
    p_message := 'System privilege revoked successfully';
EXCEPTION
    WHEN OTHERS THEN
        p_status  := 'ERROR';
        p_message := SQLERRM;
END;

-- 6. GET ALL DATABASE OBJECTS
CREATE OR REPLACE PROCEDURE sp_GetAllObjects(
    p_cursor OUT SYS_REFCURSOR
) IS
BEGIN
    OPEN p_cursor FOR
        SELECT owner, object_name, object_type
        FROM   dba_objects
        WHERE  object_type IN ('TABLE', 'VIEW')
          AND owner NOT IN ('SYS', 'SYSTEM', 'CTXSYS', 'MDSYS', 'OLAPSYS', 'WMSYS', 'XDB')
        ORDER BY owner, object_name;
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20200, 'Failed to get database objects: ' || SQLERRM);
END;

-- 7. GET TABLE COLUMNS
CREATE OR REPLACE PROCEDURE sp_GetColumns(
    p_table_name IN VARCHAR2,
    p_cursor     OUT SYS_REFCURSOR
) IS
    v_valid_table VARCHAR2(128);
BEGIN
    -- Validate input to prevent SQL injection
    v_valid_table := DBMS_ASSERT.SIMPLE_SQL_NAME(p_table_name);

    OPEN p_cursor FOR
        SELECT column_name, data_type, nullable
        FROM   dba_tab_columns
        WHERE  table_name = UPPER(v_valid_table)
        ORDER BY column_id;
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20201, 'Failed to get columns: ' || SQLERRM);
END;

-- 8. GET EXISTING USER PRIVILEGES
CREATE OR REPLACE PROCEDURE sp_GetExistingPrivs(
    p_grantee IN VARCHAR2,
    p_cursor  OUT SYS_REFCURSOR
) IS
    v_valid_grantee VARCHAR2(128);
BEGIN
    -- Validate input to prevent SQL injection
    v_valid_grantee := DBMS_ASSERT.SIMPLE_SQL_NAME(p_grantee);

    OPEN p_cursor FOR
        SELECT privilege, owner, table_name, grantable
        FROM   dba_tab_privs
        WHERE  grantee = UPPER(v_valid_grantee);
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20202, 'Failed to get existing privileges: ' || SQLERRM);
END;