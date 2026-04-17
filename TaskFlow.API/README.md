# TaskFlow API — ASP.NET Core 8 Backend

## 🗂️ Project Structure

```
TaskFlow.API/
├── Domain/
│   └── Entities/           ← Entities.cs  (User, Team, TaskItem, ChangeRequest, SystemSettings)
├── Infrastructure/
│   ├── Data/               ← AppDbContext.cs  (EF Core + seed data)
│   ├── Repositories/       ← Repositories.cs  (all 5 repo implementations)
│   └── Services/           ← InfrastructureServices.cs  (JWT + Email)
├── Application/
│   ├── DTOs/               ← AllDtos.cs  (every DTO in one file)
│   ├── Helpers/            ← WeightCalculator.cs
│   ├── Interfaces/
│   │   ├── Repositories/   ← IRepositories.cs
│   │   └── Services/       ← IServices.cs
│   └── Services/           ← AuthService, UserService, TeamService, TaskService,
│                              ChangeRequestService, DashboardService, SystemSettingsService
├── API/
│   ├── Controllers/        ← Auth, Users, Teams, Tasks, ChangeRequests, Dashboard, Settings
│   ├── Middleware/         ← ExceptionMiddleware.cs
│   └── Extensions/         ← ServiceExtensions.cs
├── Migrations/             ← InitialCreate + ModelSnapshot
├── Program.cs
└── appsettings.json
```

---

## ⚙️ Setup

### 1. Prerequisites
- .NET 8 SDK
- SQL Server (LocalDB or full)
- SMTP account (Gmail App Password recommended)

