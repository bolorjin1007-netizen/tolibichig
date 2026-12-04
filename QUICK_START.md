# ?? Quick Start

## For End Users

### Download & Run (Easiest Way ?)

1. Go to [**Releases**](../../releases)
2. Download **toli-bichig-win-x64.zip**
3. Extract anywhere
4. Run **toli bichig.exe**

? No installation, no setup, no .NET needed!

---

## For Developers

### Setup (5 minutes)

```powershell
# 1. Clone
git clone https://github.com/bolorjin1007-netizen/tolibichig.git
cd tolibichig

# 2. Install .NET 9 (if not already installed)
# Download from https://dotnet.microsoft.com/download/dotnet/9.0

# 3. Run directly
dotnet run --project "toli bichig.csproj" -c Release -r win-x64
```

### Build Distributable

```powershell
dotnet publish "toli bichig.csproj" -c Release -p:PublishProfile=FolderProfile
```

Output: `bin\Release\net9.0-windows\win-x64\publish\toli bichig.exe`

---

## Troubleshooting

| Problem | Solution |
|---------|----------|
| "Windows cannot find file" | Extract the ZIP completely. Check all files are present. |
| "Missing e_sqlite3.dll" | Re-download the ZIP from Releases. Don't manually copy the EXE. |
| "Cannot locate .NET 9" | For building from source only: Install .NET 9 SDK |
| Saved words disappear | Check: `%LOCALAPPDATA%\TolBichig\saved.db` exists |

---

## What's Included

- ?? 20+ built-in English-Mongolian-Russian words
- ?? Search across all languages
- ? Save favorite words
- ?? Offline use
- ?? Data stored locally
- ?? No installation required

---

## Questions?

See [README.md](README.md) or [CONTRIBUTING.md](CONTRIBUTING.md)
