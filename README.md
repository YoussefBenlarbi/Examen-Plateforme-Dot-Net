# ISGASOIR AI Platform

An AI-powered educational content management platform for academic institutions.

## Overview

ISGASOIR is a web application that helps educational institutions manage academic programs, semesters, modules, and chapters. It uses Google Gemini AI to automatically generate educational content.

## Features

- **Academic Program Management** - Create and manage academic programs (Filieres)
- **Semester Organization** - Organize semesters and modules
- **AI Content Generation** - Automatically generate semesters, modules, and chapters using AI
- **Student Management** - Manage student records
- **RESTful API** - Complete API for all entities with Swagger documentation

## Technologies

### Backend
- ASP.NET Core 8.0
- Entity Framework Core 8
- SQL Server
- Google Gemini AI API

### Frontend
- Razor Pages
- Bootstrap 5
- JavaScript

## Prerequisites

- .NET 8.0 SDK or higher
- SQL Server Express or SQL Server
- Google Gemini API Key (free at https://makersuite.google.com/app/apikey)

## Installation

1. **Clone the repository**
```bash
git clone https://github.com/YoussefBenlarbi/Examen-Plateforme-Dot-Net
cd dotnet_project
```

2. **Configure the database**

Update `appsettings.json` with your SQL Server connection string:

```json
{
  "ConnectionStrings": {
    "mycon": "Server=localhost\\SQLEXPRESS;Database=isgasoir;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

3. **Configure Google Gemini API Key**

Add your API key to `appsettings.json`:

```json
{
  "LLMApi:ApiKey": "YOUR_GOOGLE_GEMINI_API_KEY"
}
```

4. **Apply database migrations**
```bash
dotnet ef database update
```

5. **Run the application**
```bash
dotnet run
```

6. **Open in browser**
```
http://localhost:5140
```

## Usage

### Basic Workflow

1. **Create a Program** - Navigate to Programs and create a new academic program
2. **Generate Semesters** - Use the AI Generator to create semesters with modules
3. **Generate Chapters** - Use the AI Generator to create detailed chapters for modules
4. **View Program Details** - See the complete hierarchical structure with statistics
5. **Manage Content** - Edit or delete modules, chapters, and students as needed

## Project Structure

```
dotnet_project/
├── Controllers/         # API Controllers
├── Pages/              # Razor Pages
├── Services/           # Business Logic
├── Models/             # Data Models
├── Migrations/         # EF Core Migrations
├── wwwroot/            # Static Files
└── appsettings.json    # Configuration
```

## API Endpoints

### AI Generator
- `POST /api/AIGenerator/create-semesters` - Generate semesters with AI
- `POST /api/AIGenerator/create-chapters` - Generate chapters with AI

### Chapitres
- `GET /api/Chapitres` - Get all chapters
- `GET /api/Chapitres/{id}` - Get chapter by ID
- `POST /api/Chapitres/{moduleId}` - Create chapter
- `PUT /api/Chapitres/{id}` - Update chapter
- `DELETE /api/Chapitres/{id}` - Delete chapter

### Modules
- `GET /api/Modules` - Get all modules
- `GET /api/Modules/{id}` - Get module by ID
- `GET /search?name={name}` - Search modules

### API Documentation
Access Swagger UI at: `http://localhost:5140/swagger`

## Configuration

### Database Connection
Update the connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "mycon": "Server=YOUR_SERVER;Database=isgasoir;Trusted_Connection=True"
  }
}
```

### API Key
Add your Google Gemini API key:
```json
{
  "LLMApi:ApiKey": "YOUR_API_KEY_HERE"
}
```

**Important**: Never commit your API key to version control.

## License

MIT License - See LICENSE file for details

## Author

Benlarbi Youssef