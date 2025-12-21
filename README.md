# Enterprise HR Portal

A comprehensive HR management system built with .NET 8 backend and Angular frontend.

## 🏗️ Architecture

### Backend (.NET 8)
- **Clean Architecture** with Domain, Application, Infrastructure, and API layers
- **ASP.NET Core Web API** with JWT authentication
- **Entity Framework Core** with SQL Server
- **MediatR** for CQRS pattern
- **AutoMapper** for object mapping
- **FluentValidation** for input validation
- **Serilog** for structured logging
- **Hangfire** for background jobs
- **ASP.NET Identity** for user management

### Frontend (Angular 17)
- **Standalone Components** architecture
- **PrimeNG** for UI components
- **ngx-charts** for data visualization
- **ngx-toastr** for notifications
- **Route Guards** for authorization
- **HTTP Interceptors** for auth and error handling

## 🚀 Features

### Core Modules
- **Authentication & Authorization** - JWT with refresh tokens, role-based access
- **Employee Management** - CRUD operations, profile pictures, bulk import
- **Leave Management** - Leave requests, approvals, balance tracking
- **Organization** - Departments, job titles, locations, shifts
- **Attendance** - Time tracking, overtime calculations
- **Timesheets** - Weekly/monthly timesheet management
- **Payroll** - Salary processing, deductions, reports
- **Performance** - Reviews, goals, feedback
- **Recruitment** - Job postings, applications, interviews
- **Documents** - File management, templates
- **Reports** - Comprehensive reporting system
- **Announcements** - Company-wide communications

### Security Features
- JWT authentication with refresh token rotation
- Role-based authorization (SuperAdmin, HR, Manager, Employee)
- Claim-based permissions
- Password policies and email verification
- Two-factor authentication support
- Audit logging for all operations

## 📋 Prerequisites

- **.NET 8 SDK** or later
- **Node.js 18+** and npm
- **SQL Server** (LocalDB for development)
- **Visual Studio 2022** or **VS Code** (recommended)

## 🛠️ Setup Instructions

### 1. Clone and Navigate
```bash
git clone <repository-url>
cd practice
```

### 2. Backend Setup

#### Install EF Core Tools
```bash
dotnet tool install --global dotnet-ef
```

#### Restore Packages
```bash
cd backend
dotnet restore
```

#### Configure Database
1. Update connection string in `appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=HRPortalDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

#### Create Database Migration
```bash
dotnet ef migrations add InitialCreate --project HRPortal.Infrastructure --startup-project HRPortal.Api
```

#### Update Database
```bash
dotnet ef database update --project HRPortal.Infrastructure --startup-project HRPortal.Api
```

#### Configure JWT Settings
Update `appsettings.json` with your JWT secret:
```json
{
  "Jwt": {
    "Key": "your-super-secret-key-here-minimum-32-characters",
    "Issuer": "HRPortal",
    "Audience": "HRPortal",
    "ExpiryMinutes": 60,
    "RefreshTokenExpiryDays": 7
  }
}
```

#### Configure SMTP (Optional)
For email functionality, update SMTP settings in `appsettings.json`:
```json
{
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SmtpUsername": "your-email@gmail.com",
    "SmtpPassword": "your-app-password",
    "FromEmail": "noreply@hrportal.com",
    "FromName": "HR Portal"
  }
}
```

### 3. Frontend Setup

#### Install Dependencies
```bash
cd frontend/hr-portal
npm install
```

#### Configure API Base URL
Update `src/environments/environment.ts`:
```typescript
export const environment = {
  production: false,
  apiUrl: 'https://localhost:7001/api'
};
```

### 4. Running the Application

#### Start Backend API
```bash
cd backend/HRPortal.Api
dotnet run
```
API will be available at: `https://localhost:7001`

#### Start Frontend
```bash
cd frontend/hr-portal
npm start
```
Frontend will be available at: `http://localhost:4200`

