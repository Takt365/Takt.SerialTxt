# 序號數據

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Serial/Assets/takt-serial.png" alt="序號數據" width="96" />
</p>

<p align="center"><strong>算節拍 · 調平衡 · 穩產線</strong></p>

從內部資料庫 `LeanSerial` 展開出貨序號，同步業務表，寫出定長 `sndta.txt` 並上傳 FTP。

Windows 10.0.17763 或更高 · WinUI 3 · 自包含發佈

> [!NOTE]
> 工程 **Takt.SerialTxt** · 版本 **0.1.0.1** · 開發者 **Takt365**。
> FTP 與郵件密碼必須是 DPAPI 密文，不要寫明文。

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-HK/main.png" alt="主介面" width="860" />
</p>

<p align="center"><em>主介面。左側：主頁、系統設定、定時任務、報表、身份認證、本地化、系統日誌、系統幫助。</em></p>

[要點](#要點) ·
[安裝](#安裝) ·
[首次執行](#首次執行) ·
[日常使用](#日常使用) ·
[業務規則](#業務規則) ·
[設定](#設定) ·
[工程結構](#工程結構) ·
[開發](#開發) ·
[幫助](#幫助) ·
[截圖](#截圖) ·
[許可](#許可)

---

## 要點

### 定時可一直開著
每天 `12:00`、`22:00` 取數上傳。每月 1 日 `00:00` 壓縮備份。定時開啟後，手工操作自動鎖定。

### 覆蓋可追溯
遠端 `sndta.txt` 已存在時先刪再傳。日誌與完成郵件寫明是否覆蓋。

### 目錄可切換
首次沒有記錄時選擇資料根。選擇寫入 `SerialTxtDirs.xml`，之後自動沿用。也可用「切換」重選。

---

## 安裝

1. 執行 `Takt.SerialTxt-{版本}-win-x86_64.exe` 或 `Takt.SerialTxt-{版本}-win-arm64.exe`。也可以解壓 `artifacts\publish\{tfm}\win-x86`、`win-x64` 或 `win-arm64` 後執行 `Takt.Serial.exe`。
2. 確認安裝目錄已有：
   - `appsettings.json`（連接串）
   - `SerialTxtFtpSetting.xml`（FTP）
   - `SerialTxtMail.xml`（郵件）

安裝程式先核對本機 OS、架構、.NET Desktop Runtime 8.0 或更高、Visual C++ 可再發行元件。不匹配時提示目前版本、需要版本，以及如何安裝和升級。

---

## 首次執行

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-HK/login.png" alt="登入視窗" width="640" />
</p>

<p align="center"><em>登入窗：目前網域使用者，取消 / 登入。</em></p>

1. 啟動程式並登入。視窗顯示目前網域使用者。
2. **沒有目錄記錄時**選擇資料根。選擇器從「文件」開始。例如選 `C:\takt`。程式使用或建立：
   - `C:\takt\DownFile`（下載）
   - `C:\takt\BackFile`（備份）
   - 寫入 `SerialTxtDirs.xml`。下次啟動自動沿用，不再彈窗。
3. 進入主介面。

---

## 日常使用

| 頁面 | 作用 |
|---|---|
| 主頁 | 常用任務入口。 |
| 系統設定 | 分頁：FTP伺服器、工作目錄、系統參數、密碼管理。FTP伺服器填寫主機、遠端目錄、使用者；「測試」檢查連線並列出目錄。工作目錄是下載與備份路徑；「切換」重選資料根並儲存。系統參數顯示目前內部資料庫。 |
| 定時任務 | 執行計劃、定時、執行、壓縮與執行日誌。 |
| 報表 | 序號報表。 |
| 系統幫助 | 分頁：文件、許可、關於、系統資訊。 |

定時開啟後，執行、壓縮、測試、切換不可用。須先停定時。

---

## 業務規則

**取數窗口（定時）**

- 執行時刻在 08:00 之後且 13:30 之前 → 當天 `080000`–`133000`
- 其餘時刻 → `133001`–`235959`

**檔案**

- 上傳固定名：`sndta.txt`。遠端已存在則**先刪再傳**（強制覆蓋）。日誌與完成郵件會寫明。
- 本機備份：`yyyyMMddHHmm_task_sndta.txt` / `yyyyMMddHHmm_manual_sndta.txt`。重名加 `_1`、`_2`，不覆蓋。
- 壓縮：定時 `yyyyMM_task.zip`；手工 `yyyyMM_manual.zip`。重名加序號。

**定長行：** 107 字元，GB2312  
日付 8 · 出荷伝票番号 9 · 明細番号 3 · 品目コード 10 · 合計数量 7 · シリアルNO 7 · 箱の入り数 3 · 仕入先 20 · 品番テキスト 40

**資料庫表**

- `Database:InitDb=true` 時只建：`Takt_Wpf_SerialTxt`、`Takt_Wpf_SerialTxt_OperLog`、`Takt_Wpf_SerialTxt_FileLog`。
- 不建、不改業務三表。

**郵件：** 主題 `[DB序列号-sndta.txt]`。傳送失敗不回滾已上傳檔案。

---

## 設定

| 檔案 | 用途 |
|---|---|
| `appsettings.json` | `ConnectionStrings:Default` → `LeanSerial`；`Database:InitDb`；`Serial:FileName` |
| `SerialTxtFtpSetting.xml` | FTP 主機、連接埠、使用者、密文密碼、遠端目錄 |
| `SerialTxtMail.xml` | SMTP + `/Root/Upload` 完成與壓縮通知 |
| `SerialTxtDirs.xml` | 執行期資料根與 `DownFile` / `BackFile` |

開發時從 `*.example.json` / `*.example.xml` 複製為真實檔案後填寫。版本與版權以根目錄 `Directory.Build.props` 為準。

---

## 工程結構

```
src/
├── Takt.Models          ← 貧血實體（SqlSugar 特性）+ Dto/常數與種子/列舉/分頁與通用工具；倉儲與連接埠介面、RBAC、設定選項
├── Takt.Infrastructure  ← SqlSugar 內容與建表、通用倉儲 TaktRepository<T>（含事務）、設定、Serilog 記錄、DPAPI 加密、FTP/Mail 存取
├── Takt.Services        ← 業務用例與介面：Auth/Biz 服務介面與實作、FluentValidation 驗證、Mapster 對應；注入 ITaktRepository<T> 協調倉儲，不持資料庫連線
└── Takt.Serial          ← 啟動專案（WinUI 3）：視窗/頁面/控制項、ViewModel(MVVM)、命令/繫結/導覽、本地化、Hangfire 排程；業務走 Services，連線測試/密碼重加密/設定讀寫直達 Infrastructure
    └── Docs
        ├── Images/{語言}/              ← README 與手冊共用截圖
        └── Guides/{語言}/index.html    ← 應用內手冊
```

依賴方向：`Takt.Serial → Takt.Services → Takt.Models`、`Takt.Serial → Takt.Infrastructure → Takt.Models`（UI 同時引用 Services 與 Infrastructure）。

---

## 開發

開發機：Windows 10.0.17763 或更高。  
目標安裝版本：Windows 10.0.17763 或更高。

| 指令碼 | 作用 |
|---|---|
| `build.bat` | 檢查 SDK / MSVC 後編譯 |
| `startup.bat` | 開發執行 |
| `publish.bat` | 自包含發佈：.NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先發佈，再打出 `-win-x86_64` 與 `-win-arm64` 兩個安裝包。支援 .NET 8 及以上。 |
| `tools\Capture-Window.ps1` | 擷取指定視窗到 PNG |
| `tools\Capture-DocsScreenshots.ps1` | 啟動程式，更新 `src\Takt.Serial\Docs\Images\{語言}` 下各頁截圖，並同步到輸出目錄 `Docs\Images` |

```text
.\package.bat
→ artifacts\setup\Takt.SerialTxt-{版本}-win-x86_64.exe
→ artifacts\setup\Takt.SerialTxt-{版本}-win-arm64.exe
```

打包前請關閉正在執行的本程式，避免 DLL 鎖定。  
圖示：`src\Takt.Serial\Assets\takt-serial.ico`（須與 `setup\Takt.SerialTxt.iss` 中 `SetupIconFile` 一致）。

---

## 幫助

打開左側「系統幫助」：

- **文件**：應用內手冊，載入 `Docs\Guides\{語言}\index.html`。
- **許可**：專有許可與版權說明。
- **關於**：產品名、版本、開發者。內含「服務條款」「許可狀態」。
- **系統資訊**：目前內部資料庫。

---

## 截圖

應用內手冊按目前語言載入 `src/Takt.Serial/Docs/Guides/{語言}/index.html`。截圖只放在 `src/Takt.Serial/Docs/Images/{語言}/`，手冊與本 README 共用這一份。其餘語言目錄內容相同、介面語言不同：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-HK/ftp.png" alt="FTP伺服器" width="860" />
</p>

<p align="center"><em>系統設定 → FTP伺服器</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-HK/dirs.png" alt="工作目錄" width="860" />
</p>

<p align="center"><em>系統設定 → 工作目錄</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-HK/system.png" alt="系統資訊" width="860" />
</p>

<p align="center"><em>系統幫助 → 系統資訊</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-HK/schedule.png" alt="定時任務" width="860" />
</p>

<p align="center"><em>定時任務</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-HK/report.png" alt="序號報表" width="860" />
</p>

<p align="center"><em>報表</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-HK/perm.png" alt="身份認證" width="860" />
</p>

<p align="center"><em>身份認證</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-HK/culture.png" alt="本地化" width="860" />
</p>

<p align="center"><em>本地化</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-HK/help.png" alt="文件" width="860" />
</p>

<p align="center"><em>文件</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-HK/license.png" alt="許可" width="860" />
</p>

<p align="center"><em>許可</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-HK/about.png" alt="關於" width="860" />
</p>

<p align="center"><em>關於</em></p>

更新截圖：

```powershell
.\tools\Capture-DocsScreenshots.ps1 -App SerialTxt
```

---

## 許可

| 項 | 內容 |
|---|---|
| 專案名稱 | Takt.SerialTxt |
| 產品名稱 | 序號數據 |
| 開發者 | Takt365 |
| 版本號 | 0.1.0.1 |
| 許可 | 專有軟體。未經授權不得複製、修改、分發或用於其他用途。 |
| 版權 | Copyright (c) 2025-2026 節拍科技有限公司。保留所有權利。 |

讓產線，踩準客戶的節拍。
