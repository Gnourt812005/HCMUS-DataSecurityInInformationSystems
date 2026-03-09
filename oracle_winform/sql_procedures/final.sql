-- =============================================================================
-- ORACLE DATABASE USER AND ROLE MANAGEMENT - FINAL CONSOLIDATED PACKAGE
-- =============================================================================
-- All procedures are now in PKG_USER_ROLE_MGMT package for:
--   ? Easier permission management (single GRANT)
--   ? Better organization
--   ? Version control
--   ? Consistent error handling
-- =============================================================================

-- =============================================================================
-- PACKAGE SPECIFICATION (Interface)
-- =============================================================================
CREATE OR REPLACE PACKAGE PKG_USER_ROLE_MGMT 
AUTHID CURRENT_USER
AS
    -- ============= USER MANAGEMENT =============
    
    PROCEDURE sp_GetUsers(
        p_cursor OUT SYS_REFCURSOR,
        p_search IN VARCHAR2 DEFAULT NULL,
        p_role_name IN VARCHAR2 DEFAULT NULL,
        p_page IN NUMBER DEFAULT 1,
        p_size IN NUMBER DEFAULT 20
    );
    
    PROCEDURE sp_CreateUser(
        p_username IN VARCHAR2,
        p_password IN VARCHAR2,
        p_default_tablespace IN VARCHAR2 DEFAULT NULL,
        p_temporary_tablespace IN VARCHAR2 DEFAULT NULL,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    );
    
    PROCEDURE sp_DropUser(
        p_username IN VARCHAR2,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    );
    
    PROCEDURE sp_AlterUser(
        p_username IN VARCHAR2,
        p_password IN VARCHAR2 DEFAULT NULL,
        p_default_tablespace IN VARCHAR2 DEFAULT NULL,
        p_temporary_tablespace IN VARCHAR2 DEFAULT NULL,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    );

    PROCEDURE sp_GrantToUser(
        p_username IN VARCHAR2,
        p_privilege IN VARCHAR2,
        p_with_option IN NUMBER,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    );
    
    -- ============= ROLE MANAGEMENT =============
    
    PROCEDURE sp_GetRoles(
        p_cursor OUT SYS_REFCURSOR,
        p_search IN VARCHAR2 DEFAULT NULL,
        p_page IN NUMBER DEFAULT 1,
        p_size IN NUMBER DEFAULT 20
    );
    
    PROCEDURE sp_GetRoleInfo(
        p_role_name IN VARCHAR2,
        p_info OUT SYS_REFCURSOR,
        p_sys_privs OUT SYS_REFCURSOR,
        p_obj_privs OUT SYS_REFCURSOR
    );
    
    PROCEDURE sp_CreateRole(
        p_role_name IN VARCHAR2,
        p_password IN VARCHAR2 DEFAULT NULL,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    );
    
    PROCEDURE sp_DropRole(
        p_role_name IN VARCHAR2,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    );

    PROCEDURE sp_UpdateRolePassword(
        p_role_name IN VARCHAR2,
        p_password IN VARCHAR2 DEFAULT NULL,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    );
    
    -- ============= PRIVILEGE MANAGEMENT =============
    
    PROCEDURE sp_GrantObjectPriv(
        p_grantee IN VARCHAR2,
        p_objname IN VARCHAR2,
        p_priv IN VARCHAR2,
        p_with_grant IN NUMBER,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    );
    
    PROCEDURE sp_GrantColumnPriv(
        p_grantee IN VARCHAR2,
        p_table IN VARCHAR2,
        p_column IN VARCHAR2,
        p_priv IN VARCHAR2,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    );
    
    PROCEDURE sp_RevokeObjectPriv(
        p_grantee IN VARCHAR2,
        p_objname IN VARCHAR2,
        p_priv IN VARCHAR2,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    );
    
    PROCEDURE sp_GrantRole(
        p_grantee IN VARCHAR2,
        p_role_name IN VARCHAR2,
        p_with_admin IN NUMBER,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    );
    
    PROCEDURE sp_RevokeRole(
        p_grantee IN VARCHAR2,
        p_role_name IN VARCHAR2,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    );
    
    PROCEDURE sp_GrantSystemPriv(
        p_grantee IN VARCHAR2,
        p_priv_name IN VARCHAR2,
        p_with_admin IN NUMBER,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    );
    
    PROCEDURE sp_RevokeSystemPriv(
        p_grantee IN VARCHAR2,
        p_priv_name IN VARCHAR2,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    );
    
    -- ============= METADATA =============

    PROCEDURE sp_GetAllObjects(
        p_cursor OUT SYS_REFCURSOR,
        p_search IN VARCHAR2 DEFAULT NULL,
        p_object_type IN VARCHAR2 DEFAULT NULL,
        p_scope IN VARCHAR2 DEFAULT 'USER',
        p_page IN NUMBER DEFAULT 1,
        p_size IN NUMBER DEFAULT 50
    );

    PROCEDURE sp_GetColumns(
        p_table_name IN VARCHAR2,
        p_cursor OUT SYS_REFCURSOR
    );

    PROCEDURE sp_GetExistingPrivs(
        p_grantee IN VARCHAR2,
        p_cursor OUT SYS_REFCURSOR
    );

    PROCEDURE sp_GetUserSysPrivs(
        p_grantee IN VARCHAR2,
        p_cursor OUT SYS_REFCURSOR
    );

    PROCEDURE sp_GetAllSysPrivs(
        p_cursor OUT SYS_REFCURSOR
    );

    PROCEDURE sp_GetTablespaces(
        p_cursor OUT SYS_REFCURSOR
    );

    PROCEDURE sp_GetTemporaryTablespaces(
        p_cursor OUT SYS_REFCURSOR
    );

END PKG_USER_ROLE_MGMT;
/

