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

Identifies an instructor using both `instructorId` and `instructorName`, and returns the complete instructor profile (including department and branch details) for the My Courses frontend.

> **Academic Demonstration Limitation:** This endpoint verifies `instructorId` and `instructorName` against the database for local academic demonstration only. It does **not** verify passwords, issue JWT tokens, or enforce secure authorization.

#### Request Body

Both properties are **required**:

| Field | Type | Required | Description |
|---|---|---|---|
| `instructorId` | `int` | Yes | Positive integer identifying the instructor (`>= 1`). |
| `instructorName` | `string` | Yes | Instructor name (trimmed; 1–100 characters after trimming). |

#### Required Stored Procedures

- `dbo.sp_Instructor_Login` — Looks up all instructors matching `instructorName` (case-insensitive per database collation).
- `dbo.sp_Select_Department` — Retrieves `DepartmentName` and `BranchID` for the matched instructor's `DepartmentID`.
- `dbo.sp_Select_Branch` — Retrieves `BranchName` for the department's `BranchID`.

#### Example Request & Response (`200 OK`)

Request:
```json
{
  "instructorId": 6,
  "instructorName": "Rami"
}
```

Response (`200 OK`):
```json
{
  "instructorId": 6,
  "instructorName": "Rami",
  "departmentId": 4,
  "departmentName": "Enterprise .NET",
  "branchId": 1,
  "branchName": "Smart Village"
}
```

#### HTTP Status Codes

- `200 OK` — `instructorId` and `instructorName` match the same instructor record; returns the full profile.
- `400 Bad Request` — Missing, `null`, `0`, negative, fractional, or out-of-range `instructorId`; missing, `null`, empty, whitespace-only, or >100-character `instructorName`; or malformed JSON.
- `404 Not Found` — No instructor matches both `instructorId` and `instructorName` (`"Invalid Instructor ID or name."`).
- `500 Internal Server Error` — Unexpected application, database, or data integrity error (`ProblemDetails`).

#### My Courses Frontend Integration Flow

1. Frontend calls `POST /api/instructor/login` with `{ "instructorId", "instructorName" }` to obtain the instructor profile (`instructorId`, `instructorName`, `departmentId`, `departmentName`, `branchId`, `branchName`).
2. Frontend calls `GET /api/instructor/{instructorId}/courses` to populate the assigned courses sidebar, course cards, descriptions, and enrolled student counts.

#### Local Swagger Testing

1. Run `dotnet run --project ExaminationSystem.API`.
2. Open `http://localhost:5115/swagger/index.html`.
3. Expand `POST /api/instructor/login`, click **Try it out**, and test with `{ "instructorId": 6, "instructorName": "Rami" }` (`200`) and `{ "instructorId": 1, "instructorName": "Aya" }` (`404`).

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

### `GET /api/instructor/{instructorId}/courses/{courseId}/overview`

Retrieves course overview metrics (description, enrolled student count, exam count, and question count) for a course assigned to the specified instructor, backed by `dbo.sp_Instructor_Course_Overview`.

#### Example Response (`200 OK`)

```json
{
  "courseId": 1,
  "courseName": "C# Programming Fundamentals",
  "description": "Learn C# syntax, variables, control structures, methods, and object-oriented programming.",
  "numberOfStudents": 30,
  "numberOfExams": 5,
  "numberOfQuestions": 100
}
```

#### HTTP Status Codes

- `200 OK` — Returns the course overview (including `0` counts when applicable).
- `400 Bad Request` — Invalid or non-positive `instructorId` or `courseId`.
- `403 Forbidden` — Course is not assigned to the specified instructor.
- `404 Not Found` — Instructor or course does not exist.
- `500 Internal Server Error` — Unexpected application or database error (`ProblemDetails`).

---

### `GET /api/instructor/{instructorId}/courses/{courseId}/students`

Retrieves all enrolled students, their latest or exam-specific attempts, performance statistics, and score distribution for a course assigned to the specified instructor, backed by `dbo.sp_Instructor_Course_Students_Grades`.

#### Query Parameters

| Parameter | Type | Required | Description |
|---|---|---|---|
| `examId` | `int?` | No | Optional positive exam ID. When omitted, selects each student's latest recorded attempt in the course (`StartTime DESC, ExamID DESC`). When supplied, filters attempts to that exam while retaining enrolled students without attempts. |

#### Student Status Definitions

