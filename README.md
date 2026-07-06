# Smart Job Tracker — Deliverable II
### 420-940-VA System Development | Iman Mohammad

---

## What's New in Deliverable II

| Feature | Details |
|---|---|
| **SQL Server Database** | All data saved to `JobTrackerDb` via ADO.NET (no more data loss on close) |
| **Full CRUD — Applications** | Add, Edit (Update), Delete, Search/Filter |
| **Full CRUD — Interviews** | New `InterviewForm` with Add, Search by ID, Update, Delete |
| **Real-time Search & Filter** | Dashboard filters as you type + Status dropdown |
| **Status Summary Cards** | Live counts for Applied / Interview / Offer / Rejected |
| **Auto DB Init** | Database and tables created automatically on first run |

---

## Project Structure

```
SmartJobTracker.sln
SmartJobTracker/
├── Program.cs
├── App.config                    ← connection string here
├── Models/
│   ├── User.cs
│   ├── JobApplication.cs
│   └── Interview.cs              (NEW)
├── Data/
│   └── DatabaseHelper.cs         (NEW — all ADO.NET / SQL)
└── Forms/
    ├── LoginForm.cs              (updated → SQL Server)
    ├── DashboardForm.cs          (updated → search, filter, SQL grid)
    ├── AddApplicationForm.cs     (updated → Add + Edit mode)
    └── InterviewForm.cs          (NEW — full CRUD)
```

---

## Setup Instructions

### Prerequisites
- Visual Studio 2022 (Community or higher)
- .NET Framework 4.7.2
- **SQL Server Express** OR **SQL Server LocalDB**
  - Installed via: Visual Studio Installer → Individual Components → "SQL Server Express LocalDB"

### Steps

1. **Open** `SmartJobTracker.sln` in Visual Studio
2. **Build** → Build Solution (Ctrl+Shift+B)
3. **Run** (F5)
   - The app will automatically create `JobTrackerDb` and all tables on first launch
   - If auto-init fails, run `JobTrackerDb_Setup.sql` manually in SSMS

### Connection String
Edit `App.config` if your SQL Server instance is not LocalDB:

```xml
<!-- LocalDB (default — no install needed beyond VS) -->
<add name="JobTrackerDb"
     connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=JobTrackerDb;Integrated Security=True;" />

<!-- SQL Server Express -->
<add name="JobTrackerDb"
     connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=JobTrackerDb;Integrated Security=True;" />
```

---

## How to Use

### Register & Login
1. Launch the app → click **Create a New Account**
2. Enter Full Name, Email, Password → **Create Account**
3. Log in with your email and password

### Applications (Dashboard)
- **Add** → opens AddApplicationForm → fill fields → **Save Application**
- * Edit** → select a row → click Edit → modify → **Update Application**
- ** Delete** → select a row → click Delete → confirm
- **Search bar** → type any keyword → grid filters in real time
- **Status filter** → pick Applied / Interview / Offer / Rejected / All

### Interviews (Interview Scheduler)
- **Select an application row** on Dashboard → click **Interview**
- **Add Interview** → select app from combo, pick date/time/type → **Add Interview**
- **Search by ID** → type Interview ID → **Search by ID** → fields populate
- **Update** → search first, modify fields, enter same ID → **Update**
- **Delete** → enter Interview ID → **Delete** → confirm

---

## Database Tables

| Table | Key Fields |
|---|---|
| `Users` | UserId (PK), FullName, Email, PasswordHash |
| `Applications` | ApplicationId (PK), CompanyName, JobTitle, DateApplied, Status, Notes, UserId (FK) |
| `Interviews` | InterviewId (PK), ApplicationId (FK), InterviewDate, InterviewType, Notes |

Relationships:  `Users` 1──< `Applications` 1──< `Interviews`
