# Examination System — Backend API

Backend REST API for the **ITI Online Examination System**, built with **ASP.NET Core Web API (.NET 9)**, **ADO.NET (`Microsoft.Data.SqlClient`)**, and **Microsoft SQL Server** using an N-Tier Layered Architecture.

> **Current Status (Phase 2):** Database connectivity, 15 shared entity models, and the first shared smoke-test endpoint (`GET /api/courses` backed by `dbo.sp_Course_Select`) are implemented. Authentication/JWT, Instructor/Student feature endpoints, and reports are intentionally not implemented yet.

---

## Technology Stack

- **Framework:** .NET 9 (`net9.0`)
- **Language:** C#
- **Web API:** ASP.NET Core Web API
- **Database:** Microsoft SQL Server (`ExaminationSystem`)
- **Data Access:** ADO.NET (`Microsoft.Data.SqlClient` `6.1.8`) + Existing Stored Procedures
- **API Documentation:** `Microsoft.AspNetCore.OpenApi` (`9.0.23`) + Swagger UI (`Swashbuckle.AspNetCore.SwaggerUI` `9.0.6`)
- **DI / Configuration Abstractions:** `Microsoft.Extensions.DependencyInjection.Abstractions` (`9.0.21`), `Microsoft.Extensions.Configuration.Abstractions` (`9.0.21`)
- **IDE:** Visual Studio 2022
- **Version Control:** Git & GitHub

---

## Solution Structure

```text
ExaminationSystem.API/
│
├── ExaminationSystem.API.sln
├── .gitignore
├── README.md
│
├── ExaminationSystem.API/                 # Presentation Layer (ASP.NET Core Web API)
│   ├── Controllers/
│   │   ├── Instructor/
│   │   ├── Student/
│   │   └── Shared/
│   ├── Middleware/
│   ├── Extensions/
│   ├── Properties/
│   ├── Program.cs
│   ├── appsettings.json
│   └── appsettings.Development.json
│
├── ExaminationSystem.BLL/                 # Business Logic Layer (Class Library)
│   ├── Interfaces/
│   │   ├── Instructor/
│   │   ├── Student/
│   │   └── Shared/
│   ├── Services/
│   │   ├── Instructor/
│   │   ├── Student/
│   │   └── Shared/
│   ├── DTOs/
│   │   ├── Instructor/
│   │   │   ├── Requests/
│   │   │   └── Responses/
│   │   ├── Student/
│   │   │   ├── Requests/
│   │   │   └── Responses/
│   │   └── Shared/
│   │       ├── Requests/
│   │       └── Responses/
│   ├── Validators/
│   ├── Exceptions/
│   ├── Mapping/
│   └── Extensions/
│       └── ServiceCollectionExtensions.cs
│
├── ExaminationSystem.DAL/                 # Data Access Layer (Class Library)
│   ├── Interfaces/
│   │   ├── Instructor/
│   │   ├── Student/
│   │   └── Shared/
│   ├── Repositories/
│   │   ├── Instructor/
│   │   ├── Student/
│   │   └── Shared/
│   ├── Data/
│   │   ├── IDbConnectionFactory.cs
│   │   └── DbConnectionFactory.cs
│   └── Extensions/
│       └── ServiceCollectionExtensions.cs
│
└── ExaminationSystem.Models/              # Shared Models Layer (Class Library)
    └── Entities/
```

---

## Layer Responsibilities

- **ExaminationSystem.API (Presentation Layer):**
  HTTP requests/responses, controllers & routing, status codes, middleware, global exception handling, authentication/authorization configuration, Dependency Injection composition root, and OpenAPI/Swagger UI.
- **ExaminationSystem.BLL (Business Logic Layer):**
  Business service interfaces and implementations, business rules, input validation, Request/Response DTOs, entity-to-DTO mapping, and business exceptions.
- **ExaminationSystem.DAL (Data Access Layer):**
  SQL Server connection management (`IDbConnectionFactory` / `DbConnectionFactory`), repository interfaces and implementations, executing existing Stored Procedures via `Microsoft.Data.SqlClient`, and mapping database records to entities.
- **ExaminationSystem.Models (Shared Models Layer):**
  Database entities and strongly typed shared data models with no dependencies on other application layers.

---

## Project Dependency Diagram

