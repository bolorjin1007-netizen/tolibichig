# Integration Test - Fresh Clone on New Computer

This document verifies that the application works after cloning from GitHub on a fresh Windows machine.

## Test Environment
- Windows 10/11 (64-bit)
- .NET 9 SDK installed (for building from source)
- OR: Pre-built ZIP downloaded from GitHub Releases

## Test Procedure 1: Download & Run (No Build Needed)

```powershell
# 1. Download toli-bichig-win-x64.zip from GitHub Releases

# 2. Extract to a folder
Expand-Archive -Path "toli-bichig-win-x64.zip" -DestinationPath "C:\ToliBichig"

# 3. Run the application
& "C:\ToliBichig\toli bichig.exe"
```

**Expected Result:**
- Application window opens
- "????: 10 ?? · ???????: 0" appears in status bar
- Text boxes are empty and ready for input
- DataGridViews show word list

## Test Procedure 2: Clone & Build from Source

```powershell
# 1. Clone
git clone https://github.com/bolorjin1007-netizen/tolibichig.git
cd tolibichig

# 2. Restore dependencies
dotnet restore "toli bichig.sln"

# 3. Publish
dotnet publish "toli bichig.csproj" -c Release -p:PublishProfile=FolderProfile

# 4. Run
& ".\bin\Release\net9.0-windows\win-x64\publish\toli bichig.exe"
```

**Expected Result:** Same as Test 1

## Functional Tests

Once the app is running:

1. **Search**
   - Type "apple" in search box
   - Should show: apple, ????, ??????

2. **Filter by Language**
   - Select "??????" from dropdown
   - Type "????" in search
   - Should show only Mongolian matches

3. **Add Word**
   - Type: English="test", Mongolian="???????", Russian="????"
   - Click "+ ?????"
   - Word should appear in grid
   - Status bar updates: "????: 11 ??"

4. **Save Favorite**
   - Click a word in the left grid
   - Click "?????" button
   - Word should appear in right grid with green header

5. **Data Persistence**
   - Close application
   - Reopen
   - Saved words and new words still present
   - Check: `%LOCALAPPDATA%\ToliBichig\saved.db` exists

## Deployment Checklist

- [ ] Code builds without errors
- [ ] Publish creates all required files
- [ ] e_sqlite3.dll is present in publish folder
- [ ] Executable launches on clean Windows machine
- [ ] Database files created automatically on first run
- [ ] All features work without errors
- [ ] GitHub Actions workflow runs successfully
- [ ] Release ZIP can be downloaded and extracted
- [ ] Release notes visible on GitHub

## Notes

- Application requires Windows 10 or later (64-bit)
- No .NET 9 runtime needed if using pre-built release
- Building from source requires .NET 9 SDK
- User data isolated in %LOCALAPPDATA%\ToliBichig\
- Each user account has separate saved words
