# Employee Management System

## Overview

The **Employee Management System** is a web application developed using **ASP.NET Core MVC, C#, ADO.NET, and SQL Server** to manage employee information and attendance records.

The application allows HR users to search, filter, add, edit, view, and delete employee details. It also provides attendance management functionality with form validation, conditional fields, and duplicate attendance prevention.

The project focuses on implementing real-world CRUD operations, database connectivity, input validation, and a user-friendly interface.

## Features

### 1. Employee Management

- **Search Employees:** Search for employees and retrieve their details.
- **Filter Employees:** Filter employee records based on available criteria.
- **Add Employee:** Add new employee details with server-side form validation using `ModelState`.
- **Edit Employee:** Update individual employee records with existing details automatically pre-filled in the form.
- **Delete Employee:** Delete individual employees based on checkbox selection.
- **Select All:** Select or deselect all employee records at once.
- **Bulk Delete:** Delete multiple selected employee records in a single operation.
- **View Employee Details:** Double-click an individual employee record to view its complete details.
- **Cascading Dropdowns:** Implemented dependent dropdowns where selecting a department (such as HR) dynamically loads only the qualifications associated with that department.

### 2. Attendance Management

- **Add Attendance:** Record employee attendance details.
- **Form Validation:** Implemented server-side validation using `ModelState` to ensure valid attendance entries.
- **Duplicate Attendance Prevention:** Check whether attendance already exists before allowing a new attendance record.
- **Edit Attendance:** Update existing attendance records.
- **Delete Attendance:** Delete individual attendance records using checkbox selection.
- **Select All:** Select or deselect all attendance records.
- **Bulk Delete:** Delete multiple selected attendance records.
- **Conditional Form Fields:**
  - When the attendance status is **Absent**, the Leave Type field is enabled.
  - When the attendance status is **Present**, the Hours field is enabled.
  - Fields are enabled or disabled dynamically based on the selected attendance status.

### 3. User Interface

- Designed a clean and user-friendly interface using HTML, CSS, and Bootstrap.
- Implemented interactive forms and dropdowns.
- Integrated toast notifications to provide feedback after user operations.
- Added appropriate frontend interactions and validation feedback.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Backend programming |
| ASP.NET Core MVC | Web application framework |
| ADO.NET | Database connectivity and data operations |
| SQL Server | Relational database |
| HTML | Page structure |
| CSS | Styling |
| Bootstrap | Responsive UI design |
| JavaScript | Dynamic frontend interactions |

## Technical Implementation

### MVC Architecture

Followed the Model-View-Controller architecture to separate application responsibilities:

- **Model:** Represents employee and attendance data.
- **View:** Handles the user interface and forms.
- **Controller:** Processes requests, handles application logic, performs validation, and communicates with the database.

### Database Operations with ADO.NET

- Used ADO.NET to establish database connectivity and execute SQL queries.
- Implemented parameterized SQL queries to prevent SQL injection attacks.
- Added null checks to handle missing or null database values safely.
- Implemented database operations for employee and attendance management.

### Validation and Data Integrity

- Used `ModelState.IsValid` for server-side form validation.
- Prevented duplicate attendance entries through database checks.
- Implemented conditional form fields based on attendance status.
- Used cascading dropdowns to display relevant qualifications based on the selected department.

## Getting Started

### Prerequisites

- Visual Studio
- .NET SDK compatible with the project
- SQL Server
- SQL Server Management Studio (SSMS)

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/amith-shaji/Employee-Management-App.git
   ```

2. Open the solution in Visual Studio.

3. Configure the SQL Server connection string in the application configuration.

4. Ensure the required database and tables are available in SQL Server.

5. Build the solution and restore the required dependencies.

6. Run the application.

## Learning Outcomes

Through this project, I gained practical experience in:

- Developing web applications using ASP.NET Core MVC.
- Implementing CRUD operations using ADO.NET.
- Writing parameterized SQL queries to prevent SQL injection.
- Performing server-side validation using ModelState.
- Implementing search and filtering functionality.
- Working with checkbox-based bulk selection and deletion.
- Implementing cascading dropdowns.
- Handling dynamic form fields using JavaScript.
- Preventing duplicate attendance records.
- Integrating frontend and backend functionality.
- Designing responsive and user-friendly web interfaces.

---

**Project:** Employee Management System  
**Framework:** ASP.NET Core MVC  
**Database:** SQL Server  
**Data Access:** ADO.NET
