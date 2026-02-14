# Student Management System

A comprehensive web-based Student Information System (SIS) built with ASP.NET Core, Entity Framework Core, and modern front-end technologies.

## Features

- **Student Management**: Create, read, update, and delete student records
- **Academic Records**: Track student grades, subjects, and terms
- **User Authentication**: Secure login and registration system
- **Role-Based Access Control**: Manage permissions and roles
- **Dashboard**: Overview of system statistics and activities
- **Document Management**: Upload and manage student documents
- **Audit Logging**: Track system changes and user activities

## Technology Stack

### Backend
- **ASP.NET Core 9.0**: Web application framework
- **Entity Framework Core**: ORM for database operations
- **SQL Server**: Database management system
- **C#**: Primary programming language

### Frontend
- **Tailwind CSS**: Utility-first CSS framework
- **TypeScript**: Type-safe JavaScript
- **Razor Views**: Server-side rendering

## Project Structure

```
StudentManagementSystem/
├── Controllers/          # MVC Controllers
├── Data/                # Database context and entities
├── Database/            # SQL migration scripts
├── Models/              # View models
├── Services/            # Business logic services
├── Views/               # Razor views
├── wwwroot/             # Static files (CSS, JS)
└── styles/              # Source styles
```

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server)
- [Node.js](https://nodejs.org/) (for front-end tooling)

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd StudentManagementSystem
```

### 2. Database Setup

Run the database setup scripts in order:

```bash
# Execute the SQL scripts in the Database folder
sqlcmd -S localhost -d master -i Database/setup-database.sql
sqlcmd -S localhost -d StudentManagementDB -i Database/migration-add-grade-section.sql
sqlcmd -S localhost -d StudentManagementDB -i Database/seed-grade-data.sql
```

### 3. Update Connection String

Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=StudentManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 4. Install Dependencies

```bash
# Restore .NET packages
dotnet restore

# Install Node.js packages
npm install
```

### 5. Build and Run

```bash
# Build the project
dotnet build

# Run the application
dotnet run
```

The application will be available at `https://localhost:5001` or `http://localhost:5000`.

## Configuration

### Application Settings

Configure the application in `appsettings.json`:
- Database connection strings
- Logging levels
- Application-specific settings

### Development Settings

For development-specific settings, use `appsettings.Development.json`.

## Database Entities

- **User**: System users with authentication
- **Student**: Student information and profiles
- **Subject**: Academic subjects
- **Term**: Academic terms/semesters
- **AcademicRecord**: Student grades and performance
- **StudentDocument**: Document attachments
- **Role**: User roles
- **Permission**: System permissions
- **RolePermission**: Role-permission mappings
- **AuditLog**: System audit trail

## Development

### Running in Development Mode

```bash
dotnet watch run
```

### Building CSS (Tailwind)

```bash
npm run build:css
```

### TypeScript Compilation

```bash
npm run build:ts
```

## Authentication

The system includes a built-in authentication system with:
- User registration
- Secure login
- Password hashing
- Session management
- Access control

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is created as an academic assignment for CUS Year III.

## Contact

T.NAN Sokchea - CUS Year III

## Acknowledgments

- ASP.NET Core Documentation
- Entity Framework Core Documentation
- Tailwind CSS Documentation