```text
ExaminationSystem.API
   ├──► ExaminationSystem.BLL
   │       ├──► ExaminationSystem.DAL
   │       │       └──► ExaminationSystem.Models
   │       └──► ExaminationSystem.Models
   └──► ExaminationSystem.DAL (Dependency Injection registration only)
```

Runtime request flow:

```text
Frontend → API Controller → Business Service Interface → Business Service
         → Repository Interface → Repository → Stored Procedure → SQL Server
```

---

## Team Responsibilities

- **Alaa (Team Leader & Instructor Backend Developer):**
  Shared backend architecture initialization, Instructor authentication, Question Bank, Questions & Choices management, Course instructor operations, Exam generation & management, and Instructor reports.
- **Youstena (Student Backend Developer):**
  Student authentication, Student profile, Student courses, Available exams, Start exam, Save/Submit exam answers, Exam correction, and Student results.
- **Ahmed & Abdelfattah:**
  Separate Frontend application consuming the REST APIs.

---

## Local Setup & Database Connection

1. **Prerequisites:**
   - [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
   - Visual Studio 2022 (v17.14+)
   - Microsoft SQL Server with the `ExaminationSystem` database and Stored Procedures installed.

2. **Configure the SQL Server Connection String (User Secrets):**
   Do **not** commit real server names or credentials to `appsettings.json` or GitHub. Each team member configures their own local SQL Server instance using **.NET User Secrets**:

   ```powershell
   cd ExaminationSystem.API
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_LOCAL_SERVER;Database=ExaminationSystem;Trusted_Connection=True;TrustServerCertificate=True;"
   ```

   For example, with Windows Authentication on a local SQL Server instance:
   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=ExaminationSystem;Trusted_Connection=True;TrustServerCertificate=True;"
   ```

   - `TrustServerCertificate=True` is for **local development only**.
   - Alternatively, set the `ConnectionStrings__DefaultConnection` environment variable.
   - Because User Secrets are stored outside the repository (`%APPDATA%\Microsoft\UserSecrets\`), Alaa and Youstena can each point to their own local SQL Server without merge conflicts.

---

## Build and Run

From the solution root directory:

```powershell
dotnet restore
dotnet build
dotnet run --project ExaminationSystem.API
```

In the `Development` environment:
- **OpenAPI JSON:** `http://localhost:5115/openapi/v1.json`
- **Swagger UI:** `http://localhost:5115/swagger/index.html`

---

## Implemented Endpoints

### `GET /api/courses`

Temporary development-only integration smoke-test endpoint that retrieves all courses from SQL Server using `dbo.sp_Course_Select`.

**Example Response (`200 OK`):**

```json
[
  {
    "courseID": 1,
    "courseName": "C# Programming",
    "description": "Introduction to C# and .NET"
  }
]
```

**Current Implementation Limitations:**
- Authentication and Authorization (JWT) are not implemented yet.
- `GET /api/courses` is unauthenticated for local development smoke testing only and should not be treated as production-ready.
- Student, Exam, Question, and Report endpoints are planned for upcoming phases.

---

### `POST /api/instructor/login`

Name-based instructor identification endpoint backed by `dbo.sp_Instructor_Login`.

> **Academic Demonstration Limitation:** This endpoint identifies an instructor by name (with optional `instructorId` disambiguation) for local academic demonstration only. It does **not** verify passwords, issue JWT tokens, or enforce authorization.

#### Request Body

| Field | Type | Required | Description |
|---|---|---|---|
| `instructorName` | `string` | Yes | Instructor name (trimmed; 1–100 characters after trimming). |
| `instructorId` | `int?` | No | Optional positive integer used to disambiguate duplicate instructor names. |

#### Scenario A — Unique Instructor (`200 OK`)

Request:
```json
{
  "instructorName": "Aya"
}
```

Response (`200 OK`):
```json
{
  "instructorId": 12,
  "instructorName": "Aya",
  "departmentId": 13
}
```

#### Scenario B — Duplicate Instructor Names (`409 Conflict`)

When multiple instructors share the same name, the API returns RFC 7807 `ProblemDetails` with a `candidates` extension array:

Request:
```json
{
  "instructorName": "Rami"
}
```

Response (`409 Conflict`):
```json
{
  "title": "Multiple instructors found",
  "status": 409,
  "detail": "Please select the correct instructor.",
  "instance": "/api/instructor/login",
  "candidates": [
    {
      "instructorId": 1,
      "instructorName": "Rami",
      "departmentId": 1
    },
    {
      "instructorId": 6,
      "instructorName": "Rami",
      "departmentId": 4
    }
  ]
}
```

#### Scenario C — Resolve Duplicate Name (`200 OK`)

The frontend prompts the user to pick one candidate and resends the request with `instructorId` (the backend verifies that `instructorId` belongs to the matching name results from `dbo.sp_Instructor_Login`):

Request:
```json
{
  "instructorName": "Rami",
  "instructorId": 6
}
```

Response (`200 OK`):
```json
{
  "instructorId": 6,
  "instructorName": "Rami",
  "departmentId": 4
}
```

#### HTTP Status Codes

- `200 OK` — Instructor uniquely identified (or resolved via `instructorId`).
- `400 Bad Request` — Missing, empty, whitespace-only, or >100-character `instructorName`, `instructorId <= 0`, or malformed JSON.
- `404 Not Found` — No instructor matches `instructorName`, or `instructorId` does not match any candidate for that name.
- `409 Conflict` — Multiple instructors match `instructorName`; `candidates` extension lists all matching records.
- `500 Internal Server Error` — Unexpected application or database error (`ProblemDetails`).

#### Local Swagger Testing

1. Run `dotnet run --project ExaminationSystem.API`.
2. Open `http://localhost:5115/swagger/index.html`.
3. Expand `POST /api/instructor/login`, click **Try it out**, and test with `"Aya"` (`200`), `"Rami"` (`409`), and `"Rami"` + `6` (`200`).

---

### `GET /api/instructor/{instructorId}/courses`

Retrieves only the courses assigned to the specified instructor, enriched with course descriptions and distinct enrolled student counts.

> **Demonstration-Only Note:** The `instructorId` is obtained from the `POST /api/instructor/login` response. No JWT or authorization checks are enforced.

#### Route Parameter

| Parameter | Type | Required | Description |
|---|---|---|---|
| `instructorId` | `int` | Yes | Positive integer identifying the instructor. |

#### Required Stored Procedures & Strategy

- `dbo.sp_Report_Instructor_Courses` — Returns `CourseID`, `CourseName`, and `NumberOfStudents` (count of distinct students enrolled in each course via `dbo.Student_Course`, not students assigned per instructor) ordered by `CourseName`. Raises SQL error `50042` if the instructor does not exist.
- `dbo.sp_Course_Select` (via shared `ICourseRepository`) — Called **once** only when the instructor has assigned courses to attach `Description` without N+1 queries.

#### Example Response (`GET /api/instructor/2/courses` — `200 OK`)

```json
[
  {
    "courseId": 1,
    "courseName": "C# Programming Fundamentals",
    "description": "Learn C# syntax, variables, control structures, methods, and object-oriented programming.",
    "numberOfStudents": 30
  },
  {
    "courseId": 2,
    "courseName": "Object-Oriented Programming",
    "description": "Understand encapsulation, inheritance, polymorphism, and abstraction using C#.",
    "numberOfStudents": 30
  }
]
```

If an existing instructor has no assigned courses (e.g. `GET /api/instructor/12/courses`), the endpoint returns `200 OK` with `[]`.

#### HTTP Status Codes

- `200 OK` — Returns the instructor's assigned courses (or `[]` if none).
- `400 Bad Request` — `instructorId` is `0`, negative, non-integer, or exceeds `INT` range.
- `404 Not Found` — Instructor does not exist (`ProblemDetails`).
- `500 Internal Server Error` — Unexpected application or database error (`ProblemDetails`).

#### Local Swagger Testing

1. Run `dotnet run --project ExaminationSystem.API`.
2. Open `http://localhost:5115/swagger/index.html`.
3. Expand `GET /api/instructor/{instructorId}/courses`, click **Try it out**, and test with `1`, `2`, `12` (`[]`), `99999` (`404`), and `0` (`400`).

---

## Git Collaboration Workflow

- `main` — Protected integration branch with stable, reviewed code.
- `feature/instructor-api` — Alaa's branch for Instructor features.
- `feature/student-api` — Youstena's branch for Student features.

Workflow:
1. Pull the latest `main` before starting work.
2. Create or work in your feature branch.
3. Open a Pull Request into `main` for code review before merging.
