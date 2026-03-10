# User Management API

A robust ASP.NET Core Web API for managing user records, developed for TechHive Solutions' HR and IT departments.

## Project Overview

This API provides CRUD operations for user management with enterprise-grade features including:
- **Request Logging** - Comprehensive audit logging of all HTTP requests and responses
- **Error Handling** - Consistent JSON error responses across all endpoints
- **Token-based Authentication** - API key validation for secure access

## Technology Stack

- **.NET 9.0** - ASP.NET Core Web API
- **C# 13** - Primary programming language
- **In-Memory Storage** - For demonstration purposes (easily extensible to database)

## Project Structure

```
UserManagementAPI/
├── Program.cs                          # Application entry point & middleware pipeline
├── appsettings.json                    # Configuration settings
├── Models/
│   └── User.cs                         # User entity model
├── Services/
│   ├── IUserService.cs                 # User service interface
│   └── UserService.cs                  # In-memory user service implementation
├── Middleware/
│   ├── ErrorHandlingMiddleware.cs      # Global exception handling
│   ├── AuthenticationMiddleware.cs     # API key validation
│   └── RequestLoggingMiddleware.cs     # Request/response logging
└── Controllers/
    └── UsersController.cs              # CRUD API endpoints
```

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/health` | Health check endpoint (no authentication required) |
| GET | `/api/users` | Retrieve all users |
| GET | `/api/users/{id}` | Retrieve a specific user by ID |
| POST | `/api/users` | Create a new user |
| PUT | `/api/users/{id}` | Update an existing user |
| DELETE | `/api/users/{id}` | Delete a user |

## Authentication

All API endpoints (except `/health` and `/openapi`) require authentication using an API key.

**Header:** `X-API-Key: techhive-secret-api-key-2024`

## Getting Started

### Prerequisites
- .NET 9.0 SDK or later

### Running the API

```bash
dotnet run --urls="http://localhost:5000"
```

### Example Requests

#### Health Check
```bash
curl http://localhost:5000/health
```

#### Get All Users
```bash
curl -H "X-API-Key: techhive-secret-api-key-2024" http://localhost:5000/api/users
```

#### Get User by ID
```bash
curl -H "X-API-Key: techhive-secret-api-key-2024" http://localhost:5000/api/users/00000000-0000-0000-0000-000000000001
```

#### Create User
```bash
curl -X POST \
  -H "X-API-Key: techhive-secret-api-key-2024" \
  -H "Content-Type: application/json" \
  -d '{"firstName": "John", "lastName": "Doe", "email": "john@example.com", "department": "IT"}' \
  http://localhost:5000/api/users
```

#### Update User
```bash
curl -X PUT \
  -H "X-API-Key: techhive-secret-api-key-2024" \
  -H "Content-Type: application/json" \
  -d '{"firstName": "John", "lastName": "Doe", "email": "john.updated@example.com", "department": "Engineering"}' \
  http://localhost:5000/api/users/00000000-0000-0000-0000-000000000001
```

#### Delete User
```bash
curl -X DELETE \
  -H "X-API-Key: techhive-secret-api-key-2024" \
  http://localhost:5000/api/users/00000000-0000-0000-0000-000000000001
```

## Middleware Pipeline

The middleware is configured in the following order for optimal performance and security:

1. **Error Handling Middleware** - Catches all unhandled exceptions
2. **Authentication Middleware** - Validates API tokens
3. **Request Logging Middleware** - Logs requests and responses

## User Model

```json
{
  "id": "guid",
  "firstName": "string",
  "lastName": "string",
  "email": "string",
  "department": "string",
  "createdAt": "datetime",
  "updatedAt": "datetime?"
}
```

## Error Responses

All errors are returned in a consistent JSON format:

```json
{
  "error": "Error Type",
  "message": "Detailed error message",
  "timestamp": "2026-03-10T12:00:00Z"
}
```

## Sample Data

The API is initialized with three sample users:
- John Doe (IT Department)
- Jane Smith (HR Department)
- Bob Johnson (Finance Department)

---

## Copilot Contribution Documentation

This project was developed with assistance from Microsoft Copilot. Below is a summary of how Copilot contributed to code generation and enhancement:

### 1. Project Scaffolding
- **Copilot Assistance**: Generated the initial ASP.NET Core Web API project structure and boilerplate code in `Program.cs`
- **Enhancement**: Added proper service registration, middleware configuration, and logging setup

### 2. CRUD Endpoints Generation
- **Copilot Assistance**: Generated the complete `UsersController` with all CRUD operations
- **Enhancement**: Added comprehensive XML documentation, input validation, and proper HTTP status codes
- **Prompts Used**: "Generate CRUD endpoints for managing users with GET, POST, PUT, DELETE operations"

### 3. Middleware Implementation

#### Error Handling Middleware
- **Copilot Assistance**: Generated middleware to catch unhandled exceptions and return consistent JSON error responses
- **Enhancement**: Added support for different exception types with appropriate HTTP status codes
- **Prompts Used**: "Generate middleware to handle errors in ASP.NET Core API"

#### Authentication Middleware
- **Copilot Assistance**: Generated token validation middleware with API key support
- **Enhancement**: Added configuration-based API key, path exclusions for health/OpenAPI endpoints
- **Prompts Used**: "Generate middleware to validate API tokens in ASP.NET Core"

#### Request Logging Middleware
- **Copilot Assistance**: Generated middleware to log HTTP requests and responses
- **Enhancement**: Added request duration tracking and remote IP logging
- **Prompts Used**: "Generate middleware to log HTTP requests and responses in ASP.NET Core"

### 4. Middleware Pipeline Configuration
- **Copilot Assistance**: Ensured correct ordering of middleware components
- **Enhancement**: Added comments explaining the importance of middleware order

### 5. Code Improvements
- Added comprehensive XML documentation comments
- Implemented thread-safe in-memory storage with lock objects
- Added proper validation for required fields
- Implemented consistent error response format

---

## License

This project is developed for educational purposes as part of the TechHive Solutions coding activity.