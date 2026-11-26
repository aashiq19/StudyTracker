# StudyTracker

Here is the complete, final checklist to build one universal release package that works identically on both your Windows PC and your friend's Windows PC.

Step 1: Final Pre-Build Check (Program.cs)

Before running publish, double-check two things in Program.cs:

1. Universal %LocalAppData% path: Confirm Directory.CreateDirectory(appDataFolder) is in place so each user's database is created automatically in their own AppData\Local\StudyTracker\StudyTracker.db folder.
2. Test seeder disabled in Release: Make sure any DbSeeder.SeedTestData(db) call is wrapped inside if (app.Environment.IsDevelopment()) (or removed) so your friend starts with a clean, empty database and your 8 seeded AssesmentCategories.

Step 2: Publish the Universal Release Folder

Open PowerShell / Terminal in your project folder (where StudyTracker.csproj is located) and run:
powershell

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -o "C:\Apps\StudyTracker" 
```

Use code with caution.

Step 3: Add the One-Click Launcher Inside C:\Apps\StudyTracker

Create a file named Start StudyTracker.bat inside C:\Apps\StudyTracker with these exact 4 lines:

```powershell
bat
@echo off
cd /d "%~dp0"
start "" "<http://localhost:5050>"
StudyTracker.exe --urls "<http://localhost:5050>"
```

Use code with caution.

Step 4: Use It Yourself & Share with Your Friend

1. For Your Friend:
 • Right-click C:\Apps\StudyTracker → Compress to ZIP file (e.g., StudyTracker_v1.zip).
 • Send him the .zip file. He simply extracts it anywhere on his PC and double-clicks Start StudyTracker.bat.
2. For Yourself:
 • Copy Start StudyTracker.bat (or create a shortcut to it) onto your Desktop.
 • (Optional) If you had existing data in C:\StudyTrackerData\StudyTracker.db, press Win + R, type %localappdata%\StudyTracker, and paste your StudyTracker.db file there before launching.
 • Whenever you build a future update, just re-run the dotnet publish command in Step 2—both your data and your friend's data in %LocalAppData%\StudyTracker will stay completely safe.
Congratulations on finishing StudyTracker! Let me know if you run into anything while creating the .zip or launching the build.
s
