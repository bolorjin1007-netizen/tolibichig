<!-- GitHub Release Template -->

## ???? ????? v1.0.0

**?????–??????–???? ???? ?????** (English-Mongolian-Russian Dictionary)

### ?? Installation

1. Download `toli-bichig-win-x64.zip`
2. Extract to any folder (e.g., `C:\Program Files\ToliBichig\`)
3. Run `toli bichig.exe`

**No dependencies required!** Everything is included. Works on Windows 10/11 (64-bit).

### ? Features

- **Search** across English, Mongolian, and Russian
- **Save favorites** for quick reference
- **Offline** - works without internet
- **Portable** - run from USB drive or any folder
- **User data** stored separately from application

### ?? Data Location

Your saved words are stored in:
```
C:\Users\[YourUsername]\AppData\Local\ToliBichig\
```

This allows:
- Multiple users to have separate word lists
- Safe updates without losing data
- Backup your favorites easily

### ?? For Developers

To build from source:
```powershell
git clone https://github.com/bolorjin1007-netizen/tolibichig.git
cd tolibichig
dotnet publish "toli bichig.csproj" -c Release -p:PublishProfile=FolderProfile
```

See [CONTRIBUTING.md](../CONTRIBUTING.md) for more details.

### ?? Release Notes

- Initial public release
- Built with .NET 9
- Self-contained Windows distribution (no runtime needed)
- 20+ built-in dictionary words
- SQLite database for persistent storage
