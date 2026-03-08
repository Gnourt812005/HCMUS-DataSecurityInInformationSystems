CREATE OR REPLACE PROCEDURE sp_GetTemporaryTablespaces (temp_cursor OUT SYS_REFCURSOR)
AS
BEGIN
    OPEN temp_cursor FOR
        SELECT tablespace_name
        FROM dba_tablespaces
        WHERE CONTENTS = 'TEMPORARY'
        AND STATUS = 'ONLINE';
END;

CREATE OR REPLACE PROCEDURE sp_GetTablespaces (p_cursor OUT SYS_REFCURSOR)
AS
BEGIN
    OPEN P_CURSOR FOR
        SELECT TABLESPACE_NAME
        FROM DBA_TABLESPACES
        WHERE CONTENTS = 'PERMANENT'
        AND STATUS = 'ONLINE';
END;