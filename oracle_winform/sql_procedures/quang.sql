CREATE OR REPLACE PROCEDURE sp_GetRoles(
    p_cursor OUT SYS_REFCURSOR
) AS
BEGIN
    OPEN p_cursor FOR
        SELECT role, 
               (SELECT COUNT(DISTINCT grantee)
                FROM dba_role_privs
                WHERE granted_role = r.role
                AND grantee NOT IN ('SYS', 'SYSTEM')) AS user_count,
                u.ctime as created,
                CASE 
                    WHEN r.password_required = 'YES' THEN 1 
                    ELSE 0 
                END AS has_password
        FROM dba_roles r
        JOIN sys.user$ u on r.role = u.name
        WHERE u.type# = 0 -- 0 la role / 1 la user
        AND r.oracle_maintained = 'N';
END;


CREATE OR REPLACE PROCEDURE sp_GetRoleDetail(
    p_role_name IN VARCHAR2,
    p_users_no_role OUT SYS_REFCURSOR,
    p_role_users OUT SYS_REFCURSOR
) AS
BEGIN
    OPEN p_users_no_role FOR
        SELECT username
        FROM dba_users
        WHERE oracle_maintained = 'N'
        AND username NOT IN (SELECT grantee FROM dba_role_privs);
    
    OPEN p_role_users FOR
        SELECT grantee AS username
        FROM dba_role_privs
        WHERE granted_role = p_role_name
        AND grantee NOT IN ('SYS', 'SYSTEM');
        
    -- thêm proc lấy privilige vào đây
END;


CREATE OR REPLACE PROCEDURE sp_CreateRole(
    p_role_name IN VARCHAR2,
    p_password IN VARCHAR2 DEFAULT NULL
)
IS
    v_valid_name VARCHAR2(128);
BEGIN
    -- Validate role name to prevent SQL injection
    v_valid_name := DBMS_ASSERT.SIMPLE_SQL_NAME(p_role_name);
    
    IF p_password IS NOT NULL AND LENGTH(TRIM(p_password)) > 0 THEN
        EXECUTE IMMEDIATE 'CREATE ROLE ' || v_valid_name || ' IDENTIFIED BY ' || DBMS_ASSERT.ENQUOTE_LITERAL(p_password);
    ELSE    
        EXECUTE IMMEDIATE 'CREATE ROLE ' || v_valid_name;
    END IF;
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20101, 'Failed to create role: ' || SQLERRM);
END;


CREATE OR REPLACE PROCEDURE sp_DropRole(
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


-- Cấp quyền trên toàn bộ bảng/view (SELECT, INSERT, UPDATE, DELETE)
CREATE OR REPLACE PROCEDURE sp_GrantObjectPriv(
    p_grantee IN VARCHAR2, 
    p_objname IN VARCHAR2, 
    p_priv IN VARCHAR2, 
    p_with_grant IN NUMBER,  -- 1 = WITH GRANT OPTION, 0 = without
    p_status OUT VARCHAR2,
    p_message OUT VARCHAR2
) AS
    v_grant_option VARCHAR2(30) := '';
BEGIN
    IF p_with_grant = 1 THEN
        v_grant_option := ' WITH GRANT OPTION';
    END IF;

    EXECUTE IMMEDIATE 'GRANT ' || p_priv || 
                      ' ON '   || DBMS_ASSERT.SQL_OBJECT_NAME(p_objname) || 
                      ' TO '   || DBMS_ASSERT.SIMPLE_SQL_NAME(p_grantee) || 
                      v_grant_option;

    p_status := 'SUCCESS';
    p_message := 'Đã cấp quyền ' || p_priv || ' trên ' || p_objname || ' cho ' || p_grantee;
EXCEPTION
    WHEN OTHERS THEN
        p_status := 'ERROR';
        p_message := 'Lỗi: ' || SQLERRM;
END;


-- Cấp quyền trên từng cột cụ thể (Chỉ hỗ trợ UPDATE, INSERT, hoặc REFERENCES)
CREATE OR REPLACE PROCEDURE sp_GrantColumnPriv(
    p_grantee IN VARCHAR2, 
    p_table IN VARCHAR2, 
    p_column IN VARCHAR2, 
    p_priv IN VARCHAR2,
    p_status OUT VARCHAR2,
    p_message OUT VARCHAR2
) AS
BEGIN
    EXECUTE IMMEDIATE 'GRANT ' || p_priv ||
                      ' ('     || DBMS_ASSERT.SIMPLE_SQL_NAME(p_column)  || ') ' ||
                      ' ON '   || DBMS_ASSERT.SQL_OBJECT_NAME(p_table) || 
                      ' TO '   || DBMS_ASSERT.SIMPLE_SQL_NAME(p_grantee);

    p_status := 'SUCCESS';
    p_message := 'Đã cấp quyền ' || p_priv || ' trên cột ' || p_column || ' của bảng ' || p_table || ' cho ' || p_grantee;
EXCEPTION
    WHEN OTHERS THEN
        p_status := 'ERROR';
        p_message := 'Lỗi: ' || SQLERRM;
END;