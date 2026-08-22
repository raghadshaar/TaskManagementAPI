# Task Management RESTful API

A RESTful API for managing tasks, projects, users, labels, and comments. The system allows users to create, update, track, filter, and manage tasks using a Clean Architecture approach.

## Features

- Task CRUD operations
- Task priorities: Low, Medium, High
- Task statuses: Pending, In Progress, Completed, Cancelled
- Task status workflow validation
- Search tasks by title or description
- Filter tasks by status, priority, and due date range
- Optional pagination
- Sorting by due date, created date, and priority
- Overdue task detection using `IsOverdue`
- Labels and tags management
- Add and remove labels from tasks
- Comments associated with tasks
- User registration and management
- Password hashing
- JWT Authentication and Authorization
- Server-side validation
- Global exception handling
- Swagger/OpenAPI documentation

## Architecture

The project follows **Clean Architecture** and is separated into four projects:

```text
TaskManagementSystem
│
├── TaskManagementSystem.Domain
│   ├── Entities
│   └── Enums
│
├── TaskManagementSystem.Application
│   ├── DTOs
│   ├── Interfaces
│   ├── Models
│   ├── Services
│   └── Mappings
│
├── TaskManagementSystem.Infrastructure
│   ├── Data
│   ├── Repositories
│   └── Services
│
└── TaskManagementSystem.API
    ├── Controllers
    ├── Middleware
    └── Program.cs
```

### Domain Layer

Contains the core business entities and enums.

### Application Layer

Contains DTOs, repository and service interfaces, application services, mappings, and business logic.

### Infrastructure Layer

Contains Entity Framework Core, database configuration, repositories, and infrastructure services.

### API Layer

Contains controllers, JWT configuration, middleware, Swagger, and HTTP-related functionality.

## Technologies

- C#
- ASP.NET Core Web API
- .NET
- Entity Framework Core
- SQL Server
- AutoMapper
- JWT Authentication
- Swagger / OpenAPI
- Git & GitHub

## Task Status Workflow

Tasks follow the following workflow:

```text
Pending → In Progress → Completed
    │           │
    └───────────┴────→ Cancelled
```

A task can be cancelled from any status.

## Task Priority

Tasks support three priority levels:

```text
Low
Medium
High
```

Tasks can be filtered by priority and sorted from High to Low.

## Search, Filtering, Pagination and Sorting

The task endpoint supports query parameters for:

- Search by title or description
- Filter by status
- Filter by priority
- Filter by due date range
- Optional page number
- Optional page size
- Sorting by due date
- Sorting by created date
- Sorting by priority

Example:

```text
GET /api/Tasks?search=API&priority=High&sortBy=priority&descending=true
```

## Authentication

The API uses **JWT Bearer Authentication**.

Users can register and log in to obtain a JWT token. Protected endpoints require a valid token.

Example header:

```text
Authorization: Bearer <your-token>
```

## Authorization

Authorization is based on the user's relationship with the resource.

### Projects

- `ProjectMember` is the basis for project authorization.
- Users can only view and interact with projects where they are members.
- When a user creates a project, they are automatically added as a project member.
- No project owner or member role is currently used because it is not required by the project requirements.

### Tasks

- Task creators and assigned users can access a task.
- Only the task creator can delete a task.
- Task status changes require the user to have access to the task.
- Task update permissions are intended to be restricted to the task creator.

### Comments

- Users can access comments through tasks they are authorized to access.
- Users can delete only their own comments.

## Validation

Server-side validation is implemented using Data Annotations and business validation.

Examples include:

- Required task title
- Maximum title length
- Maximum description length
- Valid task priority
- Existing project validation
- Existing assigned user validation
- Duplicate user email validation
- Duplicate label name validation

## Global Error Handling

The API uses global exception handling middleware to provide consistent HTTP responses.

Examples:

| Exception | HTTP Status |
|---|---:|
| `KeyNotFoundException` | 404 |
| `ArgumentException` | 400 |
| `InvalidOperationException` | 409 |
| `UnauthorizedAccessException` | 403 |
| Unexpected Exception | 500 |

## Database

The application uses **SQL Server** with Entity Framework Core.

Main entities include:

- User
- Task
- Project
- Comment
- Label
- TaskLabel
- ProjectMember

`TaskLabel` represents the many-to-many relationship between tasks and labels.

`ProjectMember` represents the many-to-many relationship between projects and users.

## API Controllers

The API currently provides controllers for:

- `UsersController`
  - Register
  - Login
  - Get Users
  - Get User
  - Update User
  - Delete User

- `ProjectsController`
  - Get Projects
  - Get Project
  - Get Project Tasks
  - Create Project
  - Update Project
  - Delete Project

- `TasksController`
  - Get Tasks
  - Get Task
  - Create Task
  - Update Task
  - Update Status
  - Delete Task
  - Get Task Labels
  - Add Label to Task
  - Remove Label from Task

- `CommentsController`
  - Get Task Comments
  - Get Comment
  - Create Comment
  - Delete Comment

- `LabelsController`
  - Get Labels
  - Get Label
  - Create Label
  - Update Label
  - Delete Label

## Running the Project

### Prerequisites

- .NET SDK
- SQL Server / SQL Server LocalDB
- Visual Studio or another .NET IDE

### Configuration

Update the database connection string in the API configuration.

Then apply the Entity Framework Core migrations:

```powershell
Update-Database
```

### Run

Run the API project:

```bash
dotnet run
```

Swagger can then be used to explore and test the API endpoints.

## Test Data

The project includes seed data for testing the API.

Additional test data can be generated for users and tasks to test:

- Search
- Filtering
- Sorting
- Optional pagination
- Due dates
- Overdue tasks
- Task priorities
- Task statuses
- Project membership
- Labels

## Project Status

The project implements the required Task Management RESTful API features using Clean Architecture, Entity Framework Core, JWT Authentication, server-side validation, and global exception handling.

## Author

**Raghad Shaar**
