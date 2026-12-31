# 序号数据

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Serial/Assets/takt-serial.png" alt="序号数据" width="96" />
</p>

<p align="center"><strong>算节拍 · 调平衡 · 稳产线</strong></p>

从内部库 `LeanSerial` 展开出货序号，同步业务表，写出定长 `sndta.txt` 并上传 FTP。

Windows 10.0.17763 或更高 · WinUI 3 · 自包含发布

> [!NOTE]
> 工程 **Takt.SerialTxt** · 版本 **0.1.0.1** · 开发者 **Takt365**。
> FTP 与邮件密码必须是 DPAPI 密文，不要写明文。

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-CN/main.png" alt="主界面" width="860" />
</p>

<p align="center"><em>主界面。左侧：主页、系统设置、定时任务、报表、身份认证、本地化、系统日志、系统帮助。</em></p>

[要点](#要点) ·
[安装](#安装) ·
[首次运行](#首次运行) ·
[日常使用](#日常使用) ·
[业务规则](#业务规则) ·
[配置](#配置) ·
[工程结构](#工程结构) ·
[开发](#开发) ·
[帮助](#帮助) ·
[截图](#截图) ·
[许可](#许可)

---

## 要点

### 定时可一直开着
每天 `12:00`、`22:00` 取数上传。每月 1 日 `00:00` 压缩备份。定时开启后，手工操作自动锁定。

### 覆盖可追溯
远程 `sndta.txt` 已存在时先删再传。日志与完成邮件写明是否覆盖。

### 目录可切换
首次没有记录时选择数据根。选择写入 `SerialTxtDirs.xml`，之后自动沿用。也可用「切换」重选。

---

## 安装

1. 运行 `Takt.SerialTxt-{版本}-win-x86_64.exe` 或 `Takt.SerialTxt-{版本}-win-arm64.exe`。也可以解压 `artifacts\publish\{tfm}\win-x86`、`win-x64` 或 `win-arm64` 后运行 `Takt.Serial.exe`。
2. 确认安装目录已有：
   - `appsettings.json`（连接串）
   - `SerialTxtFtpSetting.xml`（FTP）
   - `SerialTxtMail.xml`（邮件）

安装程序先核对本机 OS、架构、.NET Desktop Runtime 8.0 或更高、Visual C++ 可再发行组件。不匹配时提示当前版本、需要版本，以及如何安装和升级。

---

## 首次运行

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-CN/login.png" alt="登录窗口" width="640" />
</p>

<p align="center"><em>登录窗：当前域用户，取消 / 登录。</em></p>

1. 启动程序并登录。窗口显示当前域用户。
2. **没有目录记录时**选择数据根。选择器从「文档」开始。例如选 `C:\takt`。程序使用或创建：
   - `C:\takt\DownFile`（下载）
   - `C:\takt\BackFile`（备份）
   - 写入 `SerialTxtDirs.xml`。下次启动自动沿用，不再弹窗。
3. 进入主界面。

---

## 日常使用

| 页面 | 作用 |
|---|---|
| 主页 | 常用任务入口。 |
| 系统设置 | 分页：FTP服务器、工作目录、系统参数、密码管理。FTP服务器填写主机、远程目录、用户；「测试」检查连接并列出目录。工作目录是下载与备份路径；「切换」重选数据根并保存。系统参数显示当前内部库。 |
| 定时任务 | 执行计划、定时、执行、压缩与执行日志。 |
| 报表 | 序号报表。 |
| 系统帮助 | 分页：文档、许可、关于、系统信息。 |

定时开启后，执行、压缩、测试、切换不可用。须先停定时。

---

## 业务规则

**取数窗口（定时）**

- 执行时刻在 08:00 之后且 13:30 之前 → 当天 `080000`–`133000`
- 其余时刻 → `133001`–`235959`

**文件**

- 上传固定名：`sndta.txt`。远程已存在则**先删再传**（强制覆盖）。日志与完成邮件会写明。
- 本地备份：`yyyyMMddHHmm_task_sndta.txt` / `yyyyMMddHHmm_manual_sndta.txt`。重名加 `_1`、`_2`，不覆盖。
- 压缩：定时 `yyyyMM_task.zip`；手工 `yyyyMM_manual.zip`。重名加序号。

**定长行：** 107 字符，GB2312  
日付 8 · 出荷伝票番号 9 · 明細番号 3 · 品目コード 10 · 合計数量 7 · シリアルNO 7 · 箱の入り数 3 · 仕入先 20 · 品番テキスト 40

**库表**

- `Database:InitDb=true` 时只建：`Takt_Wpf_SerialTxt`、`Takt_Wpf_SerialTxt_OperLog`、`Takt_Wpf_SerialTxt_FileLog`。
- 不建、不改业务三表。

**邮件：** 主题 `[DB序列号-sndta.txt]`。发送失败不回滚已上传文件。

---

## 配置

| 文件 | 用途 |
|---|---|
| `appsettings.json` | `ConnectionStrings:Default` → `LeanSerial`；`Database:InitDb`；`Serial:FileName` |
| `SerialTxtFtpSetting.xml` | FTP 主机、端口、用户、密文密码、远端目录 |
| `SerialTxtMail.xml` | SMTP + `/Root/Upload` 完成与压缩通知 |
| `SerialTxtDirs.xml` | 运行期数据根与 `DownFile` / `BackFile` |

开发时从 `*.example.json` / `*.example.xml` 复制为真实文件后填写。版本与版权以根目录 `Directory.Build.props` 为准。

---

## 工程结构

```
src/
├── Takt.Models          ← 贫血实体（SqlSugar 特性）+ Dto/常量与种子/枚举/分页与通用工具；仓储与端口接口、RBAC、配置选项
├── Takt.Infrastructure  ← SqlSugar 上下文与建表、通用仓储 TaktRepository<T>（含事务）、配置、Serilog 日志、DPAPI 加密、FTP/Mail 访问
├── Takt.Services        ← 业务用例与接口：Auth/Biz 服务接口与实现、FluentValidation 校验、Mapster 映射；注入 ITaktRepository<T> 协调仓储，不持数据库连接
└── Takt.Serial          ← 启动项目（WinUI 3）：窗口/页面/控件、ViewModel(MVVM)、命令/绑定/导航、本地化、Hangfire 调度；业务走 Services，连接测试/密码重加密/配置读写直达 Infrastructure
    └── Docs
        ├── Images/{语言}/              ← README 与手册共用截图
        └── Guides/{语言}/index.html    ← 应用内手册
```

依赖方向：`Takt.Serial → Takt.Services → Takt.Models`、`Takt.Serial → Takt.Infrastructure → Takt.Models`（UI 同时引用 Services 与 Infrastructure）。

---

## 开发

开发机：Windows 10.0.17763 或更高。  
目标安装版本：Windows 10.0.17763 或更高。

| 脚本 | 作用 |
|---|---|
| `build.bat` | 检查 SDK / MSVC 后编译 |
| `startup.bat` | 开发运行 |
| `publish.bat` | 自包含发布：.NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先发布，再打出 `-win-x86_64` 与 `-win-arm64` 两个安装包。支持 .NET 8 及以上。 |
| `tools\Capture-Window.ps1` | 捕获指定窗口到 PNG |
| `tools\Capture-DocsScreenshots.ps1` | 启动程序，更新 `src\Takt.Serial\Docs\Images\{语言}` 下各页截图，并同步到输出目录 `Docs\Images` |

```text
.\package.bat
→ artifacts\setup\Takt.SerialTxt-{版本}-win-x86_64.exe
→ artifacts\setup\Takt.SerialTxt-{版本}-win-arm64.exe
```

打包前请关闭正在运行的本程序，避免 DLL 锁定。  
图标：`src\Takt.Serial\Assets\takt-serial.ico`（须与 `setup\Takt.SerialTxt.iss` 中 `SetupIconFile` 一致）。

---

## 帮助

打开左侧「系统帮助」：

- **文档**：应用内手册，加载 `Docs\Guides\{语言}\index.html`。
- **许可**：专有许可与版权说明。
- **关于**：产品名、版本、开发者。内含「服务条款」「许可状态」。
- **系统信息**：当前内部库。

---

## 截图

应用内手册按当前语言加载 `src/Takt.Serial/Docs/Guides/{语言}/index.html`。截图只放在 `src/Takt.Serial/Docs/Images/{语言}/`，手册与本 README 共用这一份。其余语言目录内容相同、界面语言不同：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-CN/ftp.png" alt="FTP服务器" width="860" />
</p>

<p align="center"><em>系统设置 → FTP服务器</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-CN/dirs.png" alt="工作目录" width="860" />
</p>

<p align="center"><em>系统设置 → 工作目录</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-CN/system.png" alt="系统信息" width="860" />
</p>

<p align="center"><em>系统帮助 → 系统信息</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-CN/schedule.png" alt="定时任务" width="860" />
</p>

<p align="center"><em>定时任务</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-CN/report.png" alt="序号报表" width="860" />
</p>

<p align="center"><em>报表</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-CN/perm.png" alt="身份认证" width="860" />
</p>

<p align="center"><em>身份认证</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-CN/culture.png" alt="本地化" width="860" />
</p>

<p align="center"><em>本地化</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-CN/help.png" alt="文档" width="860" />
</p>

<p align="center"><em>文档</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-CN/license.png" alt="许可" width="860" />
</p>

<p align="center"><em>许可</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/zh-CN/about.png" alt="关于" width="860" />
</p>

<p align="center"><em>关于</em></p>

更新截图：

```powershell
.\tools\Capture-DocsScreenshots.ps1 -App SerialTxt
```

---

## 许可

| 项 | 内容 |
|---|---|
| 项目名称 | Takt.SerialTxt |
| 产品名称 | 序号数据 |
| 开发者 | Takt365 |
| 版本号 | 0.1.0.1 |
| 许可 | 专有软件。未经授权不得复制、修改、分发或用于其他用途。 |
| 版权 | Copyright (c) 2025-2026 节拍科技有限公司。保留所有权利。 |

让产线，踩准客户的节拍。
