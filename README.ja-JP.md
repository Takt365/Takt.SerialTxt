# シリアルデータ

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Serial/Assets/takt-serial.png" alt="シリアルデータ" width="96" />
</p>

<p align="center"><strong>タクトを算出 · バランスを調整 · 生産ラインを安定化</strong></p>

内部データベース `LeanSerial` から出荷番号を展開し、業務テーブルを同期し、固定長 `sndta.txt` を書き出して FTP へアップロードします。

Windows 10.0.17763 以降 · WinUI 3 · 自己完結発行

> [!NOTE]
> プロジェクト **Takt.SerialTxt** · バージョン **0.1.0.0** · 開発者 **Takt365**。
> FTP とメールのパスワードは DPAPI 暗号文とし、平文は書かないでください。

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/ja-JP/main.png" alt="メイン画面" width="860" />
</p>

<p align="center"><em>メイン画面。左側：ホーム、設定、スケジュール、レポート、ユーザー認証、ローカライズ、ログ、ヘルプ。</em></p>

[要点](#要点) ·
[インストール](#インストール) ·
[初回起動](#初回起動) ·
[日常操作](#日常操作) ·
[業務ルール](#業務ルール) ·
[設定](#設定) ·
[プロジェクト構成](#プロジェクト構成) ·
[開発](#開発) ·
[ヘルプ](#ヘルプ) ·
[スクリーンショット](#スクリーンショット) ·
[ライセンス](#ライセンス)

---

## 要点

### スケジュールを付けたまま使える
毎日 `12:00`、`22:00` に取得してアップロードします。毎月 1 日 `00:00` にバックアップを圧縮します。スケジュール開始後は手動操作を自動ロックします。

### 上書きを追跡できる
リモートの `sndta.txt` が既にある場合は削除してから送信します。ログと完了メールに上書き有無を書きます。

### フォルダーを切り替えられる
初回で記録がないときはデータルートを選びます。選択は `SerialTxtDirs.xml` に書き込み、あとで自動で引き継ぎます。「切替」で選び直せます。

---

## インストール

1. `Takt.SerialTxt-{バージョン}-win-x86_64.exe` または `Takt.SerialTxt-{バージョン}-win-arm64.exe` を実行します。`artifacts\publish\{tfm}\win-x86`、`win-x64`、`win-arm64` を展開して `Takt.Serial.exe` を実行することもできます。
2. インストールフォルダーに次があることを確認します。
   - `appsettings.json`（接続文字列）
   - `SerialTxtFtpSetting.xml`（FTP）
   - `SerialTxtMail.xml`（メール）

セットアップは先に、本機の OS、アーキテクチャ、.NET Desktop Runtime 8.0 以降、Visual C++ 再頒布可能パッケージを確認します。一致しない場合は、現在のバージョン、必要なバージョン、インストールとアップグレード方法を表示します。

---

## 初回起動

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/ja-JP/login.png" alt="ログイン画面" width="640" />
</p>

<p align="center"><em>ログイン画面：現在のドメインユーザー、キャンセル / ログイン。</em></p>

1. アプリを起動してログインします。画面は現在のドメインユーザーを表示します。
2. **フォルダー記録がないとき**、データルートを選びます。選択画面はドキュメントから始まります。例：`C:\takt`。アプリは次を使用または作成します。
   - `C:\takt\DownFile`（ダウンロード）
   - `C:\takt\BackFile`（バックアップ）
   - `SerialTxtDirs.xml` に書き込みます。次回起動は自動で引き継ぎ、再度出しません。
3. メイン画面に入ります。

---

## 日常操作

| 画面 | 役割 |
|---|---|
| ホーム | よく使う作業への入口。 |
| 設定 | タブ：FTP サーバー、フォルダ、構成、パスワード。FTP サーバーはホスト、リモートフォルダー、ユーザー。「テスト」で接続とフォルダー一覧を確認します。フォルダはダウンロードとバックアップのパス。「切替」でデータルートを選び直して保存します。構成は現在の内部データベースを表示します。 |
| スケジュール | 実行計画、スケジュール、実行、圧縮と実行ログ。 |
| レポート | 番号レポート。 |
| ヘルプ | タブ：ドキュメント、ライセンス、バージョン情報、システム情報。 |

スケジュール開始後は、実行、圧縮、テスト、切替が使えません。先にスケジュールを停止してください。

---

## 業務ルール

**取得ウィンドウ（スケジュール）**

- 実行時刻が 08:00 より後かつ 13:30 より前 → 当日 `080000`–`133000`
- それ以外 → `133001`–`235959`

**ファイル**

- アップロード固定名：`sndta.txt`。リモートに既にある場合は**削除してから送信**（強制上書き）。ログと完了メールに明記します。
- ローカルバックアップ：`yyyyMMddHHmm_task_sndta.txt` / `yyyyMMddHHmm_manual_sndta.txt`。重複は `_1`、`_2` を付け、上書きしません。
- 圧縮：スケジュール `yyyyMM_task.zip`。手動 `yyyyMM_manual.zip`。重複は連番を付けます。

**固定長行：** 107 文字、GB2312  
日付 8 · 出荷伝票番号 9 · 明細番号 3 · 品目コード 10 · 合計数量 7 · シリアルNO 7 · 箱の入り数 3 · 仕入先 20 · 品番テキスト 40

**テーブル**

- `Database:InitDb=true` のとき作成するのは `Takt_Wpf_SerialTxt`、`Takt_Wpf_SerialTxt_OperLog`、`Takt_Wpf_SerialTxt_FileLog` だけです。
- 業務の 3 テーブルは作成も変更もしません。

**メール：** 件名 `[DB序列号-sndta.txt]`。送信失敗でもアップロード済みファイルはロールバックしません。

---

## 設定

| ファイル | 用途 |
|---|---|
| `appsettings.json` | `ConnectionStrings:Default` → `LeanSerial`。`Database:InitDb`。`Serial:FileName` |
| `SerialTxtFtpSetting.xml` | FTP ホスト、ポート、ユーザー、暗号文パスワード、リモートフォルダー |
| `SerialTxtMail.xml` | SMTP + `/Root/Upload` 完了と圧縮通知 |
| `SerialTxtDirs.xml` | 実行時のデータルートと `DownFile` / `BackFile` |

開発時は `*.example.json` / `*.example.xml` を実ファイルへコピーして記入します。バージョンと著作権はルートの `Directory.Build.props` に従います。

---

## プロジェクト構成

```
src/
├── Takt.Models          ← 貧血エンティティ（SqlSugar 属性）+ Dto/定数とシード/列挙/ページングと共通ユーティリティ；リポジトリとポートインターフェース、RBAC、設定オプション
├── Takt.Infrastructure  ← SqlSugar コンテキストとテーブル作成、汎用リポジトリ TaktRepository<T>（トランザクション含む）、設定、Serilog ログ、DPAPI 暗号化、FTP/Mail アクセス
├── Takt.Services        ← 業務ユースケースとインターフェース：Auth/Biz サービスインターフェースと実装、FluentValidation、Mapster；ITaktRepository<T> を注入してリポジトリを調整（DB 接続は持たない）
└── Takt.Serial          ← 起動プロジェクト（WinUI 3）：ウィンドウ/ページ/コントロール、ViewModel(MVVM)、コマンド/バインディング/ナビゲーション、ローカライズ、Hangfire スケジュール；業務は Services 経由、接続テスト/パスワード再暗号化/設定読書きは Infrastructure を直接使用
    └── Docs
        ├── Images/{言語}/              ← README とマニュアル共用のスクリーンショット
        └── Guides/{言語}/index.html    ← アプリ内マニュアル
```

依存方向：`Takt.Serial → Takt.Services → Takt.Models`、`Takt.Serial → Takt.Infrastructure → Takt.Models`（UI は Services と Infrastructure の両方を参照）。

---

## 開発

開発機：Windows 10.0.17763 以降。  
対象インストールバージョン：Windows 10.0.17763 以降。

| スクリプト | 役割 |
|---|---|
| `build.bat` | SDK / MSVC を確認してコンパイル |
| `startup.bat` | 開発実行 |
| `publish.bat` | 自己完結発行：.NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先に発行し、`-win-x86_64` と `-win-arm64` の 2 つのインストーラーを作成。.NET 8 以降対応。 |
| `tools\Capture-Window.ps1` | 指定ウィンドウを PNG に保存 |
| `tools\Capture-DocsScreenshots.ps1` | アプリを起動し、`src\Takt.Serial\Docs\Images\{言語}` の各画面を更新して出力先 `Docs\Images` へ同期 |

```text
.\package.bat
→ artifacts\setup\Takt.SerialTxt-{バージョン}-win-x86_64.exe
→ artifacts\setup\Takt.SerialTxt-{バージョン}-win-arm64.exe
```

パッケージ前に実行中の本アプリを終了し、DLL ロックを避けてください。  
アイコン：`src\Takt.Serial\Assets\takt-serial.ico`（`setup\Takt.SerialTxt.iss` の `SetupIconFile` と一致させる）。

---

## ヘルプ

左側の「ヘルプ」を開きます。

- **ドキュメント**：アプリ内マニュアル。`Docs\Guides\{言語}\index.html` を読み込みます。
- **ライセンス**：専有ライセンスと著作権の説明。
- **バージョン情報**：製品名、バージョン、開発者。「利用規約」「ライセンス状態」を含みます。
- **システム情報**：現在の内部データベース。

---

## スクリーンショット

アプリ内マニュアルは現在の言語で `src/Takt.Serial/Docs/Guides/{言語}/index.html` を読み込みます。スクリーンショットは `src/Takt.Serial/Docs/Images/{言語}/` だけに置き、マニュアルと本 README で共用します。他言語フォルダーは内容が同じで、画面言語だけが異なります：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/ja-JP/ftp.png" alt="FTPサーバー" width="860" />
</p>

<p align="center"><em>設定 → FTP サーバー</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/ja-JP/dirs.png" alt="作業フォルダー" width="860" />
</p>

<p align="center"><em>設定 → フォルダ</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/ja-JP/system.png" alt="システム情報" width="860" />
</p>

<p align="center"><em>ヘルプ → システム情報</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/ja-JP/schedule.png" alt="スケジュール" width="860" />
</p>

<p align="center"><em>スケジュール</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/ja-JP/report.png" alt="番号レポート" width="860" />
</p>

<p align="center"><em>レポート</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/ja-JP/perm.png" alt="認証" width="860" />
</p>

<p align="center"><em>認証</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/ja-JP/culture.png" alt="ローカライズ" width="860" />
</p>

<p align="center"><em>ローカライズ</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/ja-JP/help.png" alt="ドキュメント" width="860" />
</p>

<p align="center"><em>ドキュメント</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/ja-JP/license.png" alt="ライセンス" width="860" />
</p>

<p align="center"><em>ライセンス</em></p>

<p align="center">
  <img src="src/Takt.Serial/Docs/Images/ja-JP/about.png" alt="バージョン情報" width="860" />
</p>

<p align="center"><em>バージョン情報</em></p>

スクリーンショット更新：

```powershell
.\tools\Capture-DocsScreenshots.ps1 -App SerialTxt
```

---

## ライセンス

| 項目 | 内容 |
|---|---|
| プロジェクト名 | Takt.SerialTxt |
| 製品名 | シリアルデータ |
| 開発者 | Takt365 |
| バージョン | 0.1.0.0 |
| ライセンス | 専有ソフトウェア。許可なく複製、改変、配布、その他の利用はできません。 |
| 著作権 | Copyright (c) 2025-2026 節拍科技有限公司。無断転載を禁じます。 |

生産ラインを、顧客のタクトに合わせる。
