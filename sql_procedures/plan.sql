---- Quản lý user trong Oracle Database
-- Lấy danh sách user (hỗ trợ phân trang)
PROCEDURE sp_GetUsers(
    p_cursor OUT SYS_REFCURSOR, 
    p_page IN NUMBER, 
    p_size IN NUMBER
);

-- Lấy chi tiết 1 user và các quyền hệ thống hiện tại
PROCEDURE sp_GetUserDetail(
    p_username IN VARCHAR2, 
    p_cursor OUT SYS_REFCURSOR
);

-- Tạo user mới
PROCEDURE sp_CreateUser(
    p_username IN VARCHAR2, 
    p_password IN VARCHAR2,
    p_status OUT VARCHAR2,
    p_message OUT VARCHAR2
);

-- Xóa user (bao gồm CASCADE để xóa các object liên quan)
PROCEDURE sp_DropUser(
    p_username IN VARCHAR2,
    p_status OUT VARCHAR2,
    p_message OUT VARCHAR2
);

-- Đổi mật khẩu cho user
PROCEDURE sp_UpdateUserPassword(
    p_username IN VARCHAR2, 
    p_newpassword IN VARCHAR2,
    p_status OUT VARCHAR2,
    p_message OUT VARCHAR2
);

-- Khóa hoặc mở khóa tài khoản user
PROCEDURE sp_UpdateUserStatus(
    p_username IN VARCHAR2, 
    p_lock_status IN VARCHAR2,
    p_status OUT VARCHAR2,
    p_message OUT VARCHAR2
);

---- Quản lý Role trong Oracle Database
-- Lấy danh sách tất cả các Role trong hệ thống (hỗ trợ phân trang)
PROCEDURE sp_GetRoles(
    p_cursor OUT SYS_REFCURSOR,
    p_page IN NUMBER, 
    p_size IN NUMBER
);

-- Lấy thông tin chi tiết của 1 Role
PROCEDURE sp_GetRoleDetail(
    p_rolename IN VARCHAR2, 
    p_cursor OUT SYS_REFCURSOR
);

-- Tạo Role mới
PROCEDURE sp_CreateRole(
    p_rolename IN VARCHAR2,
    p_status OUT VARCHAR2,
    p_message OUT VARCHAR2
);

-- Xóa Role
PROCEDURE sp_DropRole(
    p_rolename IN VARCHAR2,
    p_status OUT VARCHAR2,
    p_message OUT VARCHAR2
);

---- Quản lý quyền trên đối tượng trong Oracle Database
-- Cấp quyền trên toàn bộ bảng/view (SELECT, INSERT, UPDATE, DELETE)
PROCEDURE sp_GrantObjectPriv(
    p_grantee IN VARCHAR2, 
    p_objname IN VARCHAR2, 
    p_priv IN VARCHAR2, 
    p_with_grant IN NUMBER,  -- 1 = WITH GRANT OPTION, 0 = without
    p_status OUT VARCHAR2,
    p_message OUT VARCHAR2
);

-- Cấp quyền trên từng cột cụ thể (Chỉ hỗ trợ UPDATE và SELECT)
PROCEDURE sp_GrantColumnPriv(
    p_grantee IN VARCHAR2, 
    p_table IN VARCHAR2, 
    p_column IN VARCHAR2, 
    p_priv IN VARCHAR2,
    p_status OUT VARCHAR2,
    p_message OUT VARCHAR2
);

-- Thu hồi quyền trên đối tượng
PROCEDURE sp_RevokeObjectPriv(
    p_grantee IN VARCHAR2, 
    p_objname IN VARCHAR2, 
    p_priv IN VARCHAR2,
    p_status OUT VARCHAR2,
    p_message OUT VARCHAR2
);

-- Gán Role cho User (Hoặc gán Role vào Role)
PROCEDURE sp_GrantRole(
    p_grantee IN VARCHAR2, 
    p_role_name IN VARCHAR2, 
    p_with_admin IN NUMBER,  -- 1 = WITH ADMIN OPTION, 0 = without
    p_status OUT VARCHAR2,
    p_message OUT VARCHAR2
);

-- Thu hồi Role khỏi User
PROCEDURE sp_RevokeRole(
    p_grantee IN VARCHAR2, 
    p_role_name IN VARCHAR2,
    p_status OUT VARCHAR2,
    p_message OUT VARCHAR2
);

-- Cấp quyền hệ thống (CREATE SESSION, CREATE TABLE, v.v.)
sp_GrantSystemPriv(p_grantee, p_priv_name, p_with_admin): 

-- Thu hồi quyền hệ thống
sp_RevokeSystemPriv(p_grantee, p_priv_name):

---- Metadata và hỗ trợ
-- Lấy danh sách các bảng và view mà DBA có quyền quản lý
PROCEDURE sp_GetAllObjects(
    p_cursor OUT SYS_REFCURSOR
);

-- Lấy danh sách cột của một bảng cụ thể (Dùng cho Field Picker)
PROCEDURE sp_GetColumns(
    p_table_name IN VARCHAR2, 
    p_cursor OUT SYS_REFCURSOR
);

-- Liệt kê các quyền ĐANG CÓ của một User/Role trên các bảng
PROCEDURE sp_GetExistingPrivs(
    p_grantee IN VARCHAR2, 
    p_cursor OUT SYS_REFCURSOR
);