### 2. Configure `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TaskFlowDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Secret": "TaskFlow_SuperSecretKey_ChangeInProduction_2024!",
    "Issuer": "TaskFlow.API",
    "Audience": "TaskFlow.Client",
    "ExpiryHours": "24"
  },
  "Email": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": "587",
    "FromName": "TaskFlow",
    "FromAddress": "your-email@gmail.com",
    "Username": "your-email@gmail.com",
    "Password": "your-16-char-app-password"
  },
  "AllowedOrigins": ["http://localhost:5173"]
}
```

### 3. Run migrations & seed
```bash
dotnet ef database update
# Or the app auto-migrates on startup via db.Database.Migrate()
```

### 4. Start
```bash
dotnet run
# Swagger UI: https://localhost:5001/swagger
```

### 5. Demo accounts (all password: `Password123!`)
| Role        | Email                  |
|-------------|------------------------|
| Admin       | admin@company.com      |
| Team Leader | sarah@company.com      |
| Team Leader | robert@company.com     |
| Member      | mike@company.com       |
| Member      | emily@company.com      |
| Member      | james@company.com      |
| Member      | lisa@company.com       |

---

## 🔑 Authentication

All protected endpoints require:
```
Authorization: Bearer <token>
```

---

## 📋 Full API Reference

### AUTH  `/api/auth`
| Method | Route                  | Auth | Description                          |
|--------|------------------------|------|--------------------------------------|
| POST   | /register              | ❌   | Register (always gets role: member)  |
| POST   | /login                 | ❌   | Login + role validation              |
| POST   | /forgot-password       | ❌   | Send 6-digit OTP to email            |
| POST   | /verify-code           | ❌   | Verify OTP                           |
| POST   | /reset-password        | ❌   | Set new password with verified OTP   |

#### POST /api/auth/register
```json
{
  "fullName": "John Doe",
  "email": "john@company.com",
  "password": "Password123!",
  "confirmPassword": "Password123!"
}
```

#### POST /api/auth/login
```json
{
  "email": "sarah@company.com",
  "password": "Password123!",
  "role": "team_leader"
}
```

#### POST /api/auth/forgot-password
```json
{ "email": "john@company.com" }
```

#### POST /api/auth/verify-code
```json
{ "email": "john@company.com", "code": "123456" }
```

#### POST /api/auth/reset-password
```json
{
  "email": "john@company.com",
  "code": "123456",
  "newPassword": "NewPass123!",
  "confirmPassword": "NewPass123!"
}
```

---

### USERS  `/api/users`
| Method | Route        | Auth           | Description                     |
|--------|--------------|----------------|---------------------------------|
| GET    | /            | Admin          | List all users ?role=&search=   |
| GET    | /stats       | Admin          | Role counts                     |
| GET    | /me          | Any            | Current user profile            |
| GET    | /{id}        | Admin/Leader   | Get user by id                  |
| POST   | /            | Admin          | Create user (temp password)     |
| PUT    | /{id}        | Admin          | Update user                     |
| DELETE | /{id}        | Admin          | Soft-delete user                |

#### POST /api/users
```json
{
  "fullName": "New User",
  "email": "new@company.com",
  "role": "member",
  "teamId": 1
}
```

#### PUT /api/users/{id}
```json
{
  "fullName": "Updated Name",
  "role": "team_leader",
  "teamId": 2
}
```

---

### TEAMS  `/api/teams`
| Method | Route   | Auth  | Description       |
|--------|---------|-------|-------------------|
| GET    | /       | Any   | List all teams    |
| GET    | /{id}   | Any   | Get team details  |
| POST   | /       | Admin | Create team       |
| PUT    | /{id}   | Admin | Update team       |
| DELETE | /{id}   | Admin | Delete team       |

#### POST /api/teams
```json
{
  "name": "Frontend Team",
  "teamLeaderId": 2,
  "memberIds": [3, 4, 5]
}
```

---

### TASKS  `/api/tasks`
| Method | Route                  | Auth          | Description                              |
|--------|------------------------|---------------|------------------------------------------|
| GET    | /                      | Any           | List tasks (members see only theirs)     |
| GET    | /my                    | Any           | Current user's tasks                     |
| GET    | /{id}                  | Any           | Get task detail                          |
| GET    | /weight-preview        | Any           | Preview weight before create             |
| POST   | /                      | Admin/Leader  | Create task                              |
| PUT    | /{id}                  | Admin/Leader  | Update task                              |
| PATCH  | /{id}/status           | Any           | Update status                            |
| PATCH  | /{id}/acknowledge      | Any           | Acknowledge task                         |
| DELETE | /{id}                  | Admin/Leader  | Delete task                              |

#### POST /api/tasks
```json
{
  "title": "Implement User Auth",
  "description": "Build login and registration with JWT",
  "priority": "high",
  "complexity": "complex",
  "estimatedEffort": 16,
  "startDate": "2026-03-20",
  "dueDate": "2026-03-27",
  "assignedToId": 3
}
```

#### PATCH /api/tasks/{id}/status
```json
{ "status": "in_progress" }
```

#### GET /api/tasks/weight-preview?priority=high&complexity=complex&effort=16
```json
{
  "data": {
    "calculatedWeight": 48.0,
    "effort": 16,
    "complexityMultiplier": 2.0,
    "priorityMultiplier": 1.5
  }
}
```

---

### CHANGE REQUESTS  `/api/change-requests`
| Method | Route          | Auth          | Description                          |
|--------|----------------|---------------|--------------------------------------|
| GET    | /              | Any           | Leaders see team's; members see own  |
| GET    | /my            | Any           | My submitted requests                |
| POST   | /              | Any           | Submit a change request              |
| PATCH  | /{id}/review   | Admin/Leader  | Approve or reject                    |

#### POST /api/change-requests
```json
{
  "taskId": 1,
  "requestType": "due_date_change",
  "reason": "Need more time due to unexpected complexity",
  "requestedValue": "2026-03-25"
}
```
> `requestType` options: `due_date_change` | `effort_increase` | `owner_change` | `status_change`

#### PATCH /api/change-requests/{id}/review
```json
{ "decision": "approved" }
```

---

### DASHBOARD  `/api/dashboard`
| Method | Route          | Auth          | Description                              |
|--------|----------------|---------------|------------------------------------------|
| GET    | /              | Any           | Auto-routes by role                      |
| GET    | /admin         | Admin         | Admin dashboard                          |
| GET    | /team-leader   | Admin/Leader  | Team leader dashboard (?weekStart=date)  |
| GET    | /member        | Any           | Member dashboard                         |

---

### SETTINGS  `/api/settings`
| Method | Route   | Auth  | Description               |
|--------|---------|-------|---------------------------|
| GET    | /       | Any   | Get system settings       |
| PUT    | /       | Admin | Update multipliers        |
| POST   | /reset  | Admin | Reset to defaults         |

#### PUT /api/settings
```json
{
  "complexitySimple": 1.0,
  "complexityMedium": 1.5,
  "complexityComplex": 2.0,
  "priorityLow": 1.0,
  "priorityMedium": 1.2,
  "priorityHigh": 1.5,
  "priorityCritical": 2.0,
  "workloadAvailableUpperLimit": 15,
  "workloadModerateUpperLimit": 25
}
```

---

## ⚖️ Weight Formula

```
Weight = EstimatedEffort × ComplexityMultiplier × PriorityMultiplier
```

| Complexity | Default Multiplier |
|------------|-------------------|
| simple     | ×1.0              |
| medium     | ×1.5              |
| complex    | ×2.0              |

| Priority | Default Multiplier |
|----------|--------------------|
| low      | ×1.0               |
| medium   | ×1.2               |
| high     | ×1.5               |
| critical | ×2.0               |

## 📊 Workload Status

| Status     | Weight Range |
|------------|--------------|
| Available  | 0 – 15       |
| Moderate   | 16 – 25      |
| Overloaded | 26+          |

---

## 🔒 Role Permissions Summary

| Feature              | Admin | Team Leader | Member |
|----------------------|-------|-------------|--------|
| Manage users         | ✅    | ❌          | ❌     |
| Manage teams         | ✅    | ❌          | ❌     |
| System settings      | ✅    | ❌          | ❌     |
| Create tasks         | ✅    | ✅          | ❌     |
| View all tasks       | ✅    | ✅          | own    |
| Update task status   | ✅    | ✅          | ✅     |
| Submit change req    | ✅    | ✅          | ✅     |
| Review change req    | ✅    | ✅          | ❌     |
| View workload        | ✅    | ✅ (team)   | own    |

---

## 🔗 Frontend Integration (React)

In your React `api.js`:
```js
const BASE = "https://localhost:5001/api";

