# Serial Data

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Serial/Assets/takt-serial.png" alt="Serial Data" width="96" />
</p>

<p align="center"><strong>Calculate takt · Balance the line · Stabilize production</strong></p>

Expand shipment serial numbers from the internal database `LeanSerial`, sync the business tables, write fixed-length `sndta.txt`, and upload it to FTP.

Windows 10.0.17763 or later · WinUI 3 · Self-contained

> [!NOTE]
> Project **Takt.SerialTxt** · Version **0.1.0.0** · Developer **Takt365**.
> FTP and mail passwords must be DPAPI ciphertext. Do not store plaintext.

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/en-US/main.png" alt="Main window" width="860" />
</p>

<p align="center"><em>Main window. Left pane: Home, Settings, Scheduling, Report, Identity, Localization, Logs, and Help.</em></p>

[Highlights](#highlights) ·
[Install](#install) ·
[First run](#first-run) ·
[Daily use](#daily-use) ·
[Business rules](#business-rules) ·
[Configuration](#configuration) ·
[Project layout](#project-layout) ·
[Development](#development) ·
[Help](#help) ·
[Screenshots](#screenshots) ·
[License](#license)

---

## Highlights

### A schedule you can leave running
Fetch and upload every day at `12:00` and `22:00`. Compress backups on the 1st of each month at `00:00`. While the schedule is on, manual actions lock.

### Overwrite you can trace
If remote `sndta.txt` already exists, the app deletes it before upload. The log and completion mail state whether the file was overwritten.

### Folders you can switch
On first run with no record, choose the data root. The choice is saved in `SerialTxtDirs.xml` and reused later. Switch can reselect it.

---

## Install

1. Run `Takt.SerialTxt-{version}-win-x86_64.exe` or `Takt.SerialTxt-{version}-win-arm64.exe`. You can also extract `artifacts\publish\{tfm}\win-x86`, `win-x64`, or `win-arm64` and run `Takt.Serial.exe`.
2. Confirm the install folder contains:
   - `appsettings.json` (connection string)
   - `SerialTxtFtpSetting.xml` (FTP)
   - `SerialTxtMail.xml` (mail)

Setup first checks the installed OS, architecture, .NET Desktop Runtime 8.0 or later, and the Visual C++ redistributable. If they do not match, it reports the current version, the required version, and how to install or upgrade.

---

## First run

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/en-US/login.png" alt="Sign-in window" width="640" />
</p>

<p align="center"><em>Sign-in window: current domain user, Cancel / Sign in.</em></p>

1. Start the app and sign in. The window shows the current domain user.
2. **If no folder record exists**, choose the data root. The picker starts at Documents. For example, choose `C:\takt`. The app uses or creates:
   - `C:\takt\DownFile` (download)
   - `C:\takt\BackFile` (backup)
   - Writes `SerialTxtDirs.xml`. The next start reuses it and does not prompt again.
3. Open the main window.

---

## Daily use

| Page | What it does |
|---|---|
| Home | Shortcuts to the main tasks. |
| Settings | Tabs: FTP, Directory, Configs, and Passwords. FTP holds host, remote folder, and user; Test checks the connection and lists the folder. Directory holds download and backup paths; Switch reselects the data root and saves it. Configs shows the current internal database. |
| Scheduling | Plan, schedule, run, compress, and the run log. |
| Report | Serial report. |
| Help | Tabs: Docs, License, About, and System Info. |

While the schedule is on, Run, Compress, Test, and Switch are unavailable. Stop the schedule first.

---

## Business rules

**Fetch window (schedule)**

- Run time after 08:00 and before 13:30 → that day `080000`–`133000`
- Other times → `133001`–`235959`

**Files**

- The upload name is fixed: `sndta.txt`. If the remote file exists, the app **deletes then uploads** (forced overwrite). The log and completion mail state this.
- Local backup: `yyyyMMddHHmm_task_sndta.txt` / `yyyyMMddHHmm_manual_sndta.txt`. Duplicates add `_1`, `_2` and do not overwrite.
- Compression: scheduled `yyyyMM_task.zip`; manual `yyyyMM_manual.zip`. Duplicates add a sequence number.

**Fixed-length row:** 107 characters, GB2312  
日付 8 · 出荷伝票番号 9 · 明細番号 3 · 品目コード 10 · 合計数量 7 · シリアルNO 7 · 箱の入り数 3 · 仕入先 20 · 品番テキスト 40

**Tables**

- When `Database:InitDb=true`, create only `Takt_Wpf_SerialTxt`, `Takt_Wpf_SerialTxt_OperLog`, and `Takt_Wpf_SerialTxt_FileLog`.
- The three business tables are not created or altered.

**Mail:** subject `[DB序列号-sndta.txt]`. A send failure does not roll back an uploaded file.

---

## Configuration

| File | Purpose |
|---|---|
| `appsettings.json` | `ConnectionStrings:Default` → `LeanSerial`; `Database:InitDb`; `Serial:FileName` |
| `SerialTxtFtpSetting.xml` | FTP host, port, user, encrypted password, and remote folder |
| `SerialTxtMail.xml` | SMTP + `/Root/Upload` completion and compression notices |
| `SerialTxtDirs.xml` | Runtime data root and `DownFile` / `BackFile` |

For development, copy `*.example.json` / `*.example.xml` to the real files and fill them in. Version and copyright come from `Directory.Build.props` in the repo root.

---

## Project layout

```
src/
├── Takt.Models          ← anemic entities (SqlSugar attributes) + DTOs/constants & seeds/enums/paging & utilities; repository & port interfaces, RBAC, config options
├── Takt.Infrastructure  ← SqlSugar context & schema, generic repository TaktRepository<T> (with transactions), config, Serilog logging, DPAPI crypto, FTP/Mail access
├── Takt.Services        ← use cases & interfaces: Auth/Biz service interfaces & implementations, FluentValidation, Mapster; coordinates ITaktRepository<T> without owning a DB connection
└── Takt.Serial          ← startup project (WinUI 3): windows/pages/controls, ViewModels (MVVM), commands/binding/navigation, localization, Hangfire scheduling; business via Services, connection test/password re-encrypt/config read-write reach Infrastructure directly
    └── Docs
        ├── Images/{language}/              ← screenshots shared by README and the guide
        └── Guides/{language}/index.html    ← in-app guide
```

Dependency direction: `Takt.Serial → Takt.Services → Takt.Models` and `Takt.Serial → Takt.Infrastructure → Takt.Models` (UI references both Services and Infrastructure).

---

## Development

Development machine: Windows 10.0.17763 or later.  
Target install version: Windows 10.0.17763 or later.

| Script | Purpose |
|---|---|
| `build.bat` | Check SDK / MSVC, then build |
| `startup.bat` | Run for development |
| `publish.bat` | Self-contained publish: .NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | Publish first, then build `-win-x86_64` and `-win-arm64` installers. Supports .NET 8 or later. |
| `tools\Capture-Window.ps1` | Capture a window to PNG |
| `tools\Capture-DocsScreenshots.ps1` | Start the app, refresh screenshots under `src\Takt.Serial\Docs\Images\{language}`, and sync them to output `Docs\Images` |

```text
.\package.bat
→ artifacts\setup\Takt.SerialTxt-{version}-win-x86_64.exe
→ artifacts\setup\Takt.SerialTxt-{version}-win-arm64.exe
```

Close this app before packaging so DLLs are not locked.  
Icon: `src\Takt.Serial\Assets\takt-serial.ico` (must match `SetupIconFile` in `setup\Takt.SerialTxt.iss`).

---

## Help

Open Help on the left pane:

- **Docs**: in-app guide. Loads `Docs\Guides\{language}\index.html`.
- **License**: proprietary license and copyright.
- **About**: product name, version, and developer. Includes Terms of Service and License status.
- **System Info**: current internal database.

---

## Screenshots

The in-app guide loads `src/Takt.Serial/Docs/Guides/{language}/index.html` for the current language. Screenshots live only in `src/Takt.Serial/Docs/Images/{language}/` and are shared by the guide and this README. Other language folders show the same pages with a different UI language: `zh-CN`, `en-US`, `ja-JP`, `zh-HK`.

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/en-US/ftp.png" alt="Settings → FTP" width="860" />
</p>

<p align="center"><em>Settings → FTP</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/en-US/dirs.png" alt="Settings → Directory" width="860" />
</p>

<p align="center"><em>Settings → Directory</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/en-US/system.png" alt="Help → System Info" width="860" />
</p>

<p align="center"><em>Help → System Info</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/en-US/schedule.png" alt="Scheduling" width="860" />
</p>

<p align="center"><em>Scheduling</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/en-US/report.png" alt="Report" width="860" />
</p>

<p align="center"><em>Report</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/en-US/perm.png" alt="Authentication" width="860" />
</p>

<p align="center"><em>Authentication</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/en-US/culture.png" alt="Localization" width="860" />
</p>

<p align="center"><em>Localization</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/en-US/help.png" alt="Docs" width="860" />
</p>

<p align="center"><em>Docs</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/en-US/license.png" alt="License" width="860" />
</p>

<p align="center"><em>License</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/en-US/about.png" alt="About" width="860" />
</p>

<p align="center"><em>About</em></p>

Refresh screenshots:

```powershell
.\tools\Capture-DocsScreenshots.ps1 -App SerialTxt
```

---

## License

| Item | Content |
|---|---|
| Project | Takt.SerialTxt |
| Product | Serial Data |
| Developer | Takt365 |
| Version | 0.1.0.0 |
| License | Proprietary software. Copying, modification, distribution, or other use without authorization is not allowed. |
| Copyright | Copyright (c) 2025-2026 Takt Technology Co., Ltd. All rights reserved. |

Keep the line on the customer's takt.
