# Upload to GitHub - Final Checklist

## Before Pushing to GitHub

- [x] Code builds without errors
- [x] All dependencies are in .csproj (no external DLLs)
- [x] .gitignore properly configured
  - [x] bin/ and obj/ ignored
  - [x] *.user and .vs/ ignored
  - [x] setup/ folder ignored
  - [x] Database files excluded
  - [x] Publish profile included with ! exemption

- [x] README.md has clear instructions
  - [x] Download & Run instructions
  - [x] Build from source instructions
  - [x] Data storage location explained

- [x] GitHub Actions workflow configured
  - [x] Automatic builds on push
  - [x] Creates downloadable ZIP
  - [x] Creates GitHub Releases on tags

- [x] Documentation complete
  - [x] CONTRIBUTING.md for developers
  - [x] CHANGELOG.md for version history
  - [x] RELEASE_TEMPLATE.md for release notes

## To Upload to GitHub

1. **Initial push:**
   ```powershell
   git add -A
   git commit -m "Initial commit: ?????-??????-???? ???? ?????"
   git push -u origin master
   ```

2. **Create a release (optional but recommended):**
   ```powershell
   git tag -a v1.0.0 -m "Initial release"
   git push origin v1.0.0
   ```

   The GitHub Actions will automatically create a release and upload the ZIP file.

## After Upload - On Another Computer

1. Clone: `git clone https://github.com/bolorjin1007-netizen/tolibichig.git`
2. Option A (Easiest):
   - Go to Releases page
   - Download toli-bichig-win-x64.zip
   - Extract and run toli bichig.exe

3. Option B (Build from source):
   - Run: `dotnet publish "toli bichig.csproj" -c Release -p:PublishProfile=FolderProfile`
   - Run: `bin\Release\net9.0-windows\win-x64\publish\toli bichig.exe`

## Troubleshooting Remote Downloads

If the app doesn't run on another computer:

- ? All files in bin/Release/.../publish/ are present
- ? e_sqlite3.dll is in the same folder as toli bichig.exe
- ? Windows 10 or later (64-bit)
- ? No .NET 9 SDK needed (it's included in the zip)
