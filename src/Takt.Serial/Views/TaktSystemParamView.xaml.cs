// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktSystemParamView.xaml.cs
// 创建时间：2026-12-24
// 创建人：Takt365(Cursor AI)
// 功能描述：系统参数页：数据库配置、当前数据库信息与测试连接。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Infrastructure.Config;
using Takt.Serial.Services;
using Takt.Serial.ViewModels;

namespace Takt.Serial.Views;

/// <summary>
/// 系统参数页。
/// </summary>
/// <remarks>
/// 先读取 appsettings.json 的 Database:DbType、Database:InitDb、Database:SeedData 并选中当前值，再允许改选后写回。
/// 展示当前内部库摘要，并提供测试数据库连接。
/// </remarks>
public sealed partial class TaktSystemParamView : UserControl
{
    /// <summary>
    /// 下载页视图模型。
    /// </summary>
    public TaktSerialViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// 构造系统参数页。
    /// </summary>
    public TaktSystemParamView()
    {
        InitializeComponent();
        Loaded += OnWaitLoaded;
    }

    /// <summary>
    /// 绑定下载页连接摘要与测试连接命令。
    /// </summary>
    /// <param name="viewModel">
    /// 下载页视图模型。
    /// </param>
    public void Attach(TaktSerialViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
        tbEnvironmentDb.Text = viewModel.EnvironmentDbText;
        btnTestConnection.Command = viewModel.Connection.TestConnectionCommand;
        LoadDatabaseSettings();
    }

    /// <summary>
    /// 重新读取当前 Database 配置并选中对应选项。
    /// </summary>
    public void ReloadDatabaseSettings()
        => LoadDatabaseSettings();

    /// <summary>
    /// 载入后把测试按钮接入加载遮罩，并按当前配置刷新选项。
    /// </summary>
    /// <param name="sender">
    /// 系统参数页。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnWaitLoaded(object sender, RoutedEventArgs e)
    {
        Takt.Serial.Controls.TaktWaitOverlay.Attach(btnTestConnection, () => ViewModel?.Connection.TestConnectionCommand, "ui.text.loading.status");
        LoadDatabaseSettings();
    }

    /// <summary>
    /// 把当前选项写回 appsettings.json 的 Database 节。
    /// </summary>
    /// <param name="sender">
    /// 保存按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnSaveDatabaseClick(object sender, RoutedEventArgs e)
    {
        var dialogs = TaktApp.Services.GetRequiredService<ITaktDialogService>();
        try
        {
            var dbType = ReadDbType();
            var initDb = ReadYesNo(rdoInitDbYes, rdoInitDbNo);
            var seedData = ReadYesNo(rdoSeedDataYes, rdoSeedDataNo);
            TaktAppSettingsConfig.SaveDatabase(dbType, initDb, seedData);
            await dialogs.ShowInfoAsync("ui.text.dialoginfo.title", "ui.text.dialogconfigsaved.success", "ui.text.msgsettingsapplyafterrestart.message");
        }
        catch (Exception ex)
        {
            await dialogs.ShowErrorAsync("ui.text.savedatabaseconfigfailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 从 appsettings.json 读取当前数据库类型、初始化数据库与种子数据，选中后再允许改选。
    /// </summary>
    private async void LoadDatabaseSettings()
    {
        SetDatabaseEditorsEnabled(false);
        try
        {
            var settings = TaktAppSettingsConfig.LoadDatabase();
            SelectDbType(settings.DbType);
            SelectYesNo(rdoInitDbYes, rdoInitDbNo, settings.InitDb);
            SelectYesNo(rdoSeedDataYes, rdoSeedDataNo, settings.SeedData);
            SetDatabaseEditorsEnabled(true);
        }
        catch (Exception ex)
        {
            if (TaktApp.Services is null)
                return;
            var dialogs = TaktApp.Services.GetService<ITaktDialogService>();
            if (dialogs is null)
                return;
            await dialogs.ShowErrorAsync("ui.text.loaddatabaseconfigfailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 打开或关闭数据库配置选项。
    /// </summary>
    /// <param name="enabled">
    /// 已读到当前配置时为 true。
    /// </param>
    private void SetDatabaseEditorsEnabled(bool enabled)
    {
        cmbDbType.IsEnabled = enabled;
        rdoInitDbYes.IsEnabled = enabled;
        rdoInitDbNo.IsEnabled = enabled;
        rdoSeedDataYes.IsEnabled = enabled;
        rdoSeedDataNo.IsEnabled = enabled;
        btnSaveDatabase.IsEnabled = enabled;
    }

    /// <summary>
    /// 选中当前数据库类型。
    /// </summary>
    /// <param name="dbType">
    /// SqlServer、MySql、PostgreSQL、Oracle 或 Dm。
    /// </param>
    private void SelectDbType(string dbType)
    {
        var normalized = TaktAppSettingsConfig.NormalizeDbType(dbType);
        for (var i = 0; i < cmbDbType.Items.Count; i++)
        {
            if (cmbDbType.Items[i] is ComboBoxItem item
                && string.Equals(item.Tag?.ToString(), normalized, StringComparison.OrdinalIgnoreCase))
            {
                cmbDbType.SelectedIndex = i;
                return;
            }
        }

        throw new InvalidOperationException("Database:DbType 只支持 SqlServer、MySql、PostgreSQL、Oracle、Dm，当前是 " + dbType + "。");
    }

    /// <summary>
    /// 按当前是否值选中单选按钮。
    /// </summary>
    /// <param name="yesButton">
    /// “是”单选按钮。
    /// </param>
    /// <param name="noButton">
    /// “否”单选按钮。
    /// </param>
    /// <param name="value">
    /// 当前配置值。
    /// </param>
    private static void SelectYesNo(RadioButton yesButton, RadioButton noButton, bool value)
    {
        yesButton.IsChecked = value;
        noButton.IsChecked = !value;
    }

    /// <summary>
    /// 读取界面上的数据库类型。
    /// </summary>
    /// <returns>
    /// SqlServer、MySql、PostgreSQL、Oracle 或 Dm。
    /// </returns>
    private string ReadDbType()
    {
        if (cmbDbType.SelectedItem is ComboBoxItem item)
            return TaktAppSettingsConfig.NormalizeDbType(item.Tag?.ToString());
        return TaktAppSettingsConfig.NormalizeDbType(cmbDbType.SelectedItem?.ToString());
    }

    /// <summary>
    /// 读取是否单选按钮。
    /// </summary>
    /// <param name="yesButton">
    /// “是”单选按钮。
    /// </param>
    /// <param name="noButton">
    /// “否”单选按钮。
    /// </param>
    /// <returns>
    /// 选中“是”时为 true。
    /// </returns>
    private static bool ReadYesNo(RadioButton yesButton, RadioButton noButton)
    {
        if (yesButton.IsChecked == true)
            return true;
        if (noButton.IsChecked == true)
            return false;
        throw new InvalidOperationException("ui.text.selectyesorno.required");
    }
}
