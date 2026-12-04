# ???? ?????

?????–??????–???? Windows Forms ???? ??????? ???????.

## ?? Download & Run (Easiest)

1. Go to the **[Releases](../../releases)** page
2. Download the latest `toli-bichig-win-x64.zip`
3. Extract to any folder
4. Run `toli bichig.exe`

**No dependencies needed!** Everything is included.

---

## ?? Build from Source

### Requirements
- Windows 10 or later (64-bit)
- .NET 9 SDK ([Download](https://dotnet.microsoft.com/download/dotnet/9.0))

### Steps

1. **Clone the repository:**
   ```powershell
   git clone https://github.com/bolorjin1007-netizen/tolibichig.git
   cd tolibichig
   ```

2. **Run directly (requires .NET 9 SDK):**
   ```powershell
   dotnet run --project "toli bichig.csproj" -c Release -r win-x64
   ```

3. **Or publish a standalone executable:**
   ```powershell
   dotnet publish "toli bichig.csproj" -c Release -p:PublishProfile=FolderProfile
   ```
   Then run: `bin\Release\net9.0-windows\win-x64\publish\toli bichig.exe`

---

## ?? Application Data

User databases are stored in:
```
%LOCALAPPDATA%\TolBichig\
```

This allows:
- Multiple users on the same computer to have separate word lists
- The application folder to be read-only or on a USB drive
- Easy backup of your saved words

---

## ??? GitHub Actions

Every push automatically builds a Windows release. Download from the **Actions** tab if you want the absolute latest version.