-- 1. CREATE ROLE
CREATE OR REPLACE PROCEDURE sp_create_role(
    p_role_name IN VARCHAR2
)
IS
    v_valid_name VARCHAR2(128);
BEGIN
    -- Validate role name to prevent SQL injection
    v_valid_name := DBMS_ASSERT.SIMPLE_SQL_NAME(p_role_name);
    EXECUTE IMMEDIATE 'CREATE ROLE ' || v_valid_name;
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20101, 'Failed to create role: ' || SQLERRM);
END;

-- 2. DROP ROLE
CREATE OR REPLACE PROCEDURE sp_drop_role(
    p_role_name IN VARCHAR2
)
IS
    v_valid_name VARCHAR2(128);
BEGIN
    -- Validate role name to prevent SQL injection
    v_valid_name := DBMS_ASSERT.SIMPLE_SQL_NAME(p_role_name);
    EXECUTE IMMEDIATE 'DROP ROLE ' || v_valid_name;
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20102, 'Failed to drop role: ' || SQLERRM);
END;

-- 3. GRANT ROLE TO ROLE (WITH CYCLE CHECK + ADMIN OPTION)
CREATE OR REPLACE PROCEDURE sp_grant_role(
    p_parent_role IN VARCHAR2,
    p_child_role  IN VARCHAR2,
    p_with_admin  IN INT  -- 1 = WITH ADMIN OPTION, 0 = no
)
IS
    v_count INT;
    v_sql   VARCHAR2(500);
    v_valid_parent VARCHAR2(128);
    v_valid_child  VARCHAR2(128);
BEGIN
    -- Validate role names to prevent SQL injection
    v_valid_parent := DBMS_ASSERT.SIMPLE_SQL_NAME(p_parent_role);
    v_valid_child  := DBMS_ASSERT.SIMPLE_SQL_NAME(p_child_role);

    -- Check role cycle
    SELECT COUNT(*) INTO v_count
    FROM dba_role_privs
    START WITH grantee = v_valid_child
    CONNECT BY PRIOR granted_role = grantee
    AND granted_role = v_valid_parent;

    IF v_count > 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Role hierarchy cycle detected');
    END IF;

    -- Build GRANT SQL
    v_sql := 'GRANT ' || v_valid_child || ' TO ' || v_valid_parent;

    IF p_with_admin = 1 THEN
        v_sql := v_sql || ' WITH ADMIN OPTION';
    END IF;

    EXECUTE IMMEDIATE v_sql;
EXCEPTION
    WHEN OTHERS THEN
        IF SQLCODE = -20001 THEN
            RAISE; -- Re-raise cycle detection error
        ELSE
            RAISE_APPLICATION_ERROR(-20103, 'Failed to grant role: ' || SQLERRM);
        END IF;
END;

-- 4. REVOKE ROLE FROM ROLE
CREATE OR REPLACE PROCEDURE sp_revoke_role(
    p_parent_role IN VARCHAR2,
    p_child_role  IN VARCHAR2
)
IS
    v_valid_parent VARCHAR2(128);
    v_valid_child  VARCHAR2(128);
BEGIN
    -- Validate role names to prevent SQL injection
    v_valid_parent := DBMS_ASSERT.SIMPLE_SQL_NAME(p_parent_role);
    v_valid_child  := DBMS_ASSERT.SIMPLE_SQL_NAME(p_child_role);

    EXECUTE IMMEDIATE
        'REVOKE ' || v_valid_child || ' FROM ' || v_valid_parent;
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20104, 'Failed to revoke role: ' || SQLERRM);
END;

-- 5. GRANT PRIVILEGE TO ROLE (WITH ADMIN OPTION)
CREATE OR REPLACE PROCEDURE sp_grant_privilege(
    p_role_name   IN VARCHAR2,
    p_privilege   IN VARCHAR2, -- ví dụ: SELECT ON HR.EMPLOYEES
    p_with_admin  IN INT    -- 1 = WITH ADMIN OPTION, 0 = no
)
IS
    v_sql VARCHAR2(1000);
BEGIN
    v_sql := 'GRANT ' || p_privilege || ' TO ' || p_role_name;

    IF p_with_admin = 1 THEN
        v_sql := v_sql || ' WITH ADMIN OPTION';
    END IF;

    EXECUTE IMMEDIATE v_sql;
END;