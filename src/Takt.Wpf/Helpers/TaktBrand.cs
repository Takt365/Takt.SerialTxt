using System.Reflection;

namespace Takt.Wpf.Helpers;

/// <summary>
/// 产品名来自 Directory.Build.props 的 Product；工程简称用于「关于」菜单。
/// </summary>
public static class TaktBrand
{
    private static readonly Assembly Asm = typeof(TaktBrand).Assembly;

    public static string ProductName { get; } = ResolveProductName();

    /// <summary>工程简称，如 SerialTxt。</summary>
    public const string ProjectName = "SerialTxt";

    public static string CompanyName { get; } = ResolveCompanyName();

    public const string Slogan = "让产线，踩准客户的节拍。";

    public const string Tagline = "算节拍 · 调平衡 · 稳产线";

    public const string LicenseSummary =
        "专有软件。未经授权不得复制、修改、分发或用于其他用途。";

    public const string TermsOfService =
        "使用本软件即表示您同意遵守以下服务条款：" + "\n\n"
        + "1. 本软件为专有软件，著作权归开发者所有。" + "\n"
        + "2. 未经授权不得复制、修改、分发、反向工程或用于其他用途。" + "\n"
        + "3. 仅限授权范围内的业务与环境使用。" + "\n"
        + "4. 因不当使用、擅自改动或越权部署造成的后果，由使用者自行承担。" + "\n"
        + "5. 开发者可在必要时更新本条款；继续使用即视为接受更新后的条款。";

    public static string LicenseStatusText =>
        "许可类型：专有许可" + Environment.NewLine
        + "许可状态：已授权（本机安装使用）" + Environment.NewLine
        + "产品：" + ProductName + Environment.NewLine
        + "工程：" + ProjectName + Environment.NewLine
        + "开发者：" + CompanyName;

    public static string AboutMenuLabel => "关于程序";

    public const string AppIconRelativePath = "Assets/takt-serial.ico";

    public const string AppImageMsAppxUri = "ms-appx:///Assets/takt-serial.png";

    private static string ResolveProductName()
    {
        var fromAsm = Asm.GetCustomAttribute<AssemblyProductAttribute>()?.Product?.Trim();
        return string.IsNullOrEmpty(fromAsm) ? "成品序号" : fromAsm;
    }

    private static string ResolveCompanyName()
    {
        var fromAsm = Asm.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company?.Trim();
        return string.IsNullOrEmpty(fromAsm) ? "节拍科技有限公司" : fromAsm;
    }
}
