# Todo API - .NET Core 8

A modern, production-ready REST API for managing todo items built with .NET Core 8, Entity Framework Core, and SQL Server.

## Features

- ✅ Full CRUD operations for todo items
- ✅ Entity Framework Core with SQL Server
- ✅ Dependency Injection
- ✅ Comprehensive logging with Serilog
- ✅ Swagger/OpenAPI documentation
- ✅ CORS support
- ✅ Clean Architecture with Services layer
- ✅ Data Transfer Objects (DTOs)
- ✅ Proper HTTP status codes
- ✅ Error handling

## Prerequisites

- .NET 8 SDK or later
- SQL Server (LocalDB or full instance)
- Visual Studio Code or Visual Studio

## Getting Started

### 1. Clone and Navigate
```bash
cd TodoApi
```

### 2. Install Dependencies
```bash
dotnet restore
```

### 3. Configure Database
Update the connection string in `appsettings.json` if needed:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TodoApiDb;Trusted_Connection=true;"
}
```

### 4. Create Database and Run Migrations
```bash
dotnet ef database update
```

### 5. Build and Run
```bash
dotnet run
```

The API will be available at `https://localhost:7001` and `http://localhost:5000`

## API Endpoints

### Get All Todos
```
GET /api/todo
```

### Get Todo by ID
```
GET /api/todo/{id}
```

### Create Todo
```
POST /api/todo
Content-Type: application/json

{
  "title": "Learn .NET Core 8",
  "description": "Master the latest features",
  "dueDate": "2026-12-31",
  "priority": 2
}
```

### Update Todo
```
PUT /api/todo/{id}
Content-Type: application/json

{
  "title": "Updated Title",
  "isCompleted": true,
  "priority": 1
}
```

### Delete Todo
```
DELETE /api/todo/{id}
```

## Project Structure

```
TodoApi/
├── Controllers/        # API endpoints
├── Models/            # Domain models
├── DTOs/              # Data Transfer Objects
├── Data/              # Entity Framework DbContext
├── Services/          # Business logic
├── Program.cs         # Application entry point
├── appsettings.json   # Configuration
└── TodoApi.csproj     # Project file
```

## Technologies Used

- **.NET Core 8** - Latest framework
- **Entity Framework Core** - ORM for database access
- **SQL Server** - Database
- **Serilog** - Logging framework
- **Swagger/OpenAPI** - API documentation
- **Dependency Injection** - Built-in DI container

## Development

### View Swagger Documentation
Navigate to: `https://localhost:7001/swagger/ui/index.html`

### View Logs
Check the `logs/` directory for daily log files.

### Database Migrations

Add a new migration:
```bash
dotnet ef migrations add MigrationName
```

Update database:
```bash
dotnet ef database update
```

## Testing the API

### Using curl
```bash
# Get all todos
curl https://localhost:7001/api/todo

# Create a todo
curl -X POST https://localhost:7001/api/todo \
  -H "Content-Type: application/json" \
  -d '{"title":"New Todo","priority":1}'

# Get specific todo
curl https://localhost:7001/api/todo/1

# Update todo
curl -X PUT https://localhost:7001/api/todo/1 \
  -H "Content-Type: application/json" \
  -d '{"isCompleted":true}'

# Delete todo
curl -X DELETE https://localhost:7001/api/todo/1
```

### Using Swagger UI
1. Navigate to `https://localhost:7001/swagger`
2. Try out the endpoints directly from the browser

## Best Practices Implemented

- ✅ Clean code with meaningful names
- ✅ Separation of concerns (Controllers, Services, Models)
- ✅ DTOs for API contracts
- ✅ Dependency Injection for testability
- ✅ Proper HTTP status codes
- ✅ Comprehensive logging
- ✅ XML comments for documentation
- ✅ Async/await patterns
- ✅ CORS handling
- ✅ Connection string configuration

## Troubleshooting

### Database Connection Issues
- Ensure SQL Server LocalDB is installed
- Check connection string in `appsettings.json`
- Verify SQL Server is running

### Port Already in Use
Modify port in `launchSettings.json` if ports 5000/7001 are occupied

### Migration Errors
```bash
dotnet ef migrations remove  # Remove last migration
dotnet ef database drop     # Drop database
dotnet ef database update   # Recreate
```

## Future Enhancements

- Authentication & Authorization (JWT)
- Pagination and filtering
- Input validation with FluentValidation
- Unit tests
- API versioning
- Rate limiting
- Caching

## License

MIT License

## Contact

For questions or issues, please open an issue on GitHub.