// Auth
export const login = (dto) => axios.post(`${BASE}/auth/login`, dto);
export const register = (dto) => axios.post(`${BASE}/auth/register`, dto);
export const forgotPassword = (dto) => axios.post(`${BASE}/auth/forgot-password`, dto);
export const verifyCode = (dto) => axios.post(`${BASE}/auth/verify-code`, dto);
export const resetPassword = (dto) => axios.post(`${BASE}/auth/reset-password`, dto);

// Dashboard (auto-routes by JWT role)
export const getDashboard = () => axios.get(`${BASE}/dashboard`);

// Tasks
export const getTasks = (params) => axios.get(`${BASE}/tasks`, { params });
export const createTask = (dto) => axios.post(`${BASE}/tasks`, dto);
export const updateStatus = (id, status) =>
  axios.patch(`${BASE}/tasks/${id}/status`, { status });
export const acknowledgeTask = (id) =>
  axios.patch(`${BASE}/tasks/${id}/acknowledge`);
export const weightPreview = (priority, complexity, effort) =>
  axios.get(`${BASE}/tasks/weight-preview`, { params: { priority, complexity, effort } });

// Change Requests
export const getChangeRequests = () => axios.get(`${BASE}/change-requests`);
export const submitChangeRequest = (dto) =>
  axios.post(`${BASE}/change-requests`, dto);
export const reviewChangeRequest = (id, decision) =>
  axios.patch(`${BASE}/change-requests/${id}/review`, { decision });
```

Store your JWT in localStorage and attach via interceptor:
```js
axios.interceptors.request.use(config => {
  const token = localStorage.getItem("taskflow_token");
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});
```
