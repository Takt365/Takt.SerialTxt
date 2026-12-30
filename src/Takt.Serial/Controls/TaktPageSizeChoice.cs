// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktPageSizeChoice.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：分页栏每页条数选项。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel;

namespace Takt.Serial.Controls;

/// <summary>
/// 每页条数选项。
/// </summary>
/// <remarks>
/// Size 为条数。Text 为当前语言下的“N条/页”。
/// </remarks>
public sealed class TaktPageSizeChoice : INotifyPropertyChanged
{
    /// <summary>
    /// 当前显示文案。
    /// </summary>
    private string _text;

    /// <summary>
    /// 构造每页条数选项。
    /// </summary>
    /// <param name="size">
    /// 每页条数。
    /// </param>
    /// <param name="text">
    /// 显示文案。
    /// </param>
    public TaktPageSizeChoice(int size, string text)
    {
        Size = size;
        _text = text;
    }

    /// <summary>
    /// 每页条数。
    /// </summary>
    public int Size { get; }

    /// <summary>
    /// 显示文案。
    /// </summary>
    public string Text
    {
        get => _text;
        set
        {
            if (_text == value)
                return;

            _text = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Text)));
        }
    }

    /// <summary>
    /// 显示文案变更。
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;
}
