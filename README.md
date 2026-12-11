# Employee Management System

An ASP.NET Core MVC application for managing employee records with session-based admin login and SQL Server storage.

## Features

- Admin login with session authentication and BCrypt password hashing.
- Employee CRUD operations: Add, View, Edit and Soft Delete.
- Client-side and server-side validation for employee details.
- Duplicate email validation when adding an employee.
- SweetAlert2 notifications for login and CRUD actions.
- Server-side employee search by name and email.
- Server-side pagination with 10 employees per page.
- Parameterized SQL queries using ADO.NET.

## Technology Stack

- ASP.NET Core MVC (.NET 8)
- C#
- Microsoft SQL Server
- HTML, CSS, Bootstrap, JavaScript and jQuery
- SweetAlert2
- BCrypt.Net-Next

## Project Setup

1. Open the solution/project folder in Visual Studio Code or Visual Studio.
2. Open `Database/EmployeeManagement.sql` in SQL Server Management Studio and execute the script.
3. Update the `DefaultConnection` value in `appsettings.json` to match your SQL Server instance.
4. Open a terminal in the project directory and run:

   ```powershell
   dotnet restore
   dotnet build
   dotnet run
   ```

5. Open the localhost URL shown in the terminal.

## Default Admin Login

- Email: `admin@gmail.com`
- Password: `Admin@123`

## Main API Endpoints

| Method | Endpoint                | Description                               |
| ------ | ----------------------- | ----------------------------------------- |
| POST   | `/api/AuthApi/login`    | Admin login                               |
| POST   | `/api/AuthApi/logout`   | Clear login session                       |
| GET    | `/api/EmployeeApi`      | List employees with search and pagination |
| GET    | `/api/EmployeeApi/{id}` | Get employee details                      |
| POST   | `/api/EmployeeApi`      | Add employee                              |
| PUT    | `/api/EmployeeApi/{id}` | Update employee                           |
| DELETE | `/api/EmployeeApi/{id}` | Soft-delete employee                      |

Employee listing supports `searchTerm` and `pageNumber` query parameters. The page size is 10 records.

## Screenshots

Application screenshots are available in `Documentation/Screenshots/`.

## Database

The SQL script creates the `EmployeeManagementDB` database and the `Users` and `Employees` tables. Employee deletion is handled using the `IsDeleted` flag, so records are retained in the database.
