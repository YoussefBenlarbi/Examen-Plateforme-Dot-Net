# ?? ISGASOIR AI Platform - Quick Reference

## ?? All Available Pages

| Page | URL | Purpose | Actions |
|------|-----|---------|---------|
| **Home** | `/` | Dashboard & Overview | View features, quick navigation |
| **Programs** | `/Filieres` | Manage academic programs | Create, List, View Details |
| **Program Details** | `/ProgramDetails/{id}` | View program hierarchy | Browse structure, stats |
| **Semesters Browser** | `/Semesters` | Browse all content | Expand/collapse hierarchy |
| **Modules Management** | `/ModulesManagement` | Manage modules | Search, View, Delete |
| **Chapters Management** | `/ChaptersManagement` | Manage chapters | Edit, Delete, Filter by module |
| **Students** | `/Students` | Manage students | Create, List, Delete |
| **AI Generator** | `/AIGenerator` | Generate content with AI | Create semesters & chapters |

---

## ?? Quick Navigation Paths

### To Create Content:
```
1. /Filieres ? Create Program
2. /AIGenerator ? Generate Semesters (auto-creates modules)
3. /AIGenerator ? Generate Chapters
4. /Semesters ? View everything
```

### To Manage Content:
```
/ModulesManagement ? Search/Delete modules
/ChaptersManagement ? Edit/Delete chapters
/Students ? Manage students
```

### To View Hierarchy:
```
/ProgramDetails/1 ? Complete program view
/Semesters ? Accordion view of all content
```

---

## ?? Entity Properties Reference

### **Filiere (Program)**
- `Id` (long)
- `Name` (string)
- `Description` (string)
- `Semestres` (List<Semestre>)

### **Semestre**
- `Id` (long)
- `Name` (string)
- `Modules` (List<Module>?)
- `Filiere` (Filiere?)

### **Module**
- `Id` (long)
- `Name` (string)
- `Coiff` (double) - Coefficient
- `Sem` (Semestre)
- `Studants` (List<Studant>?)
- `Chapitres` (List<Chapitre>?)

### **Chapitre (Chapter)**
- `Id` (long)
- `Title` (string)
- `Content` (string)
- `Duree` (double) - Duration in hours
- `Module` (Module?)

### **Studant (Student)**
- `Id` (long)
- `Prenom` (string) - First Name
- `Nom` (string) - Last Name
- `Email` (string?)
- `Date` (DateTime)
- `Gender` (string)
- `Modules` (List<Module>)

---

## ?? Common Tasks

### Create a Complete Program
1. Go to `/Filieres`
2. Enter: Name = "Data Science", Description = "Master's program..."
3. Click "Create Program"
4. Go to `/AIGenerator`
5. Select your program, enter 4 semesters
6. Click "Generate Semesters" (wait ~10 seconds)
7. Page refreshes automatically with new semesters

### Add Chapters to a Module
1. Go to `/AIGenerator`
2. Select a module from dropdown
3. Enter number of chapters (5-10 recommended)
4. Click "Generate Chapters" (wait ~15 seconds)
5. Success message appears

### Edit a Chapter
1. Go to `/ChaptersManagement`
2. Find the chapter in the list
3. Click "Edit" button
4. Modal opens with Title, Duration, Content fields
5. Make changes and click "Save Changes"

### Search for Modules
1. Go to `/ModulesManagement`
2. Enter search term (e.g., "machine")
3. Click "Search"
4. View filtered results

### View Program Statistics
1. Go to `/Filieres`
2. Click "View Details" on any program
3. See: Total Semesters, Modules, Chapters, Hours
4. Browse complete hierarchy

---

## ?? API Endpoints Reference

### AI Generator
- `POST /api/AIGenerator/create-semesters` - Generate & save semesters
- `POST /api/AIGenerator/create-chapters` - Generate & save chapters
- `POST /api/AIGenerator/generate-semesters` - Preview only
- `POST /api/AIGenerator/generate-chapters` - Preview only

