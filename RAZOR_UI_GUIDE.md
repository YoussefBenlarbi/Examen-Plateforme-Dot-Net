# ISGASOIR AI Platform - Razor Pages UI Guide

## ?? What's New

Your application now includes a full **Razor Pages UI** with a beautiful, modern interface powered by Bootstrap 5!

## ?? Features

### 1. **Home Page** (`/`)
- Modern dashboard with gradient background
- Quick navigation cards to all features
- Step-by-step guide on how to use the platform
- Quick stats and features overview

### 2. **Programs Management** (`/Filieres`)
- Create new academic programs (Filieres)
- View all existing programs
- Simple form with name and description
- Visual list of all programs with their details

### 3. **Semesters Browser** (`/Semesters`)
- Browse all semesters hierarchically
- Expandable accordion interface for modules
- View all chapters within each module
- See chapter content, duration, and details
- Badge indicators for counts and coefficients

### 4. **AI Generator** (`/AIGenerator`)
- **Generate Semesters**: Select a program and number of semesters
- **Generate Chapters**: Select a module and number of chapters
- Real-time loading indicators
- Success/error messages
- Automatic page refresh after semester creation

## ?? How to Use

### Step 1: Run the Application
```bash
dotnet run --project isgasoir.csproj
```

### Step 2: Open in Browser
Navigate to: `http://localhost:5140` (or the port shown in console)

### Step 3: Create Your First Program
1. Go to **Programs** page
2. Fill in:
   - **Program Name**: e.g., "Computer Science"
   - **Description**: e.g., "Bachelor's degree in computer science"
3. Click **Create Program**

### Step 4: Generate Semesters with AI
1. Go to **AI Generator** page
2. In the "Generate Semesters" section:
   - Select your program from dropdown
   - Choose number of semesters (1-8)
   - Click **Generate Semesters**
3. Wait for AI to generate (usually 5-10 seconds)
4. Page will refresh automatically

### Step 5: Generate Chapters with AI
1. Stay on **AI Generator** page
2. In the "Generate Chapters" section:
 - Select a module from dropdown (populated after generating semesters)
   - Choose number of chapters (1-20)
   - Click **Generate Chapters**
3. Wait for AI to generate detailed content

### Step 6: Browse Your Content
1. Go to **Semesters** page
2. Expand semesters to see modules
3. Expand modules to see chapters
4. Read chapter content and details

## ?? UI Components

### Navigation Bar
- **Home**: Dashboard and overview
- **Programs**: Manage academic programs
- **Semesters**: Browse all content
- **AI Generator**: Create content with AI

### Cards
- Modern card design with hover effects
- Color-coded headers (gradient purple/blue)
- Rounded corners and shadows

### Forms
- Clean, modern input fields
- Validation and error handling
- Loading spinners during AI generation
- Success/error alerts

### Accordions (Semesters Page)
- Collapsible sections for easy navigation
- Badge indicators for counts
- Color-coded icons

## ?? Key Features

? **Responsive Design**: Works on desktop, tablet, and mobile  
? **Modern UI**: Bootstrap 5 with custom styling  
? **Real-time Feedback**: Loading indicators and messages  
? **Intuitive Navigation**: Clear menu and page structure  
? **AI Integration**: Seamless AI content generation  
? **Data Visualization**: Hierarchical view of content  
? **Form Validation**: Client and server-side validation  
? **Error Handling**: User-friendly error messages  

## ?? Pages Overview

| Page | Route | Purpose |
|------|-------|---------|
| Home | `/` | Dashboard and getting started |
| Programs | `/Filieres` | Create and manage programs |
| Semesters | `/Semesters` | Browse all semesters/modules/chapters |
| AI Generator | `/AIGenerator` | Generate content with AI |

## ?? Technical Details

### Technologies Used
- **ASP.NET Core 8** - Razor Pages
- **Bootstrap 5.3** - UI Framework
- **Bootstrap Icons** - Icon library
- **Google Gemini AI** - Content generation
- **Entity Framework Core 8** - Data access
- **SQL Server LocalDB** - Database

### Architecture
```
Pages/
??? Shared/
?   ??? _Layout.cshtml  # Main layout
??? Index.cshtml           # Home page
??? Filieres.cshtml     # Programs management
??? Semesters.cshtml            # Content browser
??? AIGenerator.cshtml          # AI generation interface
```

### API Integration
The Razor Pages UI calls the REST API endpoints:
- `POST /api/AIGenerator/create-semesters`
- `POST /api/AIGenerator/create-chapters`

## ?? Color Scheme

- **Primary**: `#4F46E5` (Indigo)
- **Secondary**: `#7C3AED` (Purple)
- **Success**: `#10B981` (Green)
- **Danger**: `#EF4444` (Red)
- **Background**: Gradient purple/blue

## ?? Tips

1. **Create Programs First**: You need programs before generating semesters
2. **Generate Semesters**: This creates modules automatically
3. **Then Generate Chapters**: Select modules to add detailed content
4. **Browse Results**: Use the Semesters page to see everything
5. **API Access**: You can still use `/swagger` for API documentation

## ?? Troubleshooting

### Issue: Page not loading
**Solution**: Make sure you ran `dotnet run` and the application is running

### Issue: No programs in dropdown
**Solution**: Create a program first on the Programs page

### Issue: No modules in dropdown
**Solution**: Generate semesters first using the AI Generator

### Issue: AI generation takes long
**Solution**: Normal! Gemini AI can take 5-15 seconds to generate content

### Issue: Database errors
**Solution**: Make sure you ran migrations: `dotnet ef database update`

## ?? Example Workflow

1. **Start Application**
   ```bash
   dotnet run
   ```

2. **Create Program**
   - Navigate to `/Filieres`
   - Name: "Data Science"
   - Description: "Master's in Data Science"
   - Click Create

3. **Generate 4 Semesters**
   - Navigate to `/AIGenerator`
   - Select "Data Science"
   - Enter: 4
   - Click Generate Semesters
   - Wait ~10 seconds

4. **Generate Chapters**
   - Select a module (e.g., "Machine Learning")
   - Enter: 8
   - Click Generate Chapters
   - Wait ~15 seconds

5. **View Results**
   - Navigate to `/Semesters`
   - Expand to see everything!

## ?? Next Steps

- Add student management UI
- Add grade management features
- Add user authentication
- Add file upload for course materials
- Add export to PDF functionality
- Add search and filter capabilities

## ?? Notes

- The UI automatically refreshes after semester generation
- All data is persisted in SQL Server LocalDB
- The AI generates contextually relevant content
- You can still use the API directly via Swagger

---

**Enjoy your new AI-powered educational platform! ???**
