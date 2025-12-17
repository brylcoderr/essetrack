EsseTrack Installer - build instructions

This folder contains an Inno Setup script (`essetrack.iss`) to package the published application into a Windows installer EXE.

Steps to produce an installer EXE (Windows machine with Inno Setup installed):

1. Publish the app (already done by the build step). From the repo root run (PowerShell):

```powershell
cd 'd:\Work\essetrack2'
# Self-contained single-file publish for win-x64
dotnet publish Front_essetrack.sln -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:PublishTrimmed=false -o publish_installer
```

2. Install Inno Setup (if you don't have it):
   - Download from: https://jrsoftware.org/isinfo.php
   - Install the Inno Setup Compiler (ISCC.exe).

3. Compile the installer using the Inno Setup Compiler. From an elevated PowerShell (or regular if not requiring admin for compile):

```powershell
# Replace the path to ISCC.exe if it's not in PATH
$ISCC = 'C:\Program Files (x86)\Inno Setup 6\ISCC.exe'
& $ISCC 'd:\Work\essetrack2\installer\essetrack.iss'
```

4. Output
   - The generated installer EXE will be placed in `installer\output` (per the script's `OutputDir`), named `EsseTrackInstaller.exe` (or with .exe appended by Inno Setup).

Notes and recommended edits:
- Update `AppVersion` and `AppPublisher` in `essetrack.iss` before compiling.
- Replace the GUID in `AppId` with a real GUID. You can generate one inside the Inno Setup IDE (Tools -> Generate GUID).
- If you want an installer icon, place an `.ico` file inside `Assets` and update `SetupIconFile` path in the script.
- The script copies the entire `publish_installer` folder contents into the install dir and creates a desktop shortcut.

If you want, I can:
- Add a small PowerShell helper to automatically call ISCC if ISCC is installed.
- Update the Inno script to include an uninstaller entry, versioned installer filename, or custom registry entries.