- `NotStarted` — No exam attempt exists in the selected scope.
- `InProgress` — An attempt exists (`StartTime` set) but has not been submitted (`SubmitTime` is `null`).
- `Submitted` — An attempt has been submitted (`SubmitTime` set) but has no score (`Score` is `null`).
- `Completed` — An attempt has been submitted and has a non-null `Score` (`Result` is `"Pass"` for `>= 60`, `"Fail"` for `< 60`).

#### Statistics & Score Distribution Rules

- `passMark` is `60` (`60%`).
- `enrolledStudents` = total enrolled students returned; `tookExam` = students with non-null `examId`; `gradedStudents` = `Completed` attempts with non-null `score`.
- `averageScore` and `passRate` are rounded to 2 decimal places (`null` when `gradedStudents == 0`).
- `scoreDistribution` always returns 5 fixed buckets (`0-59`, `60-69`, `70-79`, `80-89`, `90-100`) using exact numeric boundaries (`[0,60)`, `[60,70)`, `[70,80)`, `[80,90)`, `[90,100]`) for graded students only.

#### HTTP Status Codes

- `200 OK` — Returns statistics, score distribution, and enrolled students.
- `400 Bad Request` — Invalid or non-positive `instructorId`, `courseId`, or `examId`.
- `403 Forbidden` — Course is not assigned to the specified instructor.
- `404 Not Found` — Instructor, course, or `examId` (within the course) does not exist.
- `500 Internal Server Error` — Unexpected application or database error (`ProblemDetails`).

#### Local Swagger Testing

1. Run `dotnet run --project ExaminationSystem.API`.
2. Open `http://localhost:5115/swagger/index.html`.
3. Test `GET /api/instructor/{instructorId}/courses/{courseId}/overview` and `GET /api/instructor/{instructorId}/courses/{courseId}/students` with `instructorId=2`, `courseId=1`, and optional `examId=24`.

---

### `GET /api/instructor/{instructorId}/exams/{examId}/students/{studentId}/answers`

Retrieves the complete question-by-question answer review for a student's **submitted and graded** exam attempt.

> **Security & Demonstration Note:** Teaching-assignment validation is business-scope validation only; JWT/secure authorization is not implemented yet. Model answers are never fetched or returned unless the instructor's teaching assignment and the student's completed attempt are verified first.

#### Route Parameters

| Parameter | Type | Required | Description |
|---|---|---|---|
| `instructorId` | `int` | Yes | Positive integer identifying the instructor. |
| `examId` | `int` | Yes | Positive integer identifying the exam. |
| `studentId` | `int` | Yes | Positive integer identifying the student. |

#### Review Eligibility & Stored Procedure Dependencies

1. `dbo.sp_select_instructor` — Verifies instructor exists (`404` if missing).
2. `dbo.sp_Exam_Select` — Verifies exam exists and retrieves `Title` and `CourseID` (`404` if missing).
3. `dbo.sp_Teaches_Select` — Verifies the exam's course is assigned to the instructor (`403` if not).
4. `dbo.sp_select_student` & `dbo.sp_Student_Course_Select` — Verifies student exists and is enrolled in the course (`404` if not).
5. `dbo.sp_Student_Exam_Select` — Verifies attempt exists (`404` if missing) and both `SubmitTime` and `Score` are non-null (`409` if unsubmitted or ungraded).
6. **Only after eligibility passes:**
   - `dbo.sp_Report_ExamQuestions` — Retrieves all exam questions (ordered by `QuestionType, QuestionID`) and MCQ choices.
   - `dbo.sp_Exam_Question_Select` — Retrieves `ModelAnswer` for each question in the exam.
   - `dbo.sp_Student_Exam_Question_Select` — Retrieves `StudentAnswer` and authoritative `Grade` for this student and exam.

#### Question, Choice & Answer Normalization Rules

- **MCQ:** Choices are returned ordered by `ChoiceID` (`"1"`..`"4"`).
- **TF:** Always returns two logical choices: `"True"` and `"False"`. Stored `"T"`/`"True"` normalize to `"True"`, and `"F"`/`"False"` normalize to `"False"`.
- **Unanswered Questions:** Blank or missing answers normalize to `studentAnswer: null`, `status: "Unanswered"`, `isCorrect: false`, all choices `isSelected: false`, and preserve the stored nullable `grade` while still including the question in `questions` and identifying `correctAnswer`.
- **Overall Result:** `totalQuestions` = actual `Exam_Question` count; `correctAnswers + incorrectAnswers + unansweredQuestions == totalQuestions`; `score` = persisted `Student_Exam.Score`.

#### HTTP Status Codes

