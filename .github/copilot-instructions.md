# Project Guidelines

## Project Overview

The GitHub Codespaces ❤️ .NET project demonstrates a modern web application architecture using .NET. It consists of:

1. **BackEnd API** - A weather data API built with ASP.NET Core that provides weather forecast information
2. **FrontEnd** - A Blazor Server web application that consumes the BackEnd API and displays weather data
3. **Scalar Integration** - Interactive API documentation using Microsoft's Scalar

The application showcases best practices for building and connecting microservices, API documentation, and creating responsive web UIs with .NET technologies.

## Technology Stack

### Backend
- **.NET 9.0** - Latest .NET runtime and SDK
- **ASP.NET Core** - Web framework for building APIs
- **OpenAPI/Swagger** - API documentation and specification
- **Scalar** - Interactive API documentation and testing

### Frontend
- **Blazor Server** - Server-side .NET web framework
- **Bootstrap** - CSS framework for responsive design
- **HttpClient** - For API communication

### Development Tools
- **GitHub Codespaces** - Cloud development environment
- **Visual Studio Code** - Editor with debugging capabilities
- **Docker** - Containerization platform
- **GitHub CLI** - Command-line tool for GitHub

## Code Style Guidelines

### General
- Use consistent indentation (4 spaces)
- Follow standard C# naming conventions:
  - PascalCase for classes, methods, properties
  - camelCase for local variables and parameters
  - _camelCase for private fields
- Keep methods small and focused on a single responsibility
- Avoid overly complex logic in a single method

### C# Specific
- Use `var` when the type is obvious from the right side of the assignment
- Prefer immutable types and properties where possible
- Use modern C# features (pattern matching, nullable reference types, etc.)
- Use async/await for asynchronous operations
- Include XML documentation comments for public APIs

### Blazor Components
- Use descriptive component names
- Separate concerns between UI and logic
- Prefer code-behind patterns for complex component logic
- Keep components small and reusable

## Key Patterns

### Dependency Injection
The application uses ASP.NET Core's built-in dependency injection container:
- Register services in `Program.cs`
- Avoid service locator pattern
- Prefer constructor injection

### Configuration
- Use `appsettings.json` for application configuration
- Access configuration via `IConfiguration` or strongly-typed settings
- Use environment-specific settings with `appsettings.{Environment}.json`

### API Communication
- Use typed HttpClient pattern for service-to-service communication
- Handle transient failures gracefully
- Implement proper error handling

### Responsive Design
- Use Bootstrap grid system for responsive layouts
- Design mobile-first
- Ensure accessibility compliance

## Testing

### Unit Testing
- Write unit tests for business logic and service classes
- Use xUnit as the testing framework
- Follow AAA pattern (Arrange, Act, Assert)
- Mock dependencies using Moq or NSubstitute

### Integration Testing
- Test API endpoints with HttpClient
- Use TestServer for in-memory integration tests
- Validate response status codes and content

### UI Testing
- Test Blazor components with bUnit
- Validate component rendering and interactivity
- Test user workflows end-to-end

### GitHub Actions
- Ensure CI pipeline validates all PRs
- Include both build and test steps
- Maintain code coverage metrics

## Deployment

### Containerization
- Use Docker for containerized deployments
- Follow multi-stage build patterns for optimized images
- Keep container images small and secure

### Cloud Hosting
- Deploy to Azure App Service or Azure Container Apps
- Use infrastructure as code for environment setup
- Implement proper logging and monitoring