# Reusable Components Guide

This document provides a comprehensive guide to all reusable components extracted from the layout specification.

##  Component List

### 1. **PageHeaderView**
**Location:** `Views/Components/PageHeaderView.xaml`  
**Purpose:** Header for management list pages (Screen 1 & 3)

**Properties:**
- `Title` (string): Page title (e.g., "User Management")
- `SearchPlaceholder` (string): Search box placeholder text
- `SearchText` (string, TwoWay): Search input text
- `CreateButtonText` (string): Create button text
- `CreateCommand` (ICommand): Command for create button
- `SearchCommand` (ICommand): Command triggered on search

**Usage:**
```xml
<components:PageHeaderView 
    Title="User Management"
    SearchPlaceholder="Search users..."
    SearchText="{Binding SearchText}"
    CreateButtonText="Create New User"
    CreateCommand="{Binding CreateCommand}"
    SearchCommand="{Binding SearchCommand}"/>
```

---

### 2. **DetailPageHeaderView**
**Location:** `Views/Components/DetailPageHeaderView.xaml`  
**Purpose:** Header for detail pages (Screen 2 & 4)

**Properties:**
- `EntityType` (string): Type of entity ("User" or "Role")
- `EntityName` (string): Name of the entity
- `SaveCommand` (ICommand): Command for Save button
- `DeleteCommand` (ICommand): Command for Delete button
- `DeleteButtonText` (string): Delete button text (default: "Drop")

**Usage:**
```xml
<components:DetailPageHeaderView 
    EntityType="User"
    EntityName="{Binding UserName}"
    SaveCommand="{Binding SaveCommand}"
    DeleteCommand="{Binding DeleteCommand}"
    DeleteButtonText="Drop User"/>
```

---

### 3. **EmptyDataView**
**Location:** `Views/Components/EmptyDataView.xaml`  
**Purpose:** Display empty state placeholder

**Properties:**
- `Icon` (string): Emoji or icon (default: "")
- `Message` (string): Main message (default: "Empty Data")
- `SubMessage` (string): Secondary message (optional)

**Usage:**
```xml
<components:EmptyDataView 
    Icon=""
    Message="No Users Found"
    SubMessage="Create your first user to get started"/>
```

---

### 4. **StatusBadge**
**Location:** `Views/Components/StatusBadge.xaml`  
**Purpose:** Show status indicator (Active/Locked) in list items

**Properties:**
- `IsActive` (bool): True for active, false for inactive
- `ActiveText` (string): Text shown when active (default: "Active")
- `InactiveText` (string): Text shown when inactive (default: "Locked")

