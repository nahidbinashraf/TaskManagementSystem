# TaskManagementSystem

A mini-task & team management system built with .NET Core Web API, supporting user roles, task workflow, and role-based authorization. This system allows managers to assign tasks, employees to update status, and admins to manage users/teams.

## Technology Stack

- .NET 8 Web API
- Entity Framework Core
- SQL Server
- MediatR (CQRS)
- FluentValidation
- Serilog (logging)
- JWT authentication
- Swagger

## Prerequisites
- .NET 8 SDK
- SQL Server (local or remote)
- Visual Studio 2022 / VS Code

## Setup Instructions

Clone the repository
- git clone <repository-url>

Update connection string
- In appsettings.json, configure your SQL Server connection (ConnectionStrings)
`` "ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=TaskTeamDb;Trusted_Connection=True;"
} ``

Update JWT settings

- In appsettings.json, set a strong key:

`` "Jwt": {
  "Key": "YourSuperSecretKeyHere",
  "Issuer": "TaskTeamAPI",
  "Audience": "TaskTeamAPIUsers"
} ``

## Run EF Core migrations Or Generate DB Script and maintian release version when in production

## Authenticate

Use /api/auth/login with seeded credentials to get a JWT token:

- Admin: admin@demo.com / Admin123!
- Manager: manager@demo.com / Manager123!
- Employee: employee@demo.com / Employee123!
