# BTech Student Management API

Industrial-style .NET 8 Web API for BTech student management using Dapper, SQL Server stored procedures, JWT authentication, role-based authorization, global exception handling, and structured logs.

## Run Locally

```powershell
cd C:\movies\NewDotNetRandomProject
dotnet restore
dotnet run --launch-profile https
```

Visual Studio 2022 also opens Swagger by default because `launchSettings.json` has `launchBrowser: true` and `launchUrl: swagger`.

```text
https://localhost:7174/swagger
```

## Database

The app uses local SQL Server:

```text
Data Source=DESKTOP-TB3I824; Database=NewDotNetDB; User Id=sa; Password=admin@123; Encrypt=True; TrustServerCertificate=True;
```

At startup, `SqlServerDatabaseInitializer` connects to `master`, creates `NewDotNetDB` if it does not exist, then creates the student-management schema and stored procedures.

You can also run the full SQL manually in SSMS:

```text
Sql\InitializeDatabase.sql
```

## Redis Cache

Cache behavior is environment-specific, similar to Spring Boot profiles:

| Environment | Config file | Provider |
|---|---|---|
| Development | `appsettings.Development.json` | `Memory` (no Redis required) |
| Production | `appsettings.Production.json` | `Redis` |

Shared cache settings live in `appsettings.json`:

```json
{
  "Cache": {
    "Provider": "Memory",
    "RedisConnectionString": "localhost:6379",
    "InstanceName": "StudentManagement:",
    "DefaultExpirationMinutes": 15
  }
}
```

Cached reads include departments, subjects, student lists/profiles, fee summaries, and fee dashboard data. SQL Server remains the source of truth. Write operations such as student update, department update, marks update, and fee payment invalidate related cache keys.

If Redis is configured but unavailable, the API falls back to SQL Server instead of returning 500.

For production, override the Redis host with an environment variable:

```text
Cache__RedisConnectionString=your-redis-host:6379
```

Run locally in Development (default in Visual Studio):

```powershell
dotnet run --launch-profile https
```

Run with Production cache settings:

```powershell
$env:ASPNETCORE_ENVIRONMENT="Production"
dotnet run --launch-profile https
```

## Demo Login

Admin user:

```json
{
  "userName": "admin",
  "password": "admin@123"
}
```

If login fails, rerun `Sql\InitializeDatabase.sql` so the seeded users exist in `NewDotNetDB`.

Teacher user:

```json
{
  "userName": "teacher.cse",
  "password": "teacher@123"
}
```

Sample student users:

```text
student.first  / student@123  (1st year)
student.second / student@123  (2nd year)
student.third  / student@123  (3rd year)
student.fourth / student@123  (4th year)
```

Use the returned JWT as:

```text
Authorization: Bearer <token>
```

## API Endpoints

- `POST /api/auth/login` generates a JWT token.
- `GET /api/students` lets Admin list all students with department, year, active, and fee-status filters.
- `GET /api/students/{studentId}` lets Admin view a complete student profile.
- `POST /api/students` registers a BTech student and requires the `Admin` role.
- `PUT /api/students/{studentId}` lets Admin modify student data.
- `DELETE /api/students/{studentId}` lets Admin soft-deactivate a student.
- `PUT /api/marks` creates or updates marks and requires the `Teacher` role.
- `GET /api/students/{studentId}/marks` reads a student's current-year marks for Admin/Teacher.
- `GET /api/students/me/marks` lets a Student read only their own current-year marks.
- `GET /api/departments` lists departments.
- `POST /api/departments` lets Admin add a department.
- `PUT /api/departments/{departmentId}` lets Admin update a department.
- `GET /api/fees/students/{studentId}` lets Admin view student fee status.
- `POST /api/fees/payments` lets Admin record a fee payment.
- `GET /api/fees/summary` gives Admin a paid/partial/pending dashboard summary.
- `GET /api/fees/me` lets a Student read only their own fee status.
- `GET /api/subjects?academicYear=1` lists first, second, third, or fourth year subjects.
- `GET /health` returns a health check response.

## Business Rules

- Admin registers students and creates their login.
- Admin can view and modify all student profile data.
- Admin can manage departments and record fee payments.
- Teacher can update marks only for subjects assigned to that teacher.
- Marks can be updated only for subjects in the student's current BTech year.
- Student can read only their own marks and fee status.
- Fee status is calculated as `Pending`, `Partial`, or `Paid`.
- Core logic is enforced through stored procedures as well as API authorization.

## Production Standards Included

- Request pipeline: Swagger, global exception handling, HTTPS, request timing middleware, JWT authentication, role authorization, controllers.
- Logging: Serilog global logging plus `RequestTimingMiddleware`; logs are written to console and `logs/api-.log`.
- Security: JWT bearer tokens, role authorization, salted password hashing, parameterized stored procedure calls, and centralized validation.
- Data access: Dapper repositories call stored procedures instead of embedding business SQL in controllers.
- Cache: Redis distributed cache reduces DB calls for read-heavy master and dashboard data, with invalidation after writes.
- Database: departments, fee structures, fee payments, indexes, constraints, foreign keys, seed data, and stored procedures in `Sql\InitializeDatabase.sql`.