**Colors:**
- Active: Green (#28a745)
- Inactive: Red (#dc3545)

**Usage:**
```xml
<components:StatusBadge 
    IsActive="{Binding IsActive}"
    ActiveText="Active"
    InactiveText="Locked"/>
```

---

### 5. **StatusBarView**
**Location:** `Views/Components/StatusBarView.xaml`  
**Purpose:** Bottom bar showing total count and pagination

**Properties:**
- `TotalCount` (int): Total number of items
- `EntityName` (string): Name of entities (e.g., "Users", "Roles")
- `CurrentPage` (int): Current page number
- `TotalPages` (int): Total number of pages

**Usage:**
```xml
<components:StatusBarView 
    TotalCount="{Binding TotalUsers}"
    EntityName="Users"
    CurrentPage="{Binding CurrentPage}"
    TotalPages="{Binding TotalPages}"/>
```

---

### 6. **DualListBox**
**Location:** `Views/Components/DualListBox.xaml`  
**Purpose:** Available vs. Assigned list picker (Tab 2 - Roles)

**Properties:**
- `AvailableItems` (ObservableCollection<string>): List of available items
- `AssignedItems` (ObservableCollection<string>): List of assigned items
- `AvailableTitle` (string): Title for available list (default: "Available")
- `AssignedTitle` (string): Title for assigned list (default: "Assigned")
- `MoveRightCommand` (ICommand): Command to move items right
- `MoveLeftCommand` (ICommand): Command to move items left

**Usage:**
```xml
<components:DualListBox 
    AvailableItems="{Binding AvailableRoles}"
    AssignedItems="{Binding AssignedRoles}"
    AvailableTitle="Available Roles"
    AssignedTitle="Assigned Roles"
    MoveRightCommand="{Binding AssignRoleCommand}"
    MoveLeftCommand="{Binding UnassignRoleCommand}"/>
```

---

### 7. **PrivilegeCheckboxGroup**
**Location:** `Views/Components/PrivilegeCheckboxGroup.xaml`  
**Purpose:** Display privilege checkboxes (SELECT, UPDATE, etc.)

**Properties:**
- `Privileges` (ObservableCollection<PrivilegeItem>): List of privileges
- `Title` (string): Group title (default: "Object-Level Privileges")
- `PrivilegeChangedCommand` (ICommand): Command when privilege changes

**PrivilegeItem Model:**
```csharp
public class PrivilegeItem
{
    public string Name { get; set; }
    public bool IsChecked { get; set; }
}
```

**Usage:**
```xml
<components:PrivilegeCheckboxGroup 
    Title="Object-Level Privileges"
    Privileges="{Binding ObjectPrivileges}"
    PrivilegeChangedCommand="{Binding PrivilegeChangedCommand}"/>
```

**Setup in ViewModel:**
```csharp
public ObservableCollection<PrivilegeItem> ObjectPrivileges { get; set; } = new()
{
    new PrivilegeItem { Name = "SELECT", IsChecked = false },
    new PrivilegeItem { Name = "INSERT", IsChecked = false },
    new PrivilegeItem { Name = "UPDATE", IsChecked = false },
    new PrivilegeItem { Name = "DELETE", IsChecked = false }
};
```

---

### 8. **ColumnLevelPermissions**
**Location:** `Views/Components/ColumnLevelPermissions.xaml`  
**Purpose:** Column-level permission picker (appears when table selected)

**Properties:**
- `Columns` (ObservableCollection<ColumnItem>): List of columns
- `IsEnabled` (bool): Enable/disable the entire component

**ColumnItem Model:**
```csharp
public class ColumnItem
{
    public string Name { get; set; }
    public bool IsChecked { get; set; }
}
```

**Usage:**
```xml
<components:ColumnLevelPermissions 
    Columns="{Binding TableColumns}"
    IsEnabled="{Binding CanSelectColumns}"/>
```

**Logic:** Disable this component when SELECT or UPDATE privileges are not checked.

---

##  Visual Style Reference

### Color Palette
```xml
<!-- Primary Colors -->
<Color x:Key="OracleBlue">#0066cc</Color>
<Color x:Key="DarkBackground">#1a1a1a</Color>
<Color x:Key="CardBackground">#2d2d2d</Color>
<Color x:Key="BorderColor">#404040</Color>

<!-- Status Colors -->
<Color x:Key="SuccessGreen">#28a745</Color>
<Color x:Key="DangerRed">#dc3545</Color>

<!-- Text Colors -->
<Color x:Key="TextWhite">White</Color>
<Color x:Key="TextGray">#999</Color>
<Color x:Key="TextLightGray">#ccc</Color>
```

---

##  Converters Provided

### 1. **MenuBackgroundConverter**
Converts selected menu item to background color.

### 2. **IsStringNotEmptyConverter**
Converts string to boolean (for visibility).

### 3. **BoolToOpacityConverter**
Converts boolean to opacity (1.0 for true, 0.5 for false).

---

##  Example: Complete Page with Components

### Users List Page (Screen 1)
```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentView xmlns:components="clr-namespace:oracle_access_control.Views.Components">
    
    <Grid Padding="30">
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="*"/>
            <RowDefinition Height="Auto"/>
        </Grid.RowDefinitions>

        <!-- Header -->
        <components:PageHeaderView Grid.Row="0"
                                  Title="User Management"
                                  SearchText="{Binding SearchText}"
                                  CreateCommand="{Binding CreateUserCommand}"/>

        <!-- Data Grid or Empty State -->
        <Frame Grid.Row="1">
            <!-- Your CollectionView/DataGrid here -->
            <!-- OR -->
            <components:EmptyDataView Icon="" Message="No Users"/>
        </Frame>

        <!-- Status Bar -->
        <components:StatusBarView Grid.Row="2"
                                 TotalCount="{Binding TotalUsers}"
                                 EntityName="Users"/>
    </Grid>

</ContentView>
```

### User Detail Page (Screen 2) - Tab 3 (Privileges)
```xml
<Grid ColumnDefinitions="*, 2*" ColumnSpacing="20">
    
    <!-- Left: Object Explorer (30%) -->
    <Frame Grid.Column="0">
        <!-- TreeView for Tables/Views -->
    </Frame>

    <!-- Right: Privileges (70%) -->
    <VerticalStackLayout Grid.Column="1" Spacing="15">
        
        <!-- Object-Level Privileges -->
        <components:PrivilegeCheckboxGroup 
            Privileges="{Binding ObjectPrivileges}"/>

        <!-- Column-Level Permissions -->
        <components:ColumnLevelPermissions 
            Columns="{Binding SelectedTableColumns}"
            IsEnabled="{Binding CanSelectColumns}"/>

        <!-- Grant Button & Current Privileges Grid -->
        <Button Text="Grant" Command="{Binding GrantCommand}"/>
        
        <!-- Current privileges grid here -->
    </VerticalStackLayout>

</Grid>
```

---

##  Quick Start for Your Teammates

### To Use a Component:

1. **Add namespace** to your XAML:
```xml
xmlns:components="clr-namespace:oracle_access_control.Views.Components"
```

2. **Use the component**:
```xml
<components:PageHeaderView 
    Title="My Page"
    CreateCommand="{Binding CreateCommand}"/>
```

3. **Bind to ViewModel properties**:
```csharp
public ICommand CreateCommand { get; }
public string SearchText { get; set; }
```

### Component Registration
All components are already registered! No need to add to `MauiProgram.cs` - they're ContentViews that can be used directly.

---

## ? Benefits of These Components

1. **Consistency**: Same look & feel across all pages
2. **Maintainability**: Update once, changes everywhere
3. **Productivity**: Less code to write
4. **Testability**: Test components independently
5. **Reusability**: Use in multiple screens

---

##  File Structure

```
Views/
? Components/
    ? PageHeaderView.xaml & .cs
    ? DetailPageHeaderView.xaml & .cs
    ? EmptyDataView.xaml & .cs
    ? StatusBadge.xaml & .cs
    ? StatusBarView.xaml & .cs
    ? DualListBox.xaml & .cs
    ? PrivilegeCheckboxGroup.xaml & .cs
    ? ColumnLevelPermissions.xaml & .cs

Converters/
? MenuBackgroundConverter.cs
? IsStringNotEmptyConverter.cs
? BoolToOpacityConverter.cs
```

---

##  Next Steps

Your teammates can now:
1. Implement data grids in UsersPage and RolesPage
2. Create tabbed interfaces in detail pages
3. Add TreeView for object explorer
4. Connect to real Oracle data
5. Implement CRUD operations

All UI structure is ready - just plug in the business logic! 
