# General Layout Architecture
- Sidebar (Left, ~200px): Permanent navigation links with icons (Login, Users, Roles).
- Top Bar (Header): Displays "Current User: SYSTEM", "Service: FREEPDB1", and a "Logout" button.
- Main Workspace (Center/Right): A dynamic container where your screens switch.

# Screen 0: Login (The Modal Style)

- Layout: Centered card (approx 400px width) on a dark background.
- Arrangement:
	- Top: Logo or "Oracle Security Manager" title.
	- Middle: Vertical stack of Label + Input (Host, Port, User, Pass).
	- Bottom: Role selection (Radio Buttons: Normal / SYSDBA) and a wide "Connect" button.

# Screen 1 & 3: Management Lists (Grid Layout)
- Layout: Vertical stack.
- Top Row: Title (e.g., "User Management") on the left; Search Bar + "Create New" button on the right.
- Center: A DataGridView filling 80% of the screen.
- Bottom: Pagination controls or a status bar showing "Total Users: 45".

# Screen 2 & 4: Detail Pages (Tabbed Workspace)
This is the heart of your project. Use a TabControl to keep it from getting cluttered.
- Header Area:
	- Large title: "User: AN_DEV" or "Role: R_STUDENT".
	- "Save Changes" and "Drop User" buttons in the top right corner.
- Main Content (Tabs):
	- Tab 1 (General): Input fields for passwords and status.
	- Tab 2 (Roles): A Dual-List Box (Available vs. Assigned) filling the whole tab.
	- Tab 3 (Privileges): This requires a "Split" layout:
		- Left Column (30%): The Object Picker (A TreeView showing Tables, Views, etc.).
		- Right Column (70%):
			- Top Section: Privilege Checkboxes (Select, Update, etc.) arranged in a horizontal row.
			- Middle Section: The Field Picker. A ListBox with Checkboxes that appears/enables only when the user selects a table on the left.
			- Bottom Section: A "Grant" button and a "Current Privileges" grid to see what they already have.

# Common Components Detail Design
1. The Field Picker (The Pop-in Logic)
- Arrangement: Place this inside a GroupBox titled "Column-Level Permissions".
- Layout: A FlowLayoutPanel containing CheckBoxes for each column name.
- Visual Logic: If "SELECT" or "UPDATE" is not checked in the horizontal row above, grey out (Disable) this entire GroupBox.

2. The Object Explorer (The Navigator)
- Arrangement: Use a TreeView.
- Hierarchy:
```
        📂 Tables
            📄 USERS
            📄 PAYMENTS
        📂 Views
            📄 V_SUMMARY
```
- UX: When a node is clicked, it immediately refreshes the Field Picker to show columns for that specific object.

# Visual Style Suggestions
- Color Palette: Use "Oracle Blue" (#0066cc) for headers, white backgrounds for work areas, and a light grey (#f4f4f4) for sidebars.
- Status Indicators: Use a small Green circle icon for "Active" users and Red for "Locked" users in your list grids.