// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktAvatarImage.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：把头像路径转成界面图像源。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Takt.Models.Common;
using Takt.Models;

namespace Takt.Serial.Controls;

/// <summary>
/// 头像图像源。
/// </summary>
/// <remarks>
/// svg 用 SvgImageSource。gif、png、jpg 用 BitmapImage。
/// 无法解析时返回 null，由界面显示默认图标。
/// </remarks>
internal static class TaktAvatarImage
{
    /// <summary>
    /// 按头像路径创建图像源。
    /// </summary>
    /// <param name="avatar">
    /// 相对路径、本地完整路径或空。
    /// </param>
    /// <returns>
    /// 图像源；默认图标时为 null。
    /// </returns>
    public static ImageSource? Create(string? avatar)
    {
        var path = TaktAvatar.Resolve(avatar);
        if (path is null)
            return null;

        try
        {
            var uri = new Uri(path);
            if (string.Equals(Path.GetExtension(path), ".svg", StringComparison.OrdinalIgnoreCase))
            {
                return new SvgImageSource(uri)
                {
                    RasterizePixelWidth = 96,
                    RasterizePixelHeight = 96
                };
            }

            return new BitmapImage(uri);
        }
        catch
        {
            return null;
        }
    }
}
