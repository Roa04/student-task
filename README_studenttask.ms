# 🎓 Student Task Management System

A web-based application for managing students and their assigned tasks, built with **ASP.NET Core 6.0 MVC**.

---

## ✨ Features

### 🔐 Authentication & Authorization
- Student login with ID and password
- Session-based authentication
- Role-based access control (Admin vs Regular Student)
- Password change functionality

### 🛠️ Admin Functions
- View all students and their assigned tasks
- View all tasks in the system
- Add, update, and delete students
- Search students by name

### 👤 Student Functions
- View personal profile and assigned task
- Update personal information
- Change password

---

## 🧰 Technology Stack

| Layer | Technology |
|-------|------------|
| Framework | ASP.NET Core 6.0 MVC |
| Database | SQL Server (LocalDB) |
| ORM | Entity Framework Core 6.0 |
| Frontend | Razor Views, Bootstrap, HTML/CSS |
| Session | Memory Cache & ASP.NET Core Session |

---

## ⚙️ Prerequisites

- [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- [SQL Server LocalDB](https://docs.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb) (included with Visual Studio)
- Visual Studio 2022+ or VS Code

---

## 🚀 Getting Started

### 1. Clone the repository
```bash
git clone <repository-url>
cd Stusdent-task22
```

### 2. Restore dependencies
```bash
dotnet restore
```

### 3. Configure the database connection
Edit `appsettings.json` if needed:
```json
{
  "ConnectionStrings": {
    "Student_TaskContext": "Server=(localdb)\\mssqllocaldb;Database=YourDatabaseName;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

### 4. Apply migrations
```bash
dotnet ef database update
```

### 5. Run the application
```bash
dotnet run
```

### 6. Open in browser
Navigate to `http://localhost:5159`

---

## 🔑 Default Login Credentials

> **Note:** These credentials are seeded in the database by default.

| Role    | Student ID | Password |
|---------|-----------|----------|
| Admin   | 7         | 123      |
| Student | 8         | 123      |
| Student | 9         | 123      |
| Student | 10        | 123      |

---

## 📁 Project Structure

```
Stusdent-task22/
├── Controllers/
│   ├── HomeController.cs           # Home page & error handling
│   └── Student_TaskController.cs   # Main application logic
├── Models/
│   ├── Student.cs                  # Student entity
│   ├── Task.cs                     # Task entity
│   ├── Student_TaskContext.cs      # EF Core database context
│   └── ErrorViewModel.cs           # Error view model
├── Views/
│   ├── Home/                       # Home views
│   ├── Student_Task/               # Main application views
│   └── Shared/                     # Layout & partial views
├── appsettings.json                # App configuration
├── appsettings.Development.json    # Development-specific config
└── Program.cs                      # Application entry point
```

---

## 🗄️ Database Schema

### Students Table
| Column | Type | Description |
|--------|------|-------------|
| `StudentId` | PK | Auto-generated |
| `Name` | string | Student name (required) |
| `Password` | string | Login password |
| `IsAdmin` | bool | Admin role flag |
| `TaskId` | FK | Reference to assigned task |

### Tasks Table
| Column | Type | Description |
|--------|------|-------------|
| `TaskId` | PK | Auto-generated |
| `Title` | string | Task title (required) |
| `Description` | string | Task description |

> **Relationship:** One Task → Many Students (One-to-Many)

---

## 🔗 API Endpoints

| Action | Method | Description | Access |
|--------|--------|-------------|--------|
| `/Student_Task/Login` | GET / POST | User login | Public |
| `/Student_Task/Logout` | GET | User logout | Authenticated |
| `/Student_Task/ChangePassword` | GET / POST | Change password | Authenticated |
| `/Student_Task/ShowAllStudent` | GET | View all students | Admin only |
| `/Student_Task/ShowStudent/{id}` | GET | View student details | Authenticated |
| `/Student_Task/AddStudent` | GET / POST | Add new student | Admin only |
| `/Student_Task/UpdateStudent/{id}` | GET / POST | Update student | Authenticated |
| `/Student_Task/DeleteStudent/{id}` | GET | Delete confirmation | Admin only |
| `/Student_Task/SearchStudent` | GET / POST | Search students | Admin only |
| `/Student_Task/ShowAllTask` | GET | View all tasks | Admin only |

---

## 🔍 How It Works

### Login Flow
1. User enters Student ID and password
2. Credentials are validated against the database
3. Session stores the User ID and admin status
4. User is redirected to their personalized dashboard

### Session Management
- Session stores `St` (Student ID) and `IsAdmin` flag
- Session is cleared on logout
- Timeout is configured via ASP.NET Core session options

### Security
- Role-based view access control
- Password change requires re-authentication
- Anti-forgery tokens on delete operations
- Session validation on all protected actions

---

## 🛠️ Troubleshooting

### Database Connection Issues
- Ensure SQL Server LocalDB is installed
- Run `sqllocaldb info` to verify available instances
- Update the connection string if using a different SQL Server instance

### Migration Errors
```bash
# Remove existing migrations if needed
dotnet ef migrations remove

# Add a fresh migration
dotnet ef migrations add InitialCreate

# Apply the migration
dotnet ef database update
```

### Session Not Working
Make sure `Program.cs` includes:
```csharp
builder.Services.AddMemoryCache();
builder.Services.AddSession();
// ...
app.UseSession();
```

---

## 🚧 Future Enhancements

- [ ] Task creation and modification for admins
- [ ] Task completion tracking
- [ ] Email notifications
- [ ] PDF/Excel report export
- [ ] Pagination for student and task lists
- [ ] REST API for mobile apps
- [ ] Profile picture upload
- [ ] Secure password hashing (e.g., BCrypt)
- [ ] Activity and audit logging

---

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
   ```bash
   git checkout -b feature/your-feature-name
   ```
3. Commit your changes
   ```bash
   git commit -m "Add: your feature description"
   ```
4. Push to your branch
   ```bash
   git push origin feature/your-feature-name
   ```
5. Open a Pull Request

---

## 📄 License

This project is intended for **educational purposes**.

---

> Built with ❤️ using **ASP.NET Core 6.0 MVC**
