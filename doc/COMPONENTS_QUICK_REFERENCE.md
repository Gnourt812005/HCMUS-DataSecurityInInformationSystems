# Reusable Components - Quick Reference

##  8 Components Extracted from layout.md

| Component | Purpose | Key Features |
|-----------|---------|--------------|
| **PageHeaderView** | List page header | Title + Search + Create button |
| **DetailPageHeaderView** | Detail page header | Entity name + Save + Delete buttons |
| **EmptyDataView** | Empty state placeholder | Icon + Message + SubMessage |
| **StatusBadge** | Status indicator | Active () / Locked () |
| **StatusBarView** | Bottom pagination bar | Total count + Page navigation |
| **DualListBox** | Available  Assigned picker | Two lists with move buttons |
| **PrivilegeCheckboxGroup** | Privilege checkboxes | SELECT, INSERT, UPDATE, DELETE, etc. |
| **ColumnLevelPermissions** | Column picker | Checkbox list for columns (can be disabled) |

---

##  Where They're Used

### Screen 1 (Users List) & Screen 3 (Roles List)
-  `PageHeaderView` - Top header with search
-  `EmptyDataView` - Empty state placeholder  
-  `StatusBarView` - Bottom bar with count
-  `StatusBadge` - In data grid rows (teammate will implement)

### Screen 2 (User Details) & Screen 4 (Role Details)
-  `DetailPageHeaderView` - Top header with actions
-  `EmptyDataView` - Tab content placeholder
-  **Tab 1 (General)**: Custom forms (teammate will implement)
-  **Tab 2 (Roles)**: `DualListBox` (teammate will implement)
-  **Tab 3 (Privileges)**: `PrivilegeCheckboxGroup` + `ColumnLevelPermissions` (teammate will implement)

---

##  Usage Example

```xml
<!-- Add namespace -->
xmlns:components="clr-namespace:oracle_access_control.Views.Components"

<!-- Use component -->
<components:PageHeaderView 
    Title="User Management"
    SearchPlaceholder="Search users..."
    CreateButtonText="Create New User"
    CreateCommand="{Binding CreateCommand}"/>
```

---

##  All Files Created

```
Views/Components/
 PageHeaderView.xaml/.cs               
 DetailPageHeaderView.xaml/.cs         
 EmptyDataView.xaml/.cs                
 StatusBadge.xaml/.cs                  
 StatusBarView.xaml/.cs                
 DualListBox.xaml/.cs                  
 PrivilegeCheckboxGroup.xaml/.cs       
 ColumnLevelPermissions.xaml/.cs       

Converters/
 MenuBackgroundConverter.cs            
 IsStringNotEmptyConverter.cs          
 BoolToOpacityConverter.cs             

Documentation/
 COMPONENTS_GUIDE.md                    (Full documentation)
 COMPONENTS_QUICK_REFERENCE.md          (This file)
```

---

##  Already Applied

All existing pages have been updated to use these components:
-  `UsersPage.xaml` - Uses PageHeaderView, EmptyDataView, StatusBarView
-  `RolesPage.xaml` - Uses PageHeaderView, EmptyDataView, StatusBarView
-  `UserDetailPage.xaml` - Uses DetailPageHeaderView, EmptyDataView
-  `RoleDetailPage.xaml` - Uses DetailPageHeaderView, EmptyDataView

---

##  For Your Teammates

1. **See full examples**: Open `COMPONENTS_GUIDE.md`
2. **Copy existing usage**: Look at `UsersPage.xaml` or `RolesPage.xaml`
3. **Models provided**: `PrivilegeItem` and `ColumnItem` classes are ready to use
4. **All converters registered**: In `App.xaml` - ready to use

---

##  Color Palette (Oracle Theme)

| Color | Hex | Usage |
|-------|-----|-------|
| Oracle Blue | `#0066cc` | Primary buttons, links |
| Success Green | `#28a745` | Save button, Active status |
| Danger Red | `#dc3545` | Delete button, Locked status |
| Dark Background | `#1a1a1a` | Page background |
| Card Background | `#2d2d2d` | Cards, frames |
| Border Color | `#404040` | Borders |

---

##  Build Status:  SUCCESSFUL

Project compiles successfully with all components!
