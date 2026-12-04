# Contributing to ???? ?????

## Development Setup

1. **Clone the repository:**
   ```powershell
   git clone https://github.com/bolorjin1007-netizen/tolibichig.git
   cd tolibichig
   ```

2. **Install .NET 9 SDK:**
   - [Download from Microsoft](https://dotnet.microsoft.com/download/dotnet/9.0)
   - Verify: `dotnet --version`

3. **Open in Visual Studio:**
   - Visual Studio 2022 Community (free) is recommended
   - Open `toli bichig.sln`

## Building & Testing

### Run directly (fastest):
```powershell
dotnet run --project "toli bichig.csproj" -c Debug
```

### Build for distribution:
```powershell
dotnet publish "toli bichig.csproj" -c Release -p:PublishProfile=FolderProfile
```

The executable will be in: `bin\Release\net9.0-windows\win-x64\publish\toli bichig.exe`

## Code Structure

- **Form1.cs** - Main application window and event handlers
- **Form1.Designer.cs** - Windows Forms designer (auto-generated, do not edit manually)
- **Program.cs** - Application entry point
- **toli bichig.csproj** - Project file with dependencies

## Database

The application uses SQLite with two databases:

- **toli.db** - Main word dictionary (bundled or auto-created)
- **saved.db** - User-saved favorites

Both are stored in: `%LOCALAPPDATA%\TolBichig\`

## Submitting Changes

1. Create a feature branch: `git checkout -b feature/my-feature`
2. Make changes and test thoroughly
3. Commit with clear messages: `git commit -m "Add feature description"`
4. Push: `git push origin feature/my-feature`
5. Create a Pull Request on GitHub

## Automated Builds

Every push triggers GitHub Actions which:
- Restores NuGet packages
- Compiles the project
- Publishes a standalone Windows executable
- Creates a downloadable ZIP archive

## Package Dependencies

- **System.Data.SQLite** - Database access
- **SQLitePCLRaw.lib.e_sqlite3** - SQLite native library
- **.NET 9 Windows Forms** - UI framework (built-in)

All are restored automatically by `dotnet restore`.