- `200 OK` — Complete answer review.
- `400 Bad Request` — Zero, negative, malformed, or overflowing route IDs.
- `403 Forbidden` — Exam's course is not assigned to the specified instructor.
- `404 Not Found` — Instructor, exam, student, enrollment, or exam attempt not found.
- `409 Conflict` — Attempt exists but has not been submitted or graded yet.
- `500 Internal Server Error` — Unexpected application, database, or data-integrity failure (`ProblemDetails`).

#### Local Swagger Testing

1. Run `dotnet run --project ExaminationSystem.API`.
2. Open `http://localhost:5115/swagger/index.html`.
3. Expand `GET /api/instructor/{instructorId}/exams/{examId}/students/{studentId}/answers` and test with `instructorId=2`, `examId=24`, `studentId=1` (`404` when no attempt exists, `200` when a completed attempt exists), and `instructorId=1` (`403`).
4. **Live Testing Limitation:** While `dbo.Student_Exam` has zero rows, live tests verify `400`/`403`/`404` and error safety; `200` mapping and `409` conflict logic are verified via isolated `.NET 9` tests.

---

### Instructor Exams Management (Task 05)

- `GET /api/instructor/{instructorId}/courses/{courseId}/exams` — Lists course exams with `attemptsCount`, `canEdit`, `canDelete`, `availableMcqCount`, and `availableTfCount`.
- `POST /api/instructor/{instructorId}/courses/{courseId}/exams` — Generates an atomic randomized exam (`6` MCQ, `4` TF; defaults: `"{CourseName} Exam"`, `60` mins) via `dbo.sp_Exam_Generate`; returns `201 Created` (`409` if insufficient questions).
- `GET /api/instructor/{instructorId}/exams/{examId}/questions` — Returns exam metadata, questions, choices with `isCorrect`, and per-question graded attempt performance (`null` percentage when `gradedAttemptsCount == 0`).
- `PUT /api/instructor/{instructorId}/exams/{examId}` — Updates `title` and `duration` via `dbo.sp_Exam_Update` (`409` if attempts exist).
- `DELETE /api/instructor/{instructorId}/exams/{examId}` — Deletes an exam via `dbo.sp_Exam_Delete` (`204 No Content`, `409` if attempts exist).

---

### Instructor Question Bank Management (Task 06)

- `GET /api/instructor/{instructorId}/courses/{courseId}/questions` — Lists all course questions (`totalQuestions`, `mcqCount`, `tfCount`, choices with `isCorrect`, `isUsedInExam`, `canEdit`, `canDelete`).
- `POST /api/instructor/{instructorId}/courses/{courseId}/questions` — Atomically creates an MCQ (4 distinct nonblank choices `1`–`4`) or TF (`True`/`False`) question inside a `SqlTransaction` (`201 Created`).
- `PUT /api/instructor/{instructorId}/questions/{questionId}` — Atomically updates question text, choices, and correct answer (`200 OK`); rejects type changes (`400`) and questions used in any exam (`409`).
- `DELETE /api/instructor/{instructorId}/questions/{questionId}` — Deletes an unused question and its choices via `dbo.sp_Question_Delete` (`204 No Content`, `409` if used in any exam).

---

### Instructor Course Topics & Logout (Task 07)

#### `GET /api/instructor/{instructorId}/courses/{courseId}/topics`

Read-only endpoint returning all topics associated with the specified course using `dbo.sp_Course_Topic_Select` and `dbo.sp_Topic_Select` (no N+1 queries).

- `200 OK` — `{ "courseId", "totalTopics", "topics": [{ "topicId", "topicName" }] }` (returns `totalTopics: 0, topics: []` if none).
- `400 Bad Request` — Invalid or non-positive IDs.
- `403 Forbidden` — Course is not assigned to the instructor.
- `404 Not Found` — Instructor or course does not exist.

#### Instructor Logout (Client-Side Flow)

`POST /api/instructor/login` is **stateless** (no JWT, cookies, or server-side session). Therefore, no server-side logout endpoint is needed. When the instructor clicks **Logout**, the frontend must:
1. Clear stored instructor profile data (`localStorage` / `sessionStorage` / app state).
2. Clear authentication state and cached course/workspace data.
3. Redirect to the Login page and ensure protected routes guard against unauthenticated access (including browser Back/Forward navigation).

---

## Git Collaboration Workflow

- `main` — Protected integration branch with stable, reviewed code.
- `feature/instructor-api` — Alaa's branch for Instructor features.
- `feature/student-api` — Youstena's branch for Student features.

Workflow:
1. Pull the latest `main` before starting work.
2. Create or work in your feature branch.
3. Open a Pull Request into `main` for code review before merging.
