# AI Content Generation with Gemini

This project now integrates Google Gemini AI to automatically generate educational content (semesters, modules, and chapters).

## API Endpoints

### 1. Generate Semesters (Preview Only)
**GET** `/api/AIGenerator/generate-semesters?filiereName={name}&numberOfSemesters={count}`

Generates semester structure with modules using AI, returns JSON preview without saving to database.

**Example:**
```
GET /api/AIGenerator/generate-semesters?filiereName=Computer Science&numberOfSemesters=4
```

**Response:**
```json
{
  "success": true,
  "message": "Successfully generated 4 semesters",
  "semesters": [
    {
      "name": "Semester 1",
      "modules": [
        {"name": "Introduction to Programming", "coiff": 3.0},
     {"name": "Mathematics I", "coiff": 3.0}
      ]
    }
  ]
}
```

### 2. Create Semesters (Save to Database)
**POST** `/api/AIGenerator/create-semesters`

Generates semesters and saves them to the database.

**Request Body:**
```json
{
  "filiereId": 1,
  "numberOfSemesters": 4
}
```

**Response:**
```json
{
  "success": true,
  "message": "Successfully created 4 semesters with modules",
  "semestreIds": [1, 2, 3, 4]
}
```

### 3. Generate Chapters (Preview Only)
**GET** `/api/AIGenerator/generate-chapters?moduleName={name}&numberOfChapters={count}`

Generates chapter content using AI, returns JSON preview without saving to database.

**Example:**
```
GET /api/AIGenerator/generate-chapters?moduleName=Introduction to Programming&numberOfChapters=5
```

**Response:**
```json
{
  "success": true,
  "message": "Successfully generated 5 chapters",
  "chapters": [
    {
      "title": "Variables and Data Types",
      "content": "Detailed content about variables...",
      "duree": 4.0
    }
  ]
}
```

### 4. Create Chapters (Save to Database)
**POST** `/api/AIGenerator/create-chapters`

Generates chapters and saves them to the database.

**Request Body:**
```json
{
  "moduleId": 1,
  "numberOfChapters": 5
}
```

**Response:**
```json
{
  "success": true,
  "message": "Successfully created 5 chapters",
  "chapterIds": [1, 2, 3, 4, 5]
}
```

## Usage Workflow

1. **Create a Filiere** (Academic Program) first using your existing API
2. **Generate Semesters** with modules for that filiere:
   ```
   POST /api/AIGenerator/create-semesters
   {
 "filiereId": 1,
     "numberOfSemesters": 4
   }
 ```
3. **Generate Chapters** for specific modules:
   ```
   POST /api/AIGenerator/create-chapters
   {
     "moduleId": 1,
     "numberOfChapters": 8
   }
   ```

## Configuration

Your Gemini API key is configured in `appsettings.json`:

```json
{
  "LLMApi:ApiKey": "YOUR_API_KEY_HERE"
}
```

## Features

- ? AI-powered semester generation with relevant modules
- ? Automatic module creation with appropriate coefficients
- ? Detailed chapter generation with educational content
- ? Customizable number of semesters and chapters
- ? Context-aware content generation based on program/module names
- ? Preview mode (generate without saving)
- ? Database integration (create and save)

## Example Use Cases

### Generate a Full Computer Science Program
```bash
# 1. Create semesters
curl -X POST "http://localhost:5140/api/AIGenerator/create-semesters" \
  -H "Content-Type: application/json" \
  -d '{"filiereId": 1, "numberOfSemesters": 6}'

# 2. Generate chapters for a specific module
curl -X POST "http://localhost:5140/api/AIGenerator/create-chapters" \
  -H "Content-Type: application/json" \
  -d '{"moduleId": 1, "numberOfChapters": 10}'
```

### Preview Before Creating
```bash
# Preview semesters
curl "http://localhost:5140/api/AIGenerator/generate-semesters?filiereName=Data Science&numberOfSemesters=4"

# Preview chapters
curl "http://localhost:5140/api/AIGenerator/generate-chapters?moduleName=Machine Learning&numberOfChapters=8"
```

## Notes

- The AI generates contextually relevant content based on the program/module names
- Module coefficients are automatically assigned (1.0 to 4.0) based on importance
- Chapter duration is set between 2 and 8 hours
- All content is generated in an educational, academic style
- The system handles JSON parsing and error recovery automatically
