# Megmment Classes - Management System

## 🚀 Overview
A sophisticated Web API system designed for the logical management of an educational course center. The system manages complex relationships between **Students**, **Teachers**, and **Courses**, while adhering to modern development principles, generic programming, and a clean separation of concerns.



## 🏗 Architecture & Design Patterns
The project is built using a Layered Architecture to ensure a clear distinction between different system responsibilities:

1.  **API Layer:** Handles HTTP requests through Controllers, manages Dependency Injection in `Program.cs`, and utilizes AutoMapper to convert Entities into DTOs.
2.  **Core Layer:** The "heart" of the application. It contains Database Entities, Data Transfer Objects (DTOs), Service and Repository Interfaces, and Mapping Profiles.
3.  **Service Layer:** The business logic layer that mediates between the API and the Data layer. It manages the asynchronous flow and coordinates saves through the Repository.
4.  **Data Layer:** Manages data access by implementing the Repository Pattern, handling the `DbContext` for SQL Server, and managing Database Migrations.



## 🛠 Key Technologies
* **Backend Framework:** .NET 8 (C#)
* **Database & ORM:** SQL Server via Entity Framework Core
* **Mapping Tool:** AutoMapper (utilizing `ReverseMap` for bi-directional mapping)
* **Documentation:** Swagger UI (customized to support `TimeOnly` types)
* **Asynchronous Programming:** Extensive use of `Task` and `Async/Await` across all layers.

## 📑 API Endpoints
The system exposes a full RESTful interface for all entities:

### Students
* `GET /api/Students` - Retrieves all students as DTOs.
* `POST /api/Students` - Adds a new student with a unique ID validation.
* `PUT /api/Students/{id}` - Updates existing student records.

### Teachers
* `GET /api/Teachers` - Retrieves the list of teachers.
* `DELETE /api/Teachers/{id}` - Removes a teacher record and returns a `NoContent` response.

### Courses
* `GET /api/Course/{id}` - Retrieves a specific course by its unique code.
* `POST /api/Course` - Creates a new course, including schedules (`eDays`) and grade ranges (`eGrade`).



## ⚙️ Configuration & Setup
1.  **Database:** The system is configured to work with `(localdb)\MSSQLLocalDB`.
2.  **Migrations:** To apply the database schema, run the following command in the Package Manager Console:
    ```powershell
    Update-Database
    ```
3.  **TimeOnly Support:** A custom schema mapping was implemented in `Program.cs` to support time formats in Swagger:
    ```csharp
    options.MapType<TimeOnly>(() => new OpenApiSchema { Type = "string", Example = new OpenApiString("10:30") });
    ```

## 💡 Highlights in Code
* **Data Consistency:** Reliable use of `SaveChangesAsync` within the Service layer after Repository operations.
* **Complex Mapping:** Efficient management of entity relationships within the `MappingProfile`.
* **Clean Code:** Strict adherence to Constructor Injection and highly readable, documented code.