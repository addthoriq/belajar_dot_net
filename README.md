# TodoAPI (.NET 9 Web API)

Simple REST API for managing todo items.

## Structure Folder
```
TodoAPI/
├── Controllers/         # API endpoints
│   └── TodoController.cs
├── Models/              # Data models
│   └── TodoItem.cs
├── Services/            # Business logic
│   └── TodoService.cs
├── Interfaces/          # Service interfaces
│   └── ITodoService.cs
├── Program.cs           # Entry point
├── TodoAPI.csproj       # Project file
├── appsettings.json     # Config file
├── README.md            # Dokumentasi awal
```

## Features
- GET /api/todo — list all items
- POST /api/todo — add new item
- Swagger UI for documentation

## Getting Started
```bash
dotnet restore
dotnet run
