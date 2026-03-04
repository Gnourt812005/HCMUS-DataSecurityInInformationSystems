# Project Structure

## Overview
Oracle Access Control Manager - Windows Forms Application (.NET 10)

## Architecture
**MVVM Pattern** with Dependency Injection

---

## ?? Folder Organization

### **Models/** - Database Entities
Pure data models retrieved from Oracle database
- `User.cs` - User entity
- `Role.cs` - Role entity
- `RoleInfo.cs` - Role details with privileges
- `Privilege.cs` - Privilege DTO
- `TableColumn.cs` - Column metadata
- `DatabaseObject.cs` - Database object metadata

### **Models/Enums/** - Domain Enums
- `DatabaseObjectType.cs` - Object types (Table, View, etc.)

### **Types/** - Helper Types & UI Models
Configuration, pagination, and UI state models
- `PaginationInfo.cs` - Pagination helper
- `OracleConnectionConfig.cs` - Connection configuration
- `ColumnItem.cs` - UI column checkbox state
- `PrivilegeItem.cs` - UI privilege checkbox state
- `SystemPrivilegeItem.cs` - UI system privilege state
- `ColumnPrivilegeGroup.cs` - UI grouping helper

### **Services/** - Business Logic
Data access and business operations
- `IOracleService` / `OracleService` - Database connection management
- `IUserService` / `UserService` - User management
- `IRoleService` / `RoleService` - Role management
- `IPrivilegeService` / `PrivilegeService` - Privilege operations
- `IMetadataService` / `MetadataService` - Database metadata queries

### **ViewModels/** - Presentation Logic
MVVM ViewModels with CommunityToolkit.Mvvm
- `LoginViewModel` - Authentication
- `UsersViewModel` - User list management
- `RolesViewModel` - Role list management
- `RoleDetailViewModel` - Role details & privileges
- `UserDetailViewModel` - User details
- `CreateUserViewModel` - User creation

### **Forms/** - UI Views
Windows Forms views
- `LoginForm` - Authentication screen
- `HomeForm` - Dashboard with navigation
- `UsersForm` - User management UI
- `RolesForm` - Role management UI
- `RoleDetailForm` - Role details UI

### **Components/** - Reusable UI Controls
Custom user controls
- `DualListBox` - Dual-panel selection
- `SystemPrivilegePanel` - System privileges UI
- `PrivilegeManagementPanel` - Object privileges UI

---

## Technology Stack
- **.NET 10** - Target framework
- **Windows Forms** - UI framework
- **CommunityToolkit.Mvvm** - MVVM support
- **Microsoft.Extensions.DependencyInjection** - DI container
- **Oracle.ManagedDataAccess.Core** - Oracle database connectivity

---

## Design Principles
? **Separation of Concerns** - Models, Services, ViewModels, Views  
? **Dependency Injection** - Loosely coupled components  
? **MVVM Pattern** - Clean presentation layer  
? **Observable Models** - Reactive UI updates  
? **Async/Await** - Non-blocking database operations