### Chapters
- `GET /api/Chapitres` - Get all chapters
- `GET /api/Chapitres/{id}` - Get chapter by ID
- `POST /api/Chapitres/{idm}` - Create chapter for module
- `PUT /api/Chapitres/{id}` - Update chapter
- `DELETE /api/Chapitres/{id}` - Delete chapter

### Modules
- `GET /api/Modules` - Get all modules
- `GET /api/Modules/{id}` - Get module by ID
- `GET /search?name={name}` - Search modules
- `POST /api/Modules/{idsem}` - Create module for semester

### Semesters
- `GET /api/Semestre` - Get all semesters with modules
- `GET /api/Semestre/{id}` - Get semester by ID
- `POST /api/Semestre` - Create semester

### Students
- `GET /api/StudentApi` - Get all students

---

## ?? Tips & Best Practices

### Performance
- Use search/filter instead of loading all data
- AI generation takes 5-15 seconds - be patient
- Cascade deletes happen automatically

### Data Entry
- Always create Programs before Semesters
- Generate Semesters before Chapters
- Module dropdown populates after semester generation

### UI Features
- All alerts auto-dismiss
- Delete actions require confirmation
- Empty states provide helpful guidance
- Hover effects indicate clickable items

---

## ?? Design System

### Colors
- **Primary:** #4F46E5 (Indigo)
- **Secondary:** #7C3AED (Purple)
- **Success:** #10B981 (Green)
- **Danger:** #EF4444 (Red)
- **Info:** #3B82F6 (Blue)

### Icons (Bootstrap Icons)
- `bi-mortarboard` - Programs
- `bi-calendar3` - Semesters
- `bi-grid-3x3-gap` - Modules
- `bi-book` - Chapters
- `bi-people` - Students
- `bi-magic` - AI Generator

### Components
- Cards with `shadow-sm` class
- Gradient headers: `linear-gradient(135deg, #667eea 0%, #764ba2 100%)`
- Hover effects: `transform: translateY(-5px)`
- Rounded corners: `border-radius: 15px`

---

## ?? Keyboard Shortcuts (Browser)

- `Ctrl + R` - Refresh page
- `F5` - Reload
- `Ctrl + Click` - Open link in new tab
- `Esc` - Close modals

---

## ?? Statistics Display

### Program Details Page Shows:
- **Semesters Count** - Total semesters in program
- **Modules Count** - Sum of all modules across semesters
- **Chapters Count** - Sum of all chapters across modules
- **Total Hours** - Sum of all chapter durations

---

## ?? Search & Filter

### Modules Management
```
Search by: Module Name (case-insensitive)
Example: "machine" finds "Machine Learning", "machine vision"
```

### Chapters Management
```
Filter by: Module (dropdown)
Shows: All chapters for selected module
```

---

## ?? Important Notes

1. **Email is optional** for students
2. **Deleting a module deletes its chapters** (cascade)
3. **AI requires internet connection** (Google Gemini API)
4. **Page auto-refreshes** after semester generation
5. **Property names:** Use `Prenom` (not Firstname), `Nom` (not Lastname)

---

## ?? Entity Relationships

```
Filiere (Program)
  ?? Semestre (Semester)
      ?? Module
          ?? Chapitre (Chapter)

Studant (Student)
  ?? Modules (Many-to-Many)
```

---

## ??? Development Info

- **Framework:** ASP.NET Core 8 Razor Pages
- **Database:** SQL Server LocalDB
- **ORM:** Entity Framework Core 8
- **AI:** Google Gemini API
- **UI:** Bootstrap 5.3 + Bootstrap Icons
- **Pattern:** Repository + Unit of Work

---

## ?? Support

Check these files for help:
- `NEW_RAZOR_PAGES_GUIDE.md` - Detailed guide
- `RAZOR_UI_GUIDE.md` - Original UI guide
- `AI_INTEGRATION_README.md` - AI setup guide

---

**Quick Start:** Run `dotnet run` ? Navigate to `http://localhost:5140` ? Create a Program ? Generate Content! ??
