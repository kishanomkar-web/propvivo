# Running `LINQ-DATABASE.cs` and Inspecting `school.db`

## Quick One-Line Command
Run this from your `Day 7` folder in `cmd` to restore, run, and print the table in one step:

```cmd
dotnet restore LINQ-DATABASE.cs && dotnet run LINQ-DATABASE.cs && sqlite3 school.db "SELECT * FROM students;"
```

## Step-by-Step Guide

### 1. Navigate to the Folder
```cmd
cd "C:\Users\student\Desktop\propvivo\Day 7"
```

### 2. Verify the Filename
```cmd
dir
```
Make sure `LINQ-DATABASE.cs` (with a hyphen) is listed.

### 3. Restore and Run the C# App
This installs dependencies and creates/updates `school.db`:
```cmd
dotnet restore LINQ-DATABASE.cs
dotnet run LINQ-DATABASE.cs
```

*If you see a `NU1100` / `PackageSourceMapping` error during restore, run:*
```cmd
dotnet restore LINQ-DATABASE.cs --source https://api.nuget.org/v3/index.json
```

### 4. Open `school.db` in SQLite
```cmd
sqlite3 school.db
```
*(If you accidentally ran plain `sqlite3` and see `memory->`, type `.open school.db` to connect.)*

### 5. Query the Table
Always end SQL queries with a semicolon (`;`):
```sql
SELECT * FROM students;
```

### 6. Exit SQLite
```sql
.quit
```

## Quick Reminders
* **Exact filename:** `LINQ-DATABASE.cs` (not `linqtodatabase.cs`).
* **Table name:** Plural — `students` (not `student`).
* **Prompt check:** `SQLite-3.55 school.db->` means you are connected to your database; `memory->` means you are not.
* **Semicolon:** End every SQL statement with `;` before pressing Enter.
* **Terminal vs SQLite:** Run `dotnet` commands in your normal `cmd` prompt, not inside the `SQLite->` prompt.