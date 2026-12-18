namespace Takt.Wpf.Helpers;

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
    public const string MaskDb = "服务器 ***  数据库 ***  用户 ***";
    public const string MaskHost = "***:***";
    public const string MaskRemoteDir = "/***";
    public const string MaskFtpUser = "***";
    public const string MaskDownloadDir = @"C:\***\DownFile";
    public const string MaskBackupDir = @"C:\***\BackFile";
}
