// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktAvatarView.xaml.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：用户头像控件：本地图片或默认图标。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Takt.Serial.Controls;

/// <summary>
/// 用户头像。
/// </summary>
/// <remarks>
/// Avatar 为空或文件无效时，PersonPicture 显示默认人物图标。
/// </remarks>
public sealed partial class TaktAvatarView : UserControl
{
    /// <summary>
    /// 头像路径依赖属性。
    /// </summary>
    public static readonly DependencyProperty AvatarProperty =
        DependencyProperty.Register(
            nameof(Avatar),
            typeof(string),
            typeof(TaktAvatarView),
            new PropertyMetadata(string.Empty, OnAvatarChanged));

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktAvatarView()
    {
        InitializeComponent();
        SizeChanged += (_, _) => ApplySize();
        Loaded += (_, _) => Refresh();
    }

    /// <summary>
    /// 头像路径。
    /// </summary>
    /// <remarks>
    /// 空字符串表示默认图标。支持相对仓库路径或本地完整路径。
    /// </remarks>
    public string Avatar
    {
        get => (string)GetValue(AvatarProperty);
        set => SetValue(AvatarProperty, value);
    }

    /// <summary>
    /// 头像路径变更后刷新图像。
    /// </summary>
    /// <param name="sender">
    /// 头像控件。
    /// </param>
    /// <param name="args">
    /// 属性变更参数。
    /// </param>
    private static void OnAvatarChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        if (sender is TaktAvatarView view)
            view.Refresh();
    }

    /// <summary>
    /// 按当前路径刷新头像或默认图标。
    /// </summary>
    public void Refresh()
    {
        picAvatar.ProfilePicture = TaktAvatarImage.Create(Avatar);
        ApplySize();
    }

    /// <summary>
    /// 把头像尺寸同步到 PersonPicture。
    /// </summary>
    private void ApplySize()
    {
        var size = Math.Max(Width, Height);
        if (double.IsNaN(size) || size <= 0)
            size = 32;
        picAvatar.Width = size;
        picAvatar.Height = size;
    }
}
