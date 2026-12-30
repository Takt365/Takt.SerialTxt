// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktDocsScreenshotMode.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：文档截图模式：界面敏感字段显示为 ***，不改真实配置与业务逻辑。 启动参数 <c>--docs-screenshot</c> 或环境变量 <c>TAKT_DOCS_SCREENSHOT=1</c>。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Serial.Services;

/// <summary>
/// 文档截图模式：界面敏感字段显示为 ***，不改真实配置与业务逻辑。
/// 启动参数 <c>--docs-screenshot</c> 或环境变量 <c>TAKT_DOCS_SCREENSHOT=1</c>。
/// </summary>
public static class TaktDocsScreenshotMode
{
    public static bool Enabled { get; private set; }

    public static void Initialize(IEnumerable<string>? args = null)
    {
        if (Enabled)
            return;

        var list = args?.ToArray() ?? Environment.GetCommandLineArgs();
        if (list.Any(a => string.Equals(a, "--docs-screenshot", StringComparison.OrdinalIgnoreCase)))
        {
            Enabled = true;
            return;
        }

        var env = Environment.GetEnvironmentVariable("TAKT_DOCS_SCREENSHOT");
        Enabled = string.Equals(env, "1", StringComparison.Ordinal)
                  || string.Equals(env, "true", StringComparison.OrdinalIgnoreCase);
    }

    public const string MaskUser = @"***\***";
    public const string MaskDb = "ui.text.serverdatabaseuser.message";
    public const string MaskHost = "***:***";
    public const string MaskRemoteDir = "/***";
    public const string MaskFtpUser = "***";
    public const string MaskDownloadDir = @"C:\***\DownFile";
    public const string MaskBackupDir = @"C:\***\BackFile";
}
