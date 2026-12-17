# Employee Management System (EMS) - Backend

A backend for managing company employees, built with C#, ADO.NET, and SQL Server as a practice project for 3-tier design. The REST API layer (ASP.NET Core) is the next step.

> **Status:** In progress. The data access and business layers are written. The API, authentication, and authorization are planned. See the [Roadmap](#roadmap).

---

## Features

- **Employees:** add, update, and view employees (name, phone, email, address, department, salary, gender, date of birth, start date)
- **Soft delete:** employees are never removed. They are deactivated with a required reason and an automatic date
- **Departments:** add, rename, view, and delete (deletion is blocked while the department still has employees)
- **User accounts:** accounts linked to employees, with roles (Admin, HR, Viewer), login verification, role changes, enable/disable, and password change that requires the current password
- **Safety rules:** the last active Admin cannot be demoted or disabled, and no account can be created for a deactivated employee

## Business Rules

| Area | Rules |
|---|---|
| **Employee** | First and last name required (max 50). Valid, unique email (max 100). Phone with 7 to 15 digits. Address required (max 200). Salary above 0. Age 18 or older. Department must exist |
| **Deactivation** | A reason is required (max 200). A deactivated employee cannot be edited |
| **Department** | Name required (max 50) and unique. Cannot be deleted while it has employees |
| **User** | Username 3 to 50 characters (letters, digits, `.`, `_`, `-`) and unique. Password 8 to 100 characters. Role must be Admin, HR, or Viewer. One account per active employee |
| **Login** | A wrong username, a wrong password, and a deactivated employee all return the same message, so usernames cannot be discovered |

## Tech Stack

| Area | Technology |
|---|---|
| Language | C# / .NET |
| Data access | ADO.NET (`Microsoft.Data.SqlClient`) |
| Database | SQL Server |
| API (planned) | ASP.NET Core Web API, Swagger (OpenAPI) |
| Authentication (planned) | JWT Bearer, role-based authorization |
Using SOLID Principles .
## Architecture

The solution follows a **3-tier architecture**:

```
API (planned)  ->  Business Layer  ->  Data Access Layer
```

| Project | Responsibility |
|---|---|
| **EMS_DataAccess** | SQL queries and database access with ADO.NET. Returns raw results and lets `SqlException` bubble up |
| **EMS_Business Layer** | Validation, business rules, and mapping database errors to clear messages |
| **ConsoleApp1** | Temporary console project used to test the layers |
| **EMS.API** (planned) | Controllers, DTOs, Swagger, JWT, and role-based authorization |

Dependencies point one way only: the API knows the business layer, and the business layer knows the data access layer. The data access layer knows nothing about the layers above it.

### Design notes

- Every query uses **parameters**, never string concatenation, to prevent SQL injection.
- Database constraint errors (duplicate email `2627`/`2601`, foreign key `547`) are caught in the business layer and turned into readable messages.
- Static business methods return their error message through an `out` parameter, so concurrent requests cannot overwrite each other's messages.
- Authorization (who may do what) is planned for the API layer. The business layer only applies rules that must hold for every caller.

## Database

Three tables in the `EMS` database.

### Departments

| Column | Type | Notes |
|---|---|---|
| DepartmentId | INT | PK, Identity |
| DepartmentName | NVARCHAR(50) | Required, unique |

### Employees

| Column | Type | Notes |
|---|---|---|
| EmployeeId | INT | PK, Identity |
| FirstName | NVARCHAR(50) | Required |
| LastName | NVARCHAR(50) | Required |
| Phone | NVARCHAR(20) | Required |
| Email | NVARCHAR(100) | Required, unique |
| Address | NVARCHAR(200) | Required |
| Salary | DECIMAL(10,2) | Required, greater than 0 |
| Gender | TINYINT | Required (1 = male, 2 = female) |
| DateOfBirth | DATE | Required |
| StartDate | DATE | Required |
| IsActive | BIT | Default 1 |
| DeactivationReason | NVARCHAR(200) | Null until the employee is deactivated |
| DeactivationDate | DATETIME2(0) | Set automatically on deactivation |
| UpdatedAt | DATETIME2(0) | Set automatically on update |
| DepartmentId | INT | FK to Departments |

### Users

| Column | Type | Notes |
|---|---|---|
| UserId | INT | PK, Identity |
| Username | NVARCHAR(50) | Required, unique |
| Password | NVARCHAR(255) | Plain text for now (hashing is planned) |
| Role | NVARCHAR(50) | Admin, HR, or Viewer |
| IsActive | BIT | Default 1 |
| CreatedAt | DATETIME2(0) | Default current UTC time |
| EmployeeId | INT | FK to Employees, unique |

### Relationships

- One Department has many Employees
- One User belongs to one Employee (one-to-one)

> **Security note:** passwords are stored as plain text because this is a learning project. Hashing (BCrypt) is on the roadmap, and all password comparison is isolated in one method so the change stays small.

## Functional Requirements

| ID | Requirement |
|---|---|
| FR-1 | Add a new employee with validation (valid unique email, existing department, positive salary, valid dates) |
| FR-2 | Update employee information |
| FR-3 | Deactivate an employee (soft delete) with a reason and date |
| FR-4 | Store users and control login permissions by role |

## Getting Started

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download)
- SQL Server (Express or Developer edition)
- SQL Server Management Studio (optional)

### Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/<ahmedghoraib1-del>/EMS.git
   cd EMS
   ```

2. Create a database named `EMS` and create the three tables described above (a SQL script will be added to a `Database` folder).

3. Set your connection string in `clsDataAccessSettings` (in the data access project):
   ```
   Server=YOUR_SERVER;Database=EMS;Trusted_Connection=True;TrustServerCertificate=True
   ```

4. Run `ConsoleApp1` to try the layers.

## Roadmap

- [x] Requirements
- [x] Database design and tables
- [x] Data access layer (employees, departments, users)
- [x] Business layer (employees, departments, users)
- [ ] Test the layers with the console app
- [ ] Web API project (controllers, DTOs, Swagger)
- [ ] Departments and Employees endpoints
- [ ] Global error handling and logging
- [ ] JWT authentication (login)
- [ ] Role-based authorization
- [ ] Pagination, search, and filtering
- [ ] Password hashing
- [ ] Unit tests
- [ ] Swagger screenshots and final documentation

## Author

**Ahmed Ghoraib**

## License

This project is licensed under the MIT License. See [LICENSE.txt](LICENSE.txt).****
