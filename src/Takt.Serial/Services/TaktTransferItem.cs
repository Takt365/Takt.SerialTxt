// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktTransferItem.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：穿梭框中的一项。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Takt.Serial.Services;

/// <summary>
/// 穿梭框中的一项。
/// </summary>
/// <remarks>
/// Key 是保存用编码。Text 是列表显示文案。
/// IsChecked 表示该侧当前是否勾选。
/// </remarks>
public sealed class TaktTransferItem : INotifyPropertyChanged
{
    /// <summary>
    /// 勾选状态。
    /// </summary>
    private bool _isChecked;

    /// <summary>
    /// 构造穿梭框项。
    /// </summary>
    /// <param name="key">
    /// 保存用编码。
    /// </param>
    /// <param name="text">
    /// 列表显示文案。
    /// </param>
    public TaktTransferItem(string key, string text)
    {
        Key = key ?? string.Empty;
        Text = text ?? string.Empty;
    }

    /// <summary>
    /// 属性变更。
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// 保存用编码。
    /// </summary>
    public string Key { get; }

    /// <summary>
    /// 列表显示文案。
    /// </summary>
    public string Text { get; }

    /// <summary>
    /// 该侧是否勾选。
    /// </summary>
    /// <remarks>
    /// true 表示已勾选，可移入或移出。
    /// </remarks>
    public bool IsChecked
    {
        get => _isChecked;
        set
        {
            if (_isChecked == value)
                return;
            _isChecked = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// 列表显示文案。
    /// </summary>
    /// <returns>
    /// Text。
    /// </returns>
    public override string ToString() => Text;

    /// <summary>
    /// 通知绑定刷新。
    /// </summary>
    /// <param name="propertyName">
    /// 属性名。
    /// </param>
    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