-- =============================================================================
-- PACKAGE BODY (Implementation)
-- =============================================================================
CREATE OR REPLACE PACKAGE BODY PKG_USER_ROLE_MGMT AS

    -- =============================================================================
    -- USER MANAGEMENT PROCEDURES
    -- =============================================================================
    
    /**
     * Get paginated list of database users (with optional role filter)
     * @param p_cursor - Output cursor with user data
     * @param p_search - Optional search term
     * @param p_role_name - Optional role filter (NULL = all users, provided = users with that role)
     * @param p_page - Page number (1-based, default 1)
     * @param p_size - Number of records per page (default 20)
     */
    PROCEDURE sp_GetUsers(
        p_cursor OUT SYS_REFCURSOR,
        p_search IN VARCHAR2 DEFAULT NULL,
        p_role_name IN VARCHAR2 DEFAULT NULL,
        p_page IN NUMBER DEFAULT 1,
        p_size IN NUMBER DEFAULT 20
    ) AS
        v_offset NUMBER;
        v_search_pattern VARCHAR2(200);
        v_error_msg VARCHAR2(4000);
    BEGIN
        v_offset := (p_page - 1) * p_size;
        
        IF p_search IS NOT NULL AND LENGTH(TRIM(p_search)) > 0 THEN
            v_search_pattern := '%' || UPPER(TRIM(p_search)) || '%';
        END IF;
        
        -- If role_name is provided, get users WITH that role
        IF p_role_name IS NOT NULL THEN
            OPEN p_cursor FOR
                SELECT * FROM (
                    SELECT 
                        rp.grantee AS username,
                        u.created,
                        u.default_tablespace,
                        u.temporary_tablespace,
                        u.profile,
                        u.account_status,
                        ROW_NUMBER() OVER (ORDER BY rp.grantee) AS rn,
                        COUNT(*) OVER () AS total_count
                    FROM dba_role_privs rp
                    JOIN dba_users u ON rp.grantee = u.username
                    WHERE rp.granted_role = p_role_name
                      AND rp.grantee NOT IN ('SYS', 'SYSTEM')
                      AND (v_search_pattern IS NULL OR UPPER(rp.grantee) LIKE v_search_pattern)
                )
                WHERE rn > v_offset AND rn <= (v_offset + p_size)
                ORDER BY username;
        ELSE
            -- If role_name is NULL, get ALL users
            OPEN p_cursor FOR
                SELECT * FROM (
                    SELECT 
                        u.username,
                        u.created,
                        u.default_tablespace,
                        u.temporary_tablespace,
                        u.profile,
                        u.account_status,
                        ROW_NUMBER() OVER (ORDER BY u.username) AS rn,
                        COUNT(*) OVER () AS total_count
                    FROM dba_users u
                    WHERE u.oracle_maintained = 'N'
                      AND (v_search_pattern IS NULL OR UPPER(u.username) LIKE v_search_pattern)
                )
                WHERE rn > v_offset AND rn <= (v_offset + p_size)
                ORDER BY username;
        END IF;
            
    EXCEPTION
        WHEN OTHERS THEN
            v_error_msg := SQLERRM;
            OPEN p_cursor FOR
                SELECT 
                    'ERROR' AS status,
                    v_error_msg AS error_message
                FROM DUAL;
    END sp_GetUsers;
    
    /**
     * Create a new database user
     * @param p_username - Username for new user
     * @param p_password - Password for new user
     * @param p_default_tablespace - Default tablespace (NULL = USERS)
     * @param p_temporary_tablespace - Temporary tablespace (NULL = TEMP)
     * @param p_status - Output status (SUCCESS/ERROR)
     * @param p_message - Output message
     */
    PROCEDURE sp_CreateUser(
        p_username IN VARCHAR2,
        p_password IN VARCHAR2,
        p_default_tablespace IN VARCHAR2 DEFAULT NULL,
        p_temporary_tablespace IN VARCHAR2 DEFAULT NULL,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    ) AS
        v_sql VARCHAR2(500);
        v_valid_username VARCHAR2(128);
        v_default_ts VARCHAR2(128);
        v_temp_ts VARCHAR2(128);
    BEGIN
        -- Validate inputs
        IF p_username IS NULL OR LENGTH(TRIM(p_username)) = 0 THEN
            p_status := 'ERROR';
            p_message := 'Username cannot be empty';
            RETURN;
        END IF;

        IF p_password IS NULL OR LENGTH(TRIM(p_password)) = 0 THEN
            p_status := 'ERROR';
            p_message := 'Password cannot be empty';
            RETURN;
        END IF;

        v_valid_username := DBMS_ASSERT.SIMPLE_SQL_NAME(p_username);

        -- Use provided tablespace or default to USERS/TEMP
        IF p_default_tablespace IS NOT NULL AND LENGTH(TRIM(p_default_tablespace)) > 0 THEN
            v_default_ts := DBMS_ASSERT.SIMPLE_SQL_NAME(p_default_tablespace);
        ELSE
            v_default_ts := 'USERS';
        END IF;

        IF p_temporary_tablespace IS NOT NULL AND LENGTH(TRIM(p_temporary_tablespace)) > 0 THEN
            v_temp_ts := DBMS_ASSERT.SIMPLE_SQL_NAME(p_temporary_tablespace);
        ELSE
            v_temp_ts := 'TEMP';
        END IF;

        v_sql := 'CREATE USER ' || v_valid_username ||
                 ' IDENTIFIED BY "' || p_password || '"' ||
                 ' DEFAULT TABLESPACE ' || v_default_ts ||
                 ' TEMPORARY TABLESPACE ' || v_temp_ts;

        EXECUTE IMMEDIATE v_sql;

        -- Grant CREATE SESSION by default
        EXECUTE IMMEDIATE 'GRANT CREATE SESSION TO ' || v_valid_username;

        p_status := 'SUCCESS';
        p_message := 'User ' || UPPER(p_username) || ' created successfully';

    EXCEPTION
        WHEN OTHERS THEN
            p_status := 'ERROR';
            p_message := 'Failed to create user: ' || SQLERRM;
    END sp_CreateUser;
    
    /**
     * Drop a database user
     * @param p_username - Username to drop
     * @param p_status - Output status (SUCCESS/ERROR)
     * @param p_message - Output message
     */
    PROCEDURE sp_DropUser(
        p_username IN VARCHAR2,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    ) AS
        v_sql VARCHAR2(200);
        v_valid_username VARCHAR2(128);
    BEGIN
        -- Validate username
        IF p_username IS NULL OR LENGTH(TRIM(p_username)) = 0 THEN
            p_status := 'ERROR';
            p_message := 'Username cannot be empty';
            RETURN;
        END IF;
        
        -- Prevent dropping system users
        IF UPPER(p_username) IN ('SYS', 'SYSTEM', 'DBSNMP', 'SYSMAN') THEN
            p_status := 'ERROR';
            p_message := 'Cannot drop system user';
            RETURN;
        END IF;
        
        v_valid_username := DBMS_ASSERT.SIMPLE_SQL_NAME(p_username);
        v_sql := 'DROP USER ' || v_valid_username || ' CASCADE';
        
        EXECUTE IMMEDIATE v_sql;
        
        p_status := 'SUCCESS';
        p_message := 'User ' || UPPER(p_username) || ' dropped successfully';
        
    EXCEPTION
        WHEN OTHERS THEN
            p_status := 'ERROR';
            p_message := 'Failed to drop user: ' || SQLERRM;
    END sp_DropUser;
    
    /**
     * Alter user - Update password and/or tablespaces
     * @param p_username - Username to alter
     * @param p_password - New password (NULL = no change)
     * @param p_default_tablespace - New default tablespace (NULL = no change)
     * @param p_temporary_tablespace - New temporary tablespace (NULL = no change)
     * @param p_status - Output status (SUCCESS/ERROR)
     * @param p_message - Output message
     */
    PROCEDURE sp_AlterUser(
        p_username IN VARCHAR2,
        p_password IN VARCHAR2 DEFAULT NULL,
        p_default_tablespace IN VARCHAR2 DEFAULT NULL,
        p_temporary_tablespace IN VARCHAR2 DEFAULT NULL,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    ) AS
        v_sql VARCHAR2(500);
        v_valid_username VARCHAR2(128);
        v_changes NUMBER := 0;
    BEGIN
        -- Validate username
        IF p_username IS NULL OR LENGTH(TRIM(p_username)) = 0 THEN
            p_status := 'ERROR';
            p_message := 'Username cannot be empty';
            RETURN;
        END IF;

        v_valid_username := DBMS_ASSERT.SIMPLE_SQL_NAME(p_username);

        -- Build ALTER USER statement
        v_sql := 'ALTER USER ' || v_valid_username;

        -- Add password change
        IF p_password IS NOT NULL AND LENGTH(TRIM(p_password)) > 0 THEN
            v_sql := v_sql || ' IDENTIFIED BY "' || p_password || '"';
            v_changes := v_changes + 1;
        END IF;

        -- Add default tablespace change
        IF p_default_tablespace IS NOT NULL AND LENGTH(TRIM(p_default_tablespace)) > 0 THEN
            v_sql := v_sql || ' DEFAULT TABLESPACE ' || DBMS_ASSERT.SIMPLE_SQL_NAME(p_default_tablespace);
            v_changes := v_changes + 1;
        END IF;

        -- Add temporary tablespace change
        IF p_temporary_tablespace IS NOT NULL AND LENGTH(TRIM(p_temporary_tablespace)) > 0 THEN
            v_sql := v_sql || ' TEMPORARY TABLESPACE ' || DBMS_ASSERT.SIMPLE_SQL_NAME(p_temporary_tablespace);
            v_changes := v_changes + 1;
        END IF;

        -- If no changes specified, return error
        IF v_changes = 0 THEN
            p_status := 'ERROR';
            p_message := 'No changes specified (password, default_tablespace, or temporary_tablespace required)';
            RETURN;
        END IF;

        EXECUTE IMMEDIATE v_sql;

        p_status := 'SUCCESS';
        p_message := 'User ' || UPPER(p_username) || ' updated successfully';

    EXCEPTION
        WHEN OTHERS THEN
            p_status := 'ERROR';
            p_message := 'Failed to alter user: ' || SQLERRM;
    END sp_AlterUser;

    /**
     * Grant privilege to user
     * @param p_username - Username to grant privilege to
     * @param p_privilege - Privilege string (e.g., "SELECT ON HR.EMPLOYEES")
     * @param p_with_option - 1 = WITH GRANT OPTION, 0 = without
     * @param p_status - Output status (SUCCESS/ERROR)
     * @param p_message - Output message
     */
    PROCEDURE sp_GrantToUser(
        p_username IN VARCHAR2,
        p_privilege IN VARCHAR2,
        p_with_option IN NUMBER,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    ) AS
        v_sql VARCHAR2(500);
    BEGIN
        v_sql := 'GRANT ' || p_privilege || ' TO ' || DBMS_ASSERT.SIMPLE_SQL_NAME(p_username);
        
        IF p_with_option = 1 THEN
            v_sql := v_sql || ' WITH GRANT OPTION';
        END IF;
        
        EXECUTE IMMEDIATE v_sql;
        
        p_status := 'SUCCESS';
        p_message := 'Privilege granted successfully to ' || UPPER(p_username);
        
    EXCEPTION
        WHEN OTHERS THEN
            p_status := 'ERROR';
            p_message := 'Failed to grant privilege: ' || SQLERRM;
    END sp_GrantToUser;
    
    -- =============================================================================
    -- ROLE MANAGEMENT PROCEDURES
    -- =============================================================================
    
    /**
     * Get paginated list of database roles
     * @param p_cursor - Output cursor with role data
     * @param p_search - Optional search term (searches role name)
     * @param p_page - Page number (1-based, default 1)
     * @param p_size - Number of records per page (default 20)
     */
    PROCEDURE sp_GetRoles(
        p_cursor OUT SYS_REFCURSOR,
        p_search IN VARCHAR2 DEFAULT NULL,
        p_page IN NUMBER DEFAULT 1,
        p_size IN NUMBER DEFAULT 20
    ) AS
        v_offset NUMBER;
        v_search_pattern VARCHAR2(200);
        v_error_msg VARCHAR2(4000);
    BEGIN
        -- Calculate offset for pagination
        v_offset := (p_page - 1) * p_size;
        
        -- Prepare search pattern if provided
        IF p_search IS NOT NULL AND LENGTH(TRIM(p_search)) > 0 THEN
            v_search_pattern := '%' || UPPER(TRIM(p_search)) || '%';
        END IF;
        
        -- Open cursor with paginated results
        OPEN p_cursor FOR
            SELECT * FROM (
                SELECT 
                    r.role,
                    (SELECT COUNT(DISTINCT grantee)
                     FROM dba_role_privs
                     WHERE granted_role = r.role
                     AND grantee NOT IN ('SYS', 'SYSTEM')) AS user_count,
                    u.ctime AS created,
                    CASE 
                        WHEN r.password_required = 'YES' THEN 1 
                        ELSE 0 
                    END AS has_password,
                    ROW_NUMBER() OVER (ORDER BY r.role) AS rn,
                    COUNT(*) OVER () AS total_count
                FROM dba_roles r
                JOIN sys.user$ u ON r.role = u.name
                WHERE u.type# = 0  -- 0 = role, 1 = user
                  AND r.oracle_maintained = 'N'
                  AND (v_search_pattern IS NULL OR UPPER(r.role) LIKE v_search_pattern)
            )
            WHERE rn > v_offset AND rn <= (v_offset + p_size)
            ORDER BY role;
            
    EXCEPTION
        WHEN OTHERS THEN
            -- Capture error message into variable
            v_error_msg := SQLERRM;
            -- Return error in cursor
            OPEN p_cursor FOR
                SELECT 
                    'ERROR' AS status,
                    v_error_msg AS error_message
                FROM DUAL;
    END sp_GetRoles;
    
    /**
     * Get role information with privileges
     * @param p_role_name - Role name
     * @param p_info - Basic role info cursor
     * @param p_sys_privs - System privileges cursor
     * @param p_obj_privs - Object privileges cursor
     */
    PROCEDURE sp_GetRoleInfo(
        p_role_name IN VARCHAR2,
        p_info OUT SYS_REFCURSOR,
        p_sys_privs OUT SYS_REFCURSOR,
        p_obj_privs OUT SYS_REFCURSOR
    ) AS
        v_error_msg VARCHAR2(4000);
    BEGIN
        -- Basic role information
        OPEN p_info FOR
            SELECT 
                r.role,
                u.ctime AS created,
                CASE WHEN r.password_required = 'YES' THEN 1 ELSE 0 END AS has_password,
                (SELECT COUNT(DISTINCT grantee)
                 FROM dba_role_privs
                 WHERE granted_role = r.role
                   AND grantee NOT IN ('SYS', 'SYSTEM')) AS user_count,
                (SELECT COUNT(*)
                 FROM dba_sys_privs
                 WHERE grantee = r.role) AS sys_priv_count,
                (SELECT COUNT(*)
                 FROM dba_tab_privs
                 WHERE grantee = r.role) AS obj_priv_count
            FROM dba_roles r
            JOIN sys.user$ u ON r.role = u.name
            WHERE r.role = p_role_name
              AND u.type# = 0;
        
        -- System privileges
        OPEN p_sys_privs FOR
            SELECT privilege, admin_option
            FROM dba_sys_privs
            WHERE grantee = p_role_name
            ORDER BY privilege;
        
        -- Object privileges
        OPEN p_obj_privs FOR
            SELECT 
                owner,
                table_name,
                privilege,
                grantable
            FROM dba_tab_privs
            WHERE grantee = p_role_name
            ORDER BY owner, table_name, privilege;
            
    EXCEPTION
        WHEN OTHERS THEN
            v_error_msg := SQLERRM;
            OPEN p_info FOR SELECT 'ERROR' AS status, v_error_msg AS error_message FROM DUAL;
            OPEN p_sys_privs FOR SELECT NULL AS privilege FROM DUAL WHERE 1=0;
            OPEN p_obj_privs FOR SELECT NULL AS privilege FROM DUAL WHERE 1=0;
    END sp_GetRoleInfo;
    
    /**
     * Create a new database role
     * @param p_role_name - Role name
     * @param p_password - Optional password for role
     * @param p_status - Output status (SUCCESS/ERROR)
     * @param p_message - Output message
     */
    PROCEDURE sp_CreateRole(
        p_role_name IN VARCHAR2,
        p_password IN VARCHAR2 DEFAULT NULL,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    ) AS
        v_valid_name VARCHAR2(128);
    BEGIN
        -- Validate role name
        IF p_role_name IS NULL OR LENGTH(TRIM(p_role_name)) = 0 THEN
            p_status := 'ERROR';
            p_message := 'Role name cannot be empty';
            RETURN;
        END IF;
        
        v_valid_name := DBMS_ASSERT.SIMPLE_SQL_NAME(p_role_name);
        
        IF p_password IS NOT NULL AND LENGTH(TRIM(p_password)) > 0 THEN
            EXECUTE IMMEDIATE 'CREATE ROLE ' || v_valid_name || 
                            ' IDENTIFIED BY ' || DBMS_ASSERT.ENQUOTE_LITERAL(p_password);
        ELSE
            EXECUTE IMMEDIATE 'CREATE ROLE ' || v_valid_name;
        END IF;
        
        p_status := 'SUCCESS';
        p_message := 'Role ' || UPPER(p_role_name) || ' created successfully';
        
    EXCEPTION
        WHEN OTHERS THEN
            p_status := 'ERROR';
            p_message := 'Failed to create role: ' || SQLERRM;
    END sp_CreateRole;
    
    /**
     * Drop a database role
     * @param p_role_name - Role name to drop
     * @param p_status - Output status (SUCCESS/ERROR)
     * @param p_message - Output message
     */
    PROCEDURE sp_DropRole(
        p_role_name IN VARCHAR2,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    ) AS
        v_valid_name VARCHAR2(128);
    BEGIN
        -- Validate role name
        IF p_role_name IS NULL OR LENGTH(TRIM(p_role_name)) = 0 THEN
            p_status := 'ERROR';
            p_message := 'Role name cannot be empty';
            RETURN;
        END IF;
        
        -- Prevent dropping system roles
        IF UPPER(p_role_name) IN ('DBA', 'CONNECT', 'RESOURCE', 'SELECT_CATALOG_ROLE') THEN
            p_status := 'ERROR';
            p_message := 'Cannot drop system role';
            RETURN;
        END IF;
        
        v_valid_name := DBMS_ASSERT.SIMPLE_SQL_NAME(p_role_name);
        EXECUTE IMMEDIATE 'DROP ROLE ' || v_valid_name;
        
        p_status := 'SUCCESS';
        p_message := 'Role ' || UPPER(p_role_name) || ' dropped successfully';
        
    EXCEPTION
        WHEN OTHERS THEN
            p_status := 'ERROR';
            p_message := 'Failed to drop role: ' || SQLERRM;
    END sp_DropRole;

    /**
     * Update role password - Set password if provided, remove if NULL
     * @param p_role_name - Role name
     * @param p_password - Password (NULL to remove password requirement)
     * @param p_status - Output status (SUCCESS/ERROR)
     * @param p_message - Output message
     */
    PROCEDURE sp_UpdateRolePassword(
        p_role_name IN VARCHAR2,
        p_password IN VARCHAR2 DEFAULT NULL,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    ) AS
        v_sql VARCHAR2(500);
        v_valid_name VARCHAR2(128);
        v_role_exists NUMBER;
    BEGIN
        -- Validate role name
        IF p_role_name IS NULL OR LENGTH(TRIM(p_role_name)) = 0 THEN
            p_status := 'ERROR';
            p_message := 'Role name cannot be empty';
            RETURN;
        END IF;
        
        v_valid_name := DBMS_ASSERT.SIMPLE_SQL_NAME(p_role_name);
        
        -- If password is provided, set it; otherwise remove password requirement
        IF p_password IS NOT NULL AND LENGTH(TRIM(p_password)) > 0 THEN
            -- Set password
            v_sql := 'ALTER ROLE ' || v_valid_name || ' IDENTIFIED BY "' || p_password || '"';
            EXECUTE IMMEDIATE v_sql;
            p_status := 'SUCCESS';
            p_message := 'Password set for role ' || UPPER(p_role_name);
        ELSE
            -- Remove password
            v_sql := 'ALTER ROLE ' || v_valid_name || ' NOT IDENTIFIED';
            EXECUTE IMMEDIATE v_sql;
            p_status := 'SUCCESS';
            p_message := 'Password removed for role ' || UPPER(p_role_name);
        END IF;
        
    EXCEPTION
        WHEN OTHERS THEN
            p_status := 'ERROR';
            p_message := 'Failed to update role password: ' || SQLERRM;
    END sp_UpdateRolePassword;
    
    -- =============================================================================
    -- PRIVILEGE MANAGEMENT PROCEDURES
    -- =============================================================================
    
    /**
     * Grant object privilege on table/view
     * @param p_grantee - User or role to grant privilege to
     * @param p_objname - Object name (e.g., "HR.EMPLOYEES")
     * @param p_priv - Privilege name (SELECT, INSERT, UPDATE, DELETE, etc.)
     * @param p_with_grant - 1 = WITH GRANT OPTION, 0 = without
     * @param p_status - Output status (SUCCESS/ERROR)
     * @param p_message - Output message
     */
    PROCEDURE sp_GrantObjectPriv(
        p_grantee IN VARCHAR2,
        p_objname IN VARCHAR2,
        p_priv IN VARCHAR2,
        p_with_grant IN NUMBER,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    ) AS
        v_grant_option VARCHAR2(30) := '';
    BEGIN
        IF p_with_grant = 1 THEN
            v_grant_option := ' WITH GRANT OPTION';
        END IF;
        
        EXECUTE IMMEDIATE 'GRANT ' || p_priv || 
                          ' ON ' || DBMS_ASSERT.SQL_OBJECT_NAME(p_objname) || 
                          ' TO ' || DBMS_ASSERT.SIMPLE_SQL_NAME(p_grantee) || 
                          v_grant_option;
        
        p_status := 'SUCCESS';
        p_message := 'Granted ' || p_priv || ' on ' || p_objname || ' to ' || p_grantee;
        
    EXCEPTION
        WHEN OTHERS THEN
            p_status := 'ERROR';
            p_message := 'Failed to grant object privilege: ' || SQLERRM;
    END sp_GrantObjectPriv;
    
    /**
     * Grant column-level privilege
     * @param p_grantee - User or role to grant privilege to
     * @param p_table - Table name
     * @param p_column - A string of columns name
     * @param p_priv - Privilege (UPDATE, INSERT, REFERENCES)
     * @param p_status - Output status (SUCCESS/ERROR)
     * @param p_message - Output message
     */
    PROCEDURE sp_GrantColumnPriv(
        p_grantee IN VARCHAR2,
        p_table IN VARCHAR2,
        p_column IN VARCHAR2,
        p_priv IN VARCHAR2,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    ) AS
    BEGIN
        EXECUTE IMMEDIATE 'GRANT ' || p_priv ||
                          ' (' || p_column || ') ' ||
                          ' ON ' || DBMS_ASSERT.SQL_OBJECT_NAME(p_table) || 
                          ' TO ' || DBMS_ASSERT.SIMPLE_SQL_NAME(p_grantee);
        
        p_status := 'SUCCESS';
        p_message := 'Granted ' || p_priv || ' on column ' || p_column || ' of ' || p_table || ' to ' || p_grantee;
        
    EXCEPTION
        WHEN OTHERS THEN
            p_status := 'ERROR';
            p_message := 'Failed to grant column privilege: ' || SQLERRM;
    END sp_GrantColumnPriv;
    
    /**
     * Revoke object privilege
     * @param p_grantee - User or role to revoke privilege from
     * @param p_objname - Object name
     * @param p_priv - Privilege to revoke
     * @param p_status - Output status (SUCCESS/ERROR)
     * @param p_message - Output message
     */
    PROCEDURE sp_RevokeObjectPriv(
        p_grantee IN VARCHAR2,
        p_objname IN VARCHAR2,
        p_priv IN VARCHAR2,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    ) AS
        v_sql VARCHAR2(1000);
        v_valid_grantee VARCHAR2(128);
        v_valid_objname VARCHAR2(200);
        v_valid_priv VARCHAR2(128);
    BEGIN
        v_valid_grantee := DBMS_ASSERT.SIMPLE_SQL_NAME(p_grantee);
        v_valid_objname := DBMS_ASSERT.QUALIFIED_SQL_NAME(p_objname);
        v_valid_priv := DBMS_ASSERT.SIMPLE_SQL_NAME(p_priv);
        
        v_sql := 'REVOKE ' || v_valid_priv || ' ON ' || v_valid_objname || ' FROM ' || v_valid_grantee;
        EXECUTE IMMEDIATE v_sql;
        
        p_status := 'SUCCESS';
        p_message := 'Object privilege revoked successfully';
        
    EXCEPTION
        WHEN OTHERS THEN
            p_status := 'ERROR';
            p_message := 'Failed to revoke object privilege: ' || SQLERRM;
    END sp_RevokeObjectPriv;
    
    /**
     * Grant role to user
     * @param p_grantee - User or role to grant to
     * @param p_role_name - Role name to grant
     * @param p_with_admin - 1 = WITH ADMIN OPTION, 0 = without
     * @param p_status - Output status (SUCCESS/ERROR)
     * @param p_message - Output message
     */
    PROCEDURE sp_GrantRole(
        p_grantee IN VARCHAR2,
        p_role_name IN VARCHAR2,
        p_with_admin IN NUMBER,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    ) AS
        v_sql VARCHAR2(500);
        v_valid_grantee VARCHAR2(128);
        v_valid_role VARCHAR2(128);
    BEGIN
        v_valid_grantee := DBMS_ASSERT.SIMPLE_SQL_NAME(p_grantee);
        v_valid_role := DBMS_ASSERT.SIMPLE_SQL_NAME(p_role_name);
        
        v_sql := 'GRANT ' || v_valid_role || ' TO ' || v_valid_grantee;
        
        IF p_with_admin = 1 THEN
            v_sql := v_sql || ' WITH ADMIN OPTION';
        END IF;
        
        EXECUTE IMMEDIATE v_sql;
        
        p_status := 'SUCCESS';
        p_message := 'Role granted successfully';
        
    EXCEPTION
        WHEN OTHERS THEN
            p_status := 'ERROR';
            p_message := 'Failed to grant role: ' || SQLERRM;
    END sp_GrantRole;
    
    /**
     * Revoke role from user
     * @param p_grantee - User or role to revoke from
     * @param p_role_name - Role name to revoke
     * @param p_status - Output status (SUCCESS/ERROR)
     * @param p_message - Output message
     */
    PROCEDURE sp_RevokeRole(
        p_grantee IN VARCHAR2,
        p_role_name IN VARCHAR2,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    ) AS
        v_valid_grantee VARCHAR2(128);
        v_valid_role VARCHAR2(128);
    BEGIN
        v_valid_grantee := DBMS_ASSERT.SIMPLE_SQL_NAME(p_grantee);
        v_valid_role := DBMS_ASSERT.SIMPLE_SQL_NAME(p_role_name);
        
        EXECUTE IMMEDIATE 'REVOKE ' || v_valid_role || ' FROM ' || v_valid_grantee;
        
        p_status := 'SUCCESS';
        p_message := 'Role revoked successfully';
        
    EXCEPTION
        WHEN OTHERS THEN
            p_status := 'ERROR';
            p_message := 'Failed to revoke role: ' || SQLERRM;
    END sp_RevokeRole;
    
    /**
     * Grant system privilege to user
     * @param p_grantee - User or role to grant to
     * @param p_priv_name - System privilege name (e.g., CREATE SESSION, CREATE TABLE)
     * @param p_with_admin - 1 = WITH ADMIN OPTION, 0 = without
     * @param p_status - Output status (SUCCESS/ERROR)
     * @param p_message - Output message
     */
    PROCEDURE sp_GrantSystemPriv(
        p_grantee IN VARCHAR2,
        p_priv_name IN VARCHAR2,
        p_with_admin IN NUMBER,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    ) AS
        v_sql VARCHAR2(500);
        v_valid_grantee VARCHAR2(128);
        v_valid_priv VARCHAR2(128);
    BEGIN
        v_valid_grantee := DBMS_ASSERT.SIMPLE_SQL_NAME(p_grantee);
        --v_valid_priv := DBMS_ASSERT.SIMPLE_SQL_NAME(p_priv_name);
        
        v_sql := 'GRANT ' || p_priv_name || ' TO ' || v_valid_grantee;
        
        IF p_with_admin = 1 THEN
            v_sql := v_sql || ' WITH ADMIN OPTION';
        END IF;
        
        EXECUTE IMMEDIATE v_sql;
        
        p_status := 'SUCCESS';
        p_message := 'System privilege granted successfully';
        
    EXCEPTION
        WHEN OTHERS THEN
            p_status := 'ERROR';
            p_message := 'Failed to grant system privilege: ' || SQLERRM;
    END sp_GrantSystemPriv;
    
    /**
     * Revoke system privilege from user
     * @param p_grantee - User or role to revoke from
     * @param p_priv_name - System privilege name
     * @param p_status - Output status (SUCCESS/ERROR)
     * @param p_message - Output message
     */
    PROCEDURE sp_RevokeSystemPriv(
        p_grantee IN VARCHAR2,
        p_priv_name IN VARCHAR2,
        p_status OUT VARCHAR2,
        p_message OUT VARCHAR2
    ) AS
        v_valid_grantee VARCHAR2(128);
        v_valid_priv VARCHAR2(128);
    BEGIN
        v_valid_grantee := DBMS_ASSERT.SIMPLE_SQL_NAME(p_grantee);
        -- v_valid_priv := DBMS_ASSERT.SIMPLE_SQL_NAME(p_priv_name);
        
        EXECUTE IMMEDIATE 'REVOKE ' || p_priv_name || ' FROM ' || v_valid_grantee;
        
        p_status := 'SUCCESS';
        p_message := 'System privilege revoked successfully';
        
    EXCEPTION
        WHEN OTHERS THEN
            p_status := 'ERROR';
            p_message := 'Failed to revoke system privilege: ' || SQLERRM;
    END sp_RevokeSystemPriv;
    
    -- =============================================================================
    -- METADATA PROCEDURES
    -- =============================================================================
    
    /**
     * Get paginated and searchable list of database objects
     * @param p_cursor - Output cursor with object data
     * @param p_search - Optional search term (searches owner.object_name)
     * @param p_object_type - Optional object type filter (TABLE, VIEW, etc.)
     * @param p_scope - Scope filter: 'USER' = user objects only (oracle_maintained='N'), 'ALL' = include system
     * @param p_page - Page number (1-based, default 1)
     * @param p_size - Number of records per page (default 50)
     */
    PROCEDURE sp_GetAllObjects(
        p_cursor OUT SYS_REFCURSOR,
        p_search IN VARCHAR2 DEFAULT NULL,
        p_object_type IN VARCHAR2 DEFAULT NULL,
        p_scope IN VARCHAR2 DEFAULT 'USER',
        p_page IN NUMBER DEFAULT 1,
        p_size IN NUMBER DEFAULT 50
    ) AS
        v_offset NUMBER;
        v_search_pattern VARCHAR2(200);
        v_error_msg VARCHAR2(4000);
    BEGIN
        -- Calculate offset for pagination
        v_offset := (p_page - 1) * p_size;
        
        -- Prepare search pattern if provided
        IF p_search IS NOT NULL AND LENGTH(TRIM(p_search)) > 0 THEN
            v_search_pattern := '%' || UPPER(TRIM(p_search)) || '%';
        END IF;
        
        -- Open cursor with paginated and searchable results
        OPEN p_cursor FOR
            SELECT * FROM (
                SELECT 
                    owner,
                    object_name,
                    object_type,
                    ROW_NUMBER() OVER (ORDER BY owner, object_type, object_name) AS rn,
                    COUNT(*) OVER () AS total_count
                FROM dba_objects
                WHERE 
                    -- Object Type Filter - Include all grantable types
                    object_type IN (
                        'TABLE', 'VIEW', 'MATERIALIZED VIEW',
                        'SEQUENCE', 'PROCEDURE', 'FUNCTION', 'PACKAGE'
                    )
                    -- Apply specific type filter if provided
                    AND (p_object_type IS NULL OR object_type = UPPER(p_object_type))
                    
                    -- Scope Filter - Use oracle_maintained column
                    AND (
                        (p_scope = 'USER' AND oracle_maintained = 'N')  -- User-created objects only
                        OR (p_scope = 'ALL')                            -- All objects (user + system)
                    )
                    
                    -- Search Filter
                    AND (
                        v_search_pattern IS NULL 
                        OR UPPER(owner || '.' || object_name) LIKE v_search_pattern
                        OR UPPER(object_name) LIKE v_search_pattern
                        OR UPPER(owner) LIKE v_search_pattern
                    )
            )
            WHERE rn > v_offset AND rn <= (v_offset + p_size)
            ORDER BY owner, object_type, object_name;
            
    EXCEPTION
        WHEN OTHERS THEN
            -- Capture error message into variable
            v_error_msg := SQLERRM;
            OPEN p_cursor FOR
                SELECT 
                    'ERROR' AS status,
                    v_error_msg AS error_message
                FROM DUAL;
    END sp_GetAllObjects;
    
    /**
     * Get columns of a specific table
     * @param p_table_name - Table name
     * @param p_cursor - Output cursor with column data
     */
    PROCEDURE sp_GetColumns(
        p_table_name IN VARCHAR2,
        p_cursor OUT SYS_REFCURSOR
    ) AS
        v_valid_table VARCHAR2(128);
        v_error_msg VARCHAR2(4000);
    BEGIN
        v_valid_table := DBMS_ASSERT.SIMPLE_SQL_NAME(p_table_name);
        
        OPEN p_cursor FOR
            SELECT column_name, data_type, nullable
            FROM dba_tab_columns
            WHERE table_name = UPPER(v_valid_table)
            ORDER BY column_id;
            
    EXCEPTION
        WHEN OTHERS THEN
            -- Capture error message into variable
            v_error_msg := SQLERRM;
            OPEN p_cursor FOR
                SELECT 
                    'ERROR' AS status,
                    v_error_msg AS error_message
                FROM DUAL;
    END sp_GetColumns;
    
    /**
     * Get existing privileges for a user or role
     * @param p_grantee - User or role name
     * @param p_cursor - Output cursor with privilege data
     */
    PROCEDURE sp_GetExistingPrivs(
        p_grantee IN VARCHAR2,
        p_cursor OUT SYS_REFCURSOR
    ) AS
        v_valid_grantee VARCHAR2(128);
        v_error_msg VARCHAR2(4000);
    BEGIN
        v_valid_grantee := DBMS_ASSERT.SIMPLE_SQL_NAME(p_grantee);

        OPEN p_cursor FOR
            SELECT privilege, owner, table_name, grantable
            FROM dba_tab_privs
            WHERE grantee = UPPER(v_valid_grantee)
            ORDER BY owner, table_name, privilege;

    EXCEPTION
        WHEN OTHERS THEN
            -- Capture error message into variable
            v_error_msg := SQLERRM;
            OPEN p_cursor FOR
                SELECT 
                    'ERROR' AS status,
                    v_error_msg AS error_message
                FROM DUAL;
    END sp_GetExistingPrivs;

    /**
     * Get system privileges for a user
     * @param p_grantee - Username
     * @param p_cursor - Output cursor with privilege + admin_option
     */
    PROCEDURE sp_GetUserSysPrivs(
        p_grantee IN VARCHAR2,
        p_cursor OUT SYS_REFCURSOR
    ) AS
    BEGIN
        OPEN p_cursor FOR
            SELECT privilege, admin_option
            FROM dba_sys_privs
            WHERE grantee = UPPER(p_grantee);
    END sp_GetUserSysPrivs;

    /**
     * Get all system privileges supported by Oracle
     * @param p_cursor - Output cursor with privilege names
     */
    PROCEDURE sp_GetAllSysPrivs(
        p_cursor OUT SYS_REFCURSOR
    ) AS
    BEGIN
        OPEN p_cursor FOR
            SELECT name
            FROM system_privilege_map
            ORDER BY name;
    END sp_GetAllSysPrivs;

    PROCEDURE sp_GetTablespaces(
        p_cursor OUT SYS_REFCURSOR
    ) AS
    BEGIN
        OPEN p_cursor FOR
            SELECT tablespace_name
            FROM dba_tablespaces
            WHERE contents = 'PERMANENT'
              AND status = 'ONLINE';
    END;

    PROCEDURE sp_GetTemporaryTablespaces(
        p_cursor OUT SYS_REFCURSOR
    ) AS
    BEGIN
        OPEN p_cursor FOR
            SELECT tablespace_name
            FROM dba_tablespaces
            WHERE contents = 'TEMPORARY'
              AND status = 'ONLINE';
    END;

