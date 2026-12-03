<div align="center">

<img src="src/AppUsageTracker/Assets/app.png" width="128" height="128" alt="Shiji app icon" />

<h1>Shiji · app-usage-tracker</h1>

<p><strong>A Windows app usage time tracker</strong></p>

<p>
Tracks only the effective time spent in configured apps while they are in the foreground,<br />
the machine is unlocked and awake, and you are not idle — so you know exactly where your time goes.
</p>

<p>
  <a href="README.md">🇨🇳 中文</a> ·
  <a href="#-features">Features</a> ·
  <a href="#-screenshots">Screenshots</a> ·
  <a href="#-quick-start">Quick Start</a> ·
  <a href="#-tech-stack">Tech Stack</a> ·
  <a href="#-documentation">Docs</a>
</p>

<p>
  <a href="https://github.com/zouv/app-usage-tracker/releases"><img src="https://img.shields.io/github/v/release/zouv/app-usage-tracker?style=flat-square&amp;label=release&amp;color=orange" alt="Release" /></a>
  <img src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078D6?style=flat-square&amp;logo=windows&amp;logoColor=white" alt="Platform" />
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&amp;logo=dotnet&amp;logoColor=white" alt=".NET 8" />
  <img src="https://img.shields.io/badge/UI-WPF-68217A?style=flat-square" alt="WPF" />
  <img src="https://img.shields.io/badge/license-TBD-lightgrey?style=flat-square" alt="License" />
  <a href="https://github.com/zouv/app-usage-tracker/stargazers"><img src="https://img.shields.io/github/stars/zouv/app-usage-tracker?style=flat-square&amp;label=stars&amp;color=yellow" alt="Stars" /></a>
</p>

</div>

---

## ✨ Features

- **Foreground-aware tracking**: only configured and enabled apps are counted; no time accrues while the machine is locked, asleep, idle, paused, or in privacy mode.
- **Running mode**: optionally accrue time by running process instead of the foreground window, for apps that should be tracked in the background.
- **Traceable raw sessions**: every start / end / reason is recorded; statistics can be rebuilt from sessions, with backfill, edit, merge and delete support.
- **Multi-dimensional statistics**: daily / weekly / monthly / yearly / all-time, including app rankings, trend bar charts and per-app details.
- **Today overview**: current app, continuous and cumulative durations, a zoomable activity timeline and today's ranking, with pause / resume controls.
- **Desktop countdown timer**: a dedicated page with an always-on-top draggable panel; on finish it can lock the screen or show a full-screen overlay.
- **Tray resident**: runs in the background with a tray menu, auto-start, light / dark themes, a global hotkey to show / hide, and single-instance behavior.
- **Local-first**: data stays on your machine (JSON), with backup, restore, integrity check and CSV export; window titles, document names and URLs are not stored by default.
- **Bilingual UI**: built-in Chinese and English strings, switchable at any time.

## 🖼️ Screenshots

> The following are early UI mockups; the actual interface may differ from the shipped result.

| Overview | App management |
| --- | --- |
| ![Overview](docs/assets/software-usage-duration-design/01-overview.png) | ![App management](docs/assets/software-usage-duration-design/02-software-management.png) |

| Statistics | Settings |
| --- | --- |
| ![Statistics](docs/assets/software-usage-duration-design/03-statistics.png) | ![Settings](docs/assets/software-usage-duration-design/04-settings.png) |

## 🚀 Quick Start

### Download