## 👥 Default Users

The system seeds the following default users:

| Role | Email | Password | Permissions |
|------|-------|----------|-------------|
| SuperAdmin | superadmin@hrportal.com | Admin@123 | Full system access |
| HR | hr@hrportal.com | Hr@123 | HR operations, employee management |
| Manager | manager@hrportal.com | Manager@123 | Team management, approvals |
| Employee | employee@hrportal.com | Employee@123 | Self-service operations |

## 🔧 API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/refresh` - Refresh token
- `POST /api/auth/revoke` - Revoke refresh token
- `POST /api/auth/register` - Register new user
- `POST /api/auth/change-password` - Change password
- `POST /api/auth/forgot-password` - Request password reset
- `POST /api/auth/reset-password` - Reset password

### Employees
- `GET /api/employees` - Get employees list
- `GET /api/employees/{id}` - Get employee by ID
- `POST /api/employees` - Create employee
- `PUT /api/employees/{id}` - Update employee
- `DELETE /api/employees/{id}` - Delete employee
- `POST /api/employees/{id}/photo` - Upload profile picture
- `POST /api/employees/bulk-import` - Bulk import from CSV

### Leave Management
- `GET /api/leave/requests` - Get leave requests
- `GET /api/leave/requests/{id}` - Get leave request by ID
- `POST /api/leave/requests` - Create leave request
- `PUT /api/leave/requests/{id}/approve` - Approve leave request
- `PUT /api/leave/requests/{id}/reject` - Reject leave request
- `GET /api/leave/balances` - Get leave balances
- `POST /api/leave/balances/recalculate` - Recalculate balances
- `GET /api/leave/types` - Get leave types

## 🧪 Testing

### Backend Tests
```bash
cd backend
dotnet test
```

### Frontend Tests
```bash
cd frontend/hr-portal
npm test
```

## 📊 Background Jobs

The system uses Hangfire for background processing:

- **Leave Accrual** - Monthly leave balance updates
- **Payroll Processing** - Automated salary calculations
- **Email Notifications** - Async email sending
- **Report Generation** - Large report processing
- **Data Cleanup** - Expired token cleanup

Access Hangfire Dashboard at: `https://localhost:7001/hangfire`

## 🔒 Security Considerations

- JWT tokens stored in memory (frontend)
- Refresh tokens in secure HTTP-only cookies
- Password hashing with ASP.NET Identity
- CORS configured for production
- Input validation with FluentValidation
- SQL injection protection with EF Core
- XSS protection with Angular sanitization

## 📝 Development Notes

### Adding New Features
1. Create domain entities in `HRPortal.Domain`
2. Add EF configurations in `HRPortal.Infrastructure`
3. Create DTOs in `HRPortal.Application/DTOs`
4. Implement CQRS handlers in `HRPortal.Application/Features`
5. Add API controllers in `HRPortal.Api/Controllers`
6. Create Angular services and components

### Database Migrations
```bash
# Add new migration
dotnet ef migrations add <MigrationName> --project HRPortal.Infrastructure --startup-project HRPortal.Api

# Update database
dotnet ef database update --project HRPortal.Infrastructure --startup-project HRPortal.Api

# Remove last migration
dotnet ef migrations remove --project HRPortal.Infrastructure --startup-project HRPortal.Api
```

## 🚀 Deployment

### Backend Deployment
1. Update `appsettings.Production.json` with production settings
2. Build for production: `dotnet publish -c Release`
3. Deploy to IIS, Azure App Service, or Docker

### Frontend Deployment
1. Build for production: `npm run build`
2. Deploy `dist/` folder to web server
3. Configure reverse proxy for API calls

## 📞 Support

For issues and questions:
- Check the logs in `logs/` directory
- Review Hangfire dashboard for background job status
- Use browser developer tools for frontend debugging
- Check SQL Server logs for database issues

## 📄 License

This project is licensed under the MIT License.
