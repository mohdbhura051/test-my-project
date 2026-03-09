# Todo API - .NET Core 8 Development Guide

## Project Overview
A production-ready REST API for managing todo items built with .NET Core 8, Entity Framework Core, and SQL Server.

## Setup Checklist

- [x] Verify copilot-instructions.md exists
- [x] Clarify Project Requirements - .NET Core 8 REST API with EF Core
- [x] Scaffold the Project - Complete folder structure created
- [x] Customize the Project - All models, services, controllers implemented
- [ ] Install Required Extensions - No extensions required for .NET development
- [ ] Compile the Project - Build and verify no errors
- [ ] Create and Run Task - Create run/build tasks in tasks.json
- [ ] Launch the Project - Start the development server
- [ ] Ensure Documentation is Complete - README.md updated

## Key Files

- `Program.cs` - Application entry point with DI setup
- `Models/TodoItem.cs` - Domain model for todo items
- `DTOs/` - Data Transfer Objects for API contracts
- `Services/TodoService.cs` - Business logic layer
- `Controllers/TodoController.cs` - API endpoints
- `Data/AppDbContext.cs` - Entity Framework DbContext
- `appsettings.json` - Configuration

## Development Commands

Build:
```bash
dotnet build
```

Run:
```bash
dotnet run
```

Database migrations:
```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

## Architecture

- **Controllers**: Handle HTTP requests/responses
- **Services**: Contain business logic
- **Models**: Domain entities
- **DTOs**: API request/response contracts
- **Data**: EF Core DbContext and configurations

## API Endpoints

- `GET /api/todo` - Get all todos
- `GET /api/todo/{id}` - Get specific todo
- `POST /api/todo` - Create new todo
- `PUT /api/todo/{id}` - Update todo
- `DELETE /api/todo/{id}` - Delete todo

Swagger UI available at: `https://localhost:7001/swagger`