Download the latest `AppUsageTracker-v<version>-win-x64.exe` from [Releases](https://github.com/zouv/app-usage-tracker/releases):

- Portable single executable, self-contained with the .NET runtime — double-click to run.
- Windows 10 / 11 x64.
- After the first launch, scan or add apps on the **App Management** page.

### Build from source

Requirements:

- Windows 10 / 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (or a compatible newer SDK)
- Git Bash (for `manager.sh` / `check-docs.sh`; the root `.bat` scripts work without it)

```bash
sh manager.sh build   # Build the solution
sh manager.sh start   # Launch the app
```

## 🧭 Usage

1. Scan running apps or add an executable manually on the **App Management** page.
2. Enable tracking and choose foreground or Running mode for each app.
3. Check the **Overview** page for the current app, today's totals and the activity timeline.
4. Switch between day / week / month / year / all-time on the **Statistics** page.
5. Filter, backfill or correct sessions on the **Time Records** page, and export CSV for the current filter.
6. Adjust idle threshold, language, theme, auto-start, tray, hotkey, notifications and privacy options in **Settings**.

## 🔒 Data & Privacy

All statistics are stored locally under `%AppData%\AppUsageTracker\`:

| File | Purpose |
| --- | --- |
| `usage_config.json` | App settings |
| `tracked_apps.json` | Configured apps |
| `activity_sessions.json` | Raw sessions (source of truth) |
| `daily_aggregates.json` | Rebuildable daily aggregates |
| `manual_corrections.json` | Manual corrections |
| `logs\app.log` | Runtime log |

- Window titles, document names and URLs are not persisted by default.
- No effective time accrues while locked, asleep, paused, or in privacy mode.
- Writes use a temporary file plus atomic replace with `.bak` backups; corrupt files fall back to backups or defaults without blocking startup.
- Create / restore ZIP backups (business JSON only) and run an integrity check from Settings.

## 🛠️ Development Commands (manager.sh)

| Command | Description |
| --- | --- |
| `build` | Build the solution; extra `dotnet build` arguments are supported |
| `start` | Launch the WPF app; extra `dotnet run` arguments are supported |
| `test` | Run unit tests; extra `dotnet test` arguments are supported |
| `icon` | Regenerate the app icon (`Assets/app.ico` + `app.png`) |
| `package` | Package the dev zip and release folder / zip into `dist/`; extra publish arguments are supported |
| `pack` | Alias for `package` |
| `release` | Use `release <version>` to bump the version and package locally |
| `clean` | Clean build, publish and runtime artifacts |
| `help` | Show help |

Run every command as `sh manager.sh <command>`; run `sh check-docs.sh` for documentation checks.

Windows users can skip Git Bash and double-click the `.bat` scripts directly. Shared logic lives in `scripts/*.ps1`; apart from `package.bat`, which uses Windows PowerShell, the entrypoints select PowerShell 7 or Windows PowerShell automatically:

| Script | Description |
| --- | --- |
| `build.bat` | Build the solution (args `Debug` / `Release`; extra `dotnet build` args supported) |
| `test.bat` | Run every test project (args `Debug` / `Release`; extra `dotnet test` args supported) |
| `dev.bat` | Rebuild Debug and start for development, forcing any running instance to close first |
| `run.bat` | Start the built app, building the selected configuration first if needed |
| `stop.bat` | Request a normal close and wait; never force-kills. Exit from the tray if the window only minimizes |
| `status.bat` | Show app processes and script-managed run state |
| `package.bat` | Package the dev zip and release folder / zip into `dist/` (asks first if the app is running) |
| `publish.bat` | Legacy alias for `package.bat`; old `self` / `fx` arguments are ignored |
| `clean.bat` | Clean managed build artifacts; refuses while the app is running and never deletes user data |
| `ci.bat` | One-shot pipeline: clean → build Release → test Release → package |

BAT scripts pause after completion by default; `package.bat` does not pause so CI and automation can call it directly. Set `APP_USAGE_TRACKER_NO_PAUSE=1` to skip the pause in the other scripts.

## 📦 Packaging & Release

```bash
sh manager.sh package
```

The single source of the version is `<Version>` in `src/AppUsageTracker/AppUsageTracker.csproj`. Outputs:

| Path | Content |
| --- | --- |
| `dist/dev/AppUsageTracker_<version>_x64-unpack-debug.zip` | Debug build + build log + `build-info.txt`, with a matching top-level folder inside the zip |
| `dist/release/unpack/` | Portable Release win-x64 self-contained single-file folder (includes README and offline screenshot assets) |
| `dist/release/AppUsageTracker_<version>_x64-unpack.zip` | Packed from `unpack`; the exe sits directly at the zip root |

Packaging first verifies assembly versions and zip contents in a unique staging directory, then transactionally replaces `dist/dev` / `dist/release`; failures roll back and keep the staging tree. If AppUsageTracker is running, the script lists the processes and asks; only `Y` closes them and continues. Any other answer cancels.

## 🧱 Tech Stack

| Area | Choice |
| --- | --- |
| Language / runtime | C# / .NET 8 (`net8.0-windows`) |
| Desktop UI | WPF |
| Architecture | MVVM (CommunityToolkit.Mvvm 8.3.2) |
| Foreground monitoring | Win32 P/Invoke (WinEventHook / foreground window) |
| Persistence | System.Text.Json (local JSON, atomic writes) |
| System tray | WinForms NotifyIcon |
| Testing | xUnit |

## 📁 Project Structure

```text
app-usage-tracker/
├── src/AppUsageTracker/          WPF main project (Models/Services/ViewModels/Views/Themes/Controls)
├── tests/AppUsageTracker.Tests/  xUnit unit tests
├── docs/                         Usage, tech, design and UI assets
├── tools/                        Icon generation and UI capture scripts
├── scripts/                      PowerShell build, run and release logic behind BAT entries
├── .claude/                      Shared documentation hook and opt-in skills
├── manager.sh                    Unified build, run, test and release entrypoint
├── check-docs.sh                 Mechanical documentation checks
├── AGENTS.md                     Long-term AI working rules
├── ARCHITECTURE.md               Code architecture map
├── ROADMAP.md                    Overall plan and milestones
├── CHANGELOG.md                  User-facing release history
└── HANDOFF.md                    Active cross-session status
```

## 🤝 Contributing

Issues and pull requests are welcome:

1. Before submitting, run `sh manager.sh build`, `sh manager.sh test` and `sh check-docs.sh`.
2. Keep changes focused and follow the existing style and MVVM layering.
3. Sync `ARCHITECTURE.md` when structure, interfaces or long-term constraints change; record user-visible changes under `[未发布]` in `CHANGELOG.md`.

## 📚 Documentation

> Documentation is currently in Chinese.

- [Documentation index](docs/00-目录.md)
- [Usage guide](docs/02-使用说明.md)
- [Tech stack](docs/01-技术栈说明.md)
- [Product design](docs/design/software-usage-duration-design.md)
- [Architecture map](ARCHITECTURE.md)
- [Roadmap](ROADMAP.md)
- [Changelog](CHANGELOG.md)

## ⚖️ License

No open-source license has been specified yet. Please confirm with the author before using or distributing this project.
