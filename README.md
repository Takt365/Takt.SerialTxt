# 序号数据

<p align="center">
  <img src="src/Takt.Wpf/Assets/takt-serial.png" alt="序号数据" width="96" />
</p>

<p align="center"><strong>算节拍 · 调平衡 · 稳产线</strong></p>

从内部库 `LeanSerial` 展开出货序号，同步业务表，写出定长 `sndta.txt` 并上传 FTP。  
Windows 10.0.17763 或更高 · WinUI 3 · 自包含发布

工程名：**Takt.SerialTxt**　版本：**0.1.0.0**　开发者：**Takt365**

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/main.png" alt="主界面" width="860" />
</p>

<p align="center"><em>左侧：FTP服务器 / 工作目录 / 系统信息 / 定时任务；帮助在栏底</em></p>

[要点](#要点) ·
[安装](#安装) ·
[首次运行](#首次运行) ·
[日常使用](#日常使用) ·
[业务规则](#业务规则) ·
[配置](#配置) ·
[工程结构](#工程结构) ·
[开发与打包](#开发与打包) ·
[帮助](#帮助) ·
[截图](#截图) ·
[许可与致谢](#许可与致谢)

---

## 要点

### 定时可靠
每天 `12:00`、`22:00` 取数上传；每月 1 日 `00:00` 压缩备份。定时开启后手工操作自动锁定。

### 覆盖可追溯
远程 `sndta.txt` 已存在时先删再传；日志与完成邮件写明是否覆盖。

### 目录可切换
首次无记录时选择数据根；之后写入 `SerialTxtDirs.xml` 自动沿用，也可用「切换」重选。

---

## 安装

1. 运行 `Takt.SerialTxt-{版本}-win-x86_64.exe` 或 `Takt.SerialTxt-{版本}-win-arm64.exe`，或解压 `artifacts\publish\{tfm}\win-x86` / `win-x64` / `win-arm64` 后运行 `Takt.Wpf.exe`。
2. 确认安装目录已有：
   - `appsettings.json`（连接串）
   - `SerialTxtFtpSetting.xml`（FTP）
   - `SerialTxtMail.xml`（邮件）
3. FTP / 邮件密码须为 DPAPI 密文（`Takt.Dpapi\pwd` 生成），勿写明文。

目标安装版本：Windows 10.0.17763 或更高。安装程序先核对该机器已安装的 OS、架构、.NET Desktop Runtime 8.0 或更高、Visual C++ 可再发行组件；不匹配时提示当前版本、需要版本，以及如何安装和升级。

---

## 首次运行

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/login.png" alt="登录窗口" width="640" />
</p>

<p align="center"><em>登录窗：域用户、取消 / 登录</em></p>

1. 启动 → 登录（显示当前域用户）。
2. **无目录记录时**弹出选择数据根（起点：文档目录）。例如选 `C:\takt`，程序使用或创建：
   - `C:\takt\DownFile`（下载）
   - `C:\takt\BackFile`（备份）
   - 写入 `SerialTxtDirs.xml`；下次启动自动沿用，不再弹窗。
3. 进入主界面。

---

## 日常使用

| 按钮 | 作用 |
|------|------|
| FTP服务器 | 主机 / 远程目录 / 用户；「测试」测连接与列目录 |
| 工作目录 | 下载 / 备份路径；「切换」重选数据根并保存 |
| 系统信息 | 当前内部库 |
| 定时任务 | 执行计划、定时 / 执行 / 压缩与执行日志 |
| 帮助 | 左侧栏底部手风琴：文档 / 许可 / 关于 |

定时开启后：执行 / 压缩 / 测试 / 切换不可用，须先停定时。

---

## 业务规则

**取数窗口（定时）**

- 执行时刻在 08:00 之后且 13:30 之前 → 当天 `080000`–`133000`
- 其余时刻 → `133001`–`235959`

**文件**

- 上传固定名：`sndta.txt`；远程已存在则**先删再传**（强制覆盖），日志与完成邮件会写明
- 本地备份：`yyyyMMddHHmm_task_sndta.txt` / `yyyyMMddHHmm_manual_sndta.txt`；重名加 `_1`、`_2`，不覆盖
- 压缩：定时 `yyyyMM_task.zip`；手工 `yyyyMM_manual.zip`；重名加序号

**定长行**：107 字符，GB2312  
日付 8 · 出荷伝票番号 9 · 明細番号 3 · 品目コード 10 · 合計数量 7 · シリアルNO 7 · 箱の入り数 3 · 仕入先 20 · 品番テキスト 40

**库表**

- `Database:InitDb=true` 时只建：`Takt_Wpf_SerialTxt`、`Takt_Wpf_SerialTxt_OperLog`、`Takt_Wpf_SerialTxt_FileLog`
- 不建、不改业务三表

**邮件**：主题品牌 `[DTA IT部 - DB成品序列号]`；发送失败不回滚已上传文件。

---

## 配置

| 文件 | 用途 |
|------|------|
| `appsettings.json` | `ConnectionStrings:Default` → `LeanSerial`；`Database:InitDb`；`Serial:FileName` |
| `SerialTxtFtpSetting.xml` | FTP 主机 / 端口 / 用户 / 密文密码 / 远端目录 |
| `SerialTxtMail.xml` | SMTP + `/Root/Upload` 完成与压缩通知 |
| `SerialTxtDirs.xml` | 运行期：数据根与 DownFile / BackFile |

开发时从 `*.example.json` / `*.example.xml` 复制为真实文件后填写。版本与版权以根目录 `Directory.Build.props` 为准。

---

## 工程结构

```
src/
├── Takt.Models
├── Takt.Infrastructure
├── Takt.Services
└── Takt.Wpf          ← 启动项目
    └── Docs
        ├── Images/{语言}/     ← README 与手册共用截图
        └── Guides/{语言}/index.html ← 应用内手册
```

---

## 开发与打包

开发机需：Windows 10.0.17763 或更高。  
目标安装版本：Windows 10.0.17763 或更高。

| 脚本 | 作用 |
|------|------|
| `build.bat` | 检查 SDK / MSVC 后编译 |
| `startup.bat` | 开发运行 |
| `publish.bat` | 自包含发布 .NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先 publish，再打出 `-win-x86_64` 与 `-win-arm64` 两个安装包，支持 .NET 8 及以上 |
| `tools\Capture-Window.ps1` | 捕获指定窗口到 PNG |
| `tools\Capture-DocsScreenshots.ps1` | 启动程序并更新 `src\Takt.Wpf\Docs\Images\{语言}` 下各页截图，并同步到输出目录 `Docs\Images` |

```text
.\package.bat
→ artifacts\setup\Takt.SerialTxt-{版本}-win-x86_64.exe
→ artifacts\setup\Takt.SerialTxt-{版本}-win-arm64.exe
```

打包前请关闭正在运行的本程序，避免 DLL 锁定。  
图标：`src\Takt.Wpf\Assets\takt-serial.ico`（须与 `setup\Takt.SerialTxt.iss` 中 `SetupIconFile` 一致）。

---

## 帮助

左侧栏底部「帮助」手风琴展开后：

- **文档**：应用内手册窗，加载 `Docs\Guides\{语言}\index.html`
- **许可**：专有许可与版权说明
- **关于**：产品名、版本、开发者；内含「服务条款」「许可状态」

---

## 截图

应用内手册按当前语言加载 `src/Takt.Wpf/Docs/Guides/{语言}/index.html`。截图只放在 `src/Takt.Wpf/Docs/Images/{语言}/`，手册与 README 共用这一份。其余语言目录内容相同、界面语言不同。

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/login.png" alt="登录窗口" width="640" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/main.png" alt="主界面" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/ftp.png" alt="FTP服务器" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/dirs.png" alt="工作目录" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/system.png" alt="系统信息" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/schedule.png" alt="定时任务" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/report.png" alt="序号报表" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/perm.png" alt="身份认证" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/language.png" alt="本地化" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/help.png" alt="查看文档" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/license.png" alt="查看许可" width="860" />
</p>

<p align="center">
  <img src="src/Takt.Wpf/Docs/Images/zh-CN/about.png" alt="关于" width="860" />
</p>

| 文件 | 说明 |
|------|------|
| `src/Takt.Wpf/Assets/takt-serial.png` | 产品图标 |
| `src/Takt.Wpf/Docs/Images/{语言}/login.png` | 登录窗口 |
| `src/Takt.Wpf/Docs/Images/{语言}/main.png` | 主界面 |
| `src/Takt.Wpf/Docs/Images/{语言}/ftp.png` | FTP服务器 |
| `src/Takt.Wpf/Docs/Images/{语言}/dirs.png` | 工作目录 |
| `src/Takt.Wpf/Docs/Images/{语言}/system.png` | 系统信息 |
| `src/Takt.Wpf/Docs/Images/{语言}/schedule.png` | 定时任务 |
| `src/Takt.Wpf/Docs/Images/{语言}/report.png` | 序号报表 |
| `src/Takt.Wpf/Docs/Images/{语言}/perm.png` | 身份认证 |
| `src/Takt.Wpf/Docs/Images/{语言}/language.png` | 本地化 |
| `src/Takt.Wpf/Docs/Images/{语言}/help.png` | 查看文档 |
| `src/Takt.Wpf/Docs/Images/{语言}/license.png` | 查看许可 |
| `src/Takt.Wpf/Docs/Images/{语言}/about.png` | 关于 |

语言目录：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

更新截图：

```powershell
.\tools\Capture-DocsScreenshots.ps1 -App SerialTxt
```

---

## 许可与致谢

| 项 | 内容 |
|----|------|
| 项目名称 | Takt.SerialTxt |
| 产品名称 | 序号数据 |
| 开发者 | Takt365 |
| 版本号 | 0.1.0.0 |
| 许可 | 专有软件。未经授权不得复制、修改、分发或用于其他用途。 |
| 版权 | Copyright (c) 2025-2026 节拍科技有限公司。保留所有权利。 |

口号：让产线，踩准客户的节拍。
