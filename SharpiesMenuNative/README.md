# Sharpies Menu — native Windows rewrite

This is a Python-free C#/.NET 10 WPF rewrite targeting Windows 10/11 x64. The intended release is a self-contained single-file application wrapped in a conventional Windows setup wizard. End users do not need Python, pip, or a separately installed .NET runtime.

## Included in this native build
- Native dark WPF interface with Dashboard, Hardware, Processes, Gaming Optimizer, Weather, News, Watchlist, Discord Alerts inbox, and Settings pages
- Local profile creation/sign-in with salted PBKDF2-HMAC-SHA256 password hashes
- SQLite local storage under `%LOCALAPPDATA%\SharpiesMenu`
- CPU utilization, physical memory, system drive, uptime, and network availability
- CPU/GPU/motherboard/Windows inventory through Windows management APIs
- Read-only process inventory
- Weather lookup and 3-day forecast using Open-Meteo (requires internet)
- Top headlines using Google News RSS (requires internet)
- Local educational ticker-symbol watchlist (stores symbols only; no trading or price feed)
- Saved city and accent-color preferences
- Safe gaming performance checklist
- Local alert inbox storage
- Inno Setup wizard with app icon/artwork, optional Desktop shortcut, Start Menu shortcut, launch-after-install, and normal uninstall registration

## Still to complete for full parity with the original Python app
- Drag-and-drop menu reordering and per-page rename/icon customization
- User-selected background images and broader theme controls (accent presets are included)
- Live stock/market quotes and charts (the original source marked this area hidden/later; the native watchlist currently stores symbols only)
- Discord/Vencord bridge receiver and automatic alert ingestion (the current alerts page is a local inbox; no Discord token or self-bot integration is included)
- Advanced GPU utilization/temperature/fan telemetry and broader sensor support; current hardware inventory is WMI-based
- Full original plugin framework and additional dashboard pages

These items need implementation and Windows/device testing before claiming feature parity. This package is an expanded native milestone, not yet a fully tested final release.

## Build on Windows
Requirements for the build machine: .NET 10 SDK, Inno Setup 6, Windows 10/11 x64.

```powershell
.\build-windows.ps1
```

Output: `Output\SharpiesMenuSetup.exe`.

The installer contains the self-contained app. End users do not need Python, pip, or .NET installed.

## GitHub Actions
The workflow in `.github/workflows/windows-installer.yml` builds on Windows when manually started or when files under `SharpiesMenuNative/` change. Put this project folder at the repository root as `SharpiesMenuNative`, then open GitHub → Actions → Build Sharpies Menu native Windows installer → Run workflow. The resulting `SharpiesMenuSetup` artifact contains the setup EXE.

## Security and privacy
- Passwords are stored as PBKDF2-HMAC-SHA256 hashes with per-user random salts.
- Profile data, settings, watchlist, and alerts remain in the current Windows user's Local AppData database.
- Weather/news pages contact their public providers only when opened.
- Process inventory is read-only. The app does not terminate processes, disable services, modify registry settings, or turn off security controls.
- No Discord account token is requested or stored.

## Application icon

The supplied neon-smoke emblem is installed as `Assets/SharpiesMenu.ico` with
multiple Windows icon sizes. It is used for the executable's embedded icon,
the installer, and both application windows/taskbar entries. The original
high-resolution PNG is also included at `Assets/SharpiesMenuIcon.png`.