END PKG_USER_ROLE_MGMT;
/

-- =============================================================================
-- STANDALONE PROCEDURES FOR LOGIN PHASE (AUTHID DEFINER for privileges)
-- =============================================================================

/**
 * Get roles granted to a specific user (with pagination)
 * STANDALONE PROCEDURE - Uses definer's rights to query dba_role_privs
 * @param p_username - Username to fetch roles for
 * @param p_search - Optional search filter
 * @param p_page - Page number (1-based)
 * @param p_size - Records per page
 * @param p_cursor - Output cursor with role data
 */
CREATE OR REPLACE PROCEDURE sp_GetUserRoles(
    p_username IN VARCHAR2,
    p_search IN VARCHAR2 DEFAULT NULL,
    p_page IN NUMBER DEFAULT 1,
    p_size IN NUMBER DEFAULT 20,
    p_cursor OUT SYS_REFCURSOR
)
AUTHID DEFINER
AS
    v_offset NUMBER;
BEGIN
    v_offset := (p_page - 1) * p_size;
    
    OPEN p_cursor FOR
        WITH user_roles AS (
            SELECT 
                granted_role,
                ROW_NUMBER() OVER (ORDER BY granted_role) AS rn
            FROM dba_role_privs
            WHERE grantee = UPPER(p_username)
              AND (p_search IS NULL OR UPPER(granted_role) LIKE '%' || UPPER(p_search) || '%')
        ),
        total AS (
            SELECT COUNT(*) AS total_count
            FROM user_roles
        )
        SELECT 
            ur.granted_role,
            t.total_count
        FROM user_roles ur
        CROSS JOIN total t
        WHERE ur.rn > v_offset
          AND ur.rn <= v_offset + p_size
        ORDER BY ur.granted_role;
        
