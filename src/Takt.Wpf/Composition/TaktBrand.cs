// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Composition
// 文件名称：TaktBrand.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：产品品牌文案；产品名来自 Directory.Build.props → AssemblyProduct。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Reflection;
using Takt.Wpf.Localization;

namespace Takt.Wpf.Composition;

/// <summary>
/// 产品品牌展示文案。
/// </summary>
public static class TaktBrand
{
    /// <summary>
    /// 当前程序集。
    /// </summary>
    private static readonly Assembly Asm = typeof(TaktBrand).Assembly;

    /// <summary>
    /// 产品名（<c>Directory.Build.props</c> 的 <c>Product</c> / AssemblyProduct）。
    /// </summary>
    /// <remarks>
    /// 空白时回落「序号数据」。
    /// </remarks>
    public static string ProductName { get; } = ResolveProductName();

    /// <summary>
    /// 工程简称。
    /// </summary>
    public const string ProjectName = "SerialTxt";

    /// <summary>
    /// 公司名称（AssemblyCompany）。
    /// </summary>
    /// <remarks>
    /// 空白时回落「节拍科技有限公司」。
    /// </remarks>
    public static string CompanyName { get; } = ResolveCompanyName();

    /// <summary>
    /// 开发者名称。
    /// </summary>
    /// <remarks>
    /// 四个应用统一为 Takt365。
    /// </remarks>
    public const string DeveloperName = "Takt365";

    /// <summary>
    /// 品牌口号。
    /// </summary>
    public const string Slogan = "ui.text.lettheproductionlinefollowthecustomersrhythm.label";

    /// <summary>
    /// 品牌副标。
    /// </summary>
    public const string Tagline = "ui.text.calculaterhythmadjustbalanceandstabilize59b46b.label";

    /// <summary>
    /// 许可摘要。
    /// </summary>
    public const string LicenseSummary =
        "ui.text.proprietarysoftwareunauthorizedcopyingmo049f3b.message";

    /// <summary>
    /// 服务条款。
    /// </summary>
    public const string TermsOfService =
        "ui.text.byusingthissoftwareyouagreetoabidebythef67d199.message" + "\n\n"
        + "ui.text.thissoftwareisproprietarysoftwareandthecf7c203.message" + "\n"
        + "ui.text.nounauthorizedcopyingmodificationdistrib344da9.message" + "\n"
        + "ui.text.onlyforbusinessandenvironmentusewithinth9040c2.message" + "\n"
        + "ui.text.theusershallbeartheconsequencescausedbyi8c1c86.message" + "\n"
        + "ui.text.developersmayupdatethesetermswhennecessa0e81e2.message";

    /// <summary>
    /// 许可状态文案。
    /// </summary>
    /// <remarks>
    /// 许可类型、授权状态、产品名、工程简称与开发者各占一行。
    /// </remarks>
    public static string LicenseStatusText =>
        "ui.text.licensetypeproprietarylicense.message" + Environment.NewLine
        + "ui.text.licensestatusauthorizedforlocalinstallatef139d.message" + Environment.NewLine
        + "ui.text.products.message" + ProductName + Environment.NewLine
        + "ui.text.engineering.message" + ProjectName + Environment.NewLine
        + "ui.text.developer.message" + DeveloperName;

    /// <summary>
    /// 关于菜单与对话框标题。
    /// </summary>
    /// <returns>
    /// 当前语言的关于菜单文案。
    /// </returns>
    /// <remarks>
    /// 产品名来自 Directory.Build.props 的 Product。
    /// zh-CN：关于+产品名；zh-HK：關於+產品譯文；en-US：About；ja-JP：概要。
    /// </remarks>
    public static string AboutMenuLabel
    {
        get
        {
            var lang = TaktLocalizer.CurrentLanguage;
            var product = TaktLocalizer.T(ProductName);
            if (lang.StartsWith("ja", StringComparison.OrdinalIgnoreCase))
                return TaktLocalizer.T("ui.text.about.message");
            if (lang.StartsWith("en", StringComparison.OrdinalIgnoreCase))
                return "About";
            if (lang.StartsWith("zh-HK", StringComparison.OrdinalIgnoreCase)
                || lang.StartsWith("zh-TW", StringComparison.OrdinalIgnoreCase)
                || lang.StartsWith("zh-Hant", StringComparison.OrdinalIgnoreCase))
                return TaktLocalizer.T("ui.text.about.message") + product;
            return TaktLocalizer.T("ui.text.about.message") + product;
        }
    }

    /// <summary>
    /// 应用图标相对路径。
    /// </summary>
    public const string AppIconRelativePath = "Assets/takt-serial.ico";

    /// <summary>
    /// 应用图片 URI。
    /// </summary>
    public const string AppImageMsAppxUri = "ms-appx:///Assets/takt-serial.png";

    /// <summary>
    /// 从程序集读取 Product；空白时回落。
    /// </summary>
    /// <returns>
    /// 产品名。
    /// </returns>
    private static string ResolveProductName()
    {
        var fromAsm = Asm.GetCustomAttribute<AssemblyProductAttribute>()
            ?.Product
            ?.Trim();
        if (!TaktStringHelper.IsNullOrEmpty(fromAsm))
            return fromAsm;

        return "ui.text.serialnumberdata.label";
    }

    /// <summary>
    /// 从程序集读取 Company；空白时回落。
    /// </summary>
    /// <returns>
    /// 公司名称。
    /// </returns>
    private static string ResolveCompanyName()
    {
        var fromAsm = Asm.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company?.Trim();
        return TaktStringHelper.IsNullOrEmpty(fromAsm) ? "ui.text.beattechnologycoltd.message" : fromAsm;
    }
}