EXCEPTION
    WHEN OTHERS THEN
        RAISE_APPLICATION_ERROR(-20001, 'Error fetching user roles: ' || SQLERRM);
END sp_GetUserRoles;
/

/**
 * Set active role for current session
 * STANDALONE PROCEDURE - Executes with caller's privileges for SET ROLE
 * @param p_role_name - Role to activate
 * @param p_password - Optional password (for password-protected roles)
 * @param p_result - Output: 1=success, 0=failure
 * @param p_message - Output: Success/error message
 */
CREATE OR REPLACE PROCEDURE sp_SetRole(
    p_role_name IN VARCHAR2,
    p_password IN VARCHAR2 DEFAULT NULL,
    p_result OUT NUMBER,
    p_message OUT VARCHAR2
)
AUTHID CURRENT_USER
AS
    v_sql VARCHAR2(1000);
    v_count NUMBER;
BEGIN
    -- Validate role exists and is granted to current user
    -- This queries session_roles which doesn't require DBA privileges
    SELECT COUNT(*)
    INTO v_count
    FROM user_role_privs
    WHERE granted_role = UPPER(p_role_name);
      
    IF v_count = 0 THEN
        p_result := 0;
        p_message := 'Role ' || p_role_name || ' is not granted to current user';
        RETURN;
    END IF;
    
    -- Execute SET ROLE command (runs as current user)
    -- Include password if provided
    IF p_password IS NOT NULL AND LENGTH(TRIM(p_password)) > 0 THEN
        v_sql := 'SET ROLE ' || DBMS_ASSERT.ENQUOTE_NAME(UPPER(p_role_name)) || 
                 ' IDENTIFIED BY "' || p_password || '"';
    ELSE
        v_sql := 'SET ROLE ' || DBMS_ASSERT.ENQUOTE_NAME(UPPER(p_role_name));
    END IF;
    
    EXECUTE IMMEDIATE v_sql;
    
    p_result := 1;
    p_message := 'Role ' || p_role_name || ' activated successfully';
    
EXCEPTION
    WHEN OTHERS THEN
        p_result := 0;
        p_message := 'Error setting role: ' || SQLERRM;
        ROLLBACK;
END sp_SetRole;
/

-- =============================================================================
-- GRANT PERMISSIONS & CREATE PUBLIC SYNONYMS
-- =============================================================================

-- Grant execute on standalone procedures to all users
GRANT EXECUTE ON sp_GetUserRoles TO PUBLIC;
GRANT EXECUTE ON sp_SetRole TO PUBLIC;

-- Create public synonyms so users don't need schema qualification
CREATE OR REPLACE PUBLIC SYNONYM sp_GetUserRoles FOR sp_GetUserRoles;
CREATE OR REPLACE PUBLIC SYNONYM sp_SetRole FOR sp_SetRole;

-- Verify procedures
SELECT 'Standalone procedures created successfully' AS status FROM DUAL;
