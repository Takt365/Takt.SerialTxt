// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktPasswordManageView.xaml.cs
// 创建时间：2026-12-26
// 创建人：Takt365(Cursor AI)
// 功能描述：密码管理页：用当前 Windows 用户重新加密数据库、FTP 与邮件密码。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Infrastructure.Config;
using Takt.Infrastructure.Security;
using Takt.Models.Constants;
using Takt.Models.Helpers;
using Takt.Services.Interfaces.Auth;
using Takt.Serial.Services;

namespace Takt.Serial.Views;

/// <summary>
/// 密码管理页。
/// </summary>
/// <remarks>
/// 数据库、FTP、邮件密码由当前 Windows 用户重新加密后写回配置。
/// 数据库密码更新后须重新启动程序。
/// </remarks>
public sealed partial class TaktPasswordManageView : UserControl
{
    /// <summary>
    /// 当前权限服务。
    /// </summary>
    private ITaktRbacService? _rbac;

    /// <summary>
    /// 构造密码管理页。
    /// </summary>
    public TaktPasswordManageView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 绑定权限服务并按按钮权限开关更新按钮。
    /// </summary>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    public void Attach(ITaktRbacService rbac)
    {
        _rbac = rbac;
        ApplyActionPerms();
    }

    /// <summary>
    /// 用当前 Windows 用户加密并保存数据库密码。
    /// </summary>
    /// <param name="sender">
    /// 更新数据库密码按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnSaveDatabasePasswordClick(object sender, RoutedEventArgs e)
    {
        var dialogs = TaktApp.Services.GetRequiredService<ITaktDialogService>();
        try
        {
            Demand(TaktPermCodes.ActionPasswordsDatabase);
            if (TaktStringHelper.IsNullOrWhiteSpace(pwdDatabase.Password))
                throw new InvalidOperationException("ui.text.databasepassword.required");

            var settings = TaktAppSettingsConfig.LoadDatabase();
            var configured = TaktAppSettingsConfig.LoadConfiguredConnectionString();
            var protectedText = TaktDbConnectionSecret.ProtectPassword(configured, pwdDatabase.Password);
            TaktAppSettingsConfig.SaveConnectionString(settings.DbType, protectedText);
            pwdDatabase.Password = string.Empty;
            await dialogs.ShowInfoAsync("ui.text.dialoginfo.title", "ui.text.dialogdbpasswordupdated.success", "ui.text.msgsettingsapplyafterrestart.message");
        }
        catch (Exception ex)
        {
            await dialogs.ShowErrorAsync("ui.text.updatedatabasepasswordfailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 用当前 Windows 用户加密并保存 FTP 密码。
    /// </summary>
    /// <param name="sender">
    /// 更新 FTP 密码按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnSaveFtpPasswordClick(object sender, RoutedEventArgs e)
    {
        var dialogs = TaktApp.Services.GetRequiredService<ITaktDialogService>();
        try
        {
            Demand(TaktPermCodes.ActionPasswordsFtp);
            if (TaktStringHelper.IsNullOrWhiteSpace(pwdFtp.Password))
                throw new InvalidOperationException("ui.text.ftppassword.required");

            var cipher = TaktDpapi.Protect(pwdFtp.Password);
            TaktXmlConfig.SavePasswordEncrypted(TaktXmlConfig.FtpSettingPath, "/Root/Ftp/Credentials", cipher);
            pwdFtp.Password = string.Empty;
            await dialogs.ShowInfoAsync("ui.text.ftppasswordupdated.success", "ui.text.ftppasswordupdated.success");
        }
        catch (Exception ex)
        {
            await dialogs.ShowErrorAsync("ui.text.updateftppasswordfailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 用当前 Windows 用户加密并保存邮件密码。
    /// </summary>
    /// <param name="sender">
    /// 更新邮件密码按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnSaveMailPasswordClick(object sender, RoutedEventArgs e)
    {
        var dialogs = TaktApp.Services.GetRequiredService<ITaktDialogService>();
        try
        {
            Demand(TaktPermCodes.ActionPasswordsMail);
            if (TaktStringHelper.IsNullOrWhiteSpace(pwdMail.Password))
                throw new InvalidOperationException("ui.text.mailpassword.required");

            var cipher = TaktDpapi.Protect(pwdMail.Password);
            TaktXmlConfig.SavePasswordEncrypted(TaktXmlConfig.MailPath, "/Root/Upload/Sender", cipher);
            pwdMail.Password = string.Empty;
            await dialogs.ShowInfoAsync("ui.text.mailpasswordupdated.success", "ui.text.mailpasswordupdated.success");
        }
        catch (Exception ex)
        {
            await dialogs.ShowErrorAsync("ui.text.updatemailpasswordfailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 按按钮权限开关更新按钮。
    /// </summary>
    private void ApplyActionPerms()
    {
        btnSaveDatabasePassword.IsEnabled = Has(TaktPermCodes.ActionPasswordsDatabase);
        btnSaveFtpPassword.IsEnabled = Has(TaktPermCodes.ActionPasswordsFtp);
        btnSaveMailPassword.IsEnabled = Has(TaktPermCodes.ActionPasswordsMail);
    }

    /// <summary>
    /// 判断当前用户是否拥有指定权限。
    /// </summary>
    /// <param name="permCode">
    /// 权限编码。
    /// </param>
    /// <returns>
    /// 拥有权限时为 true。
    /// </returns>
    private bool Has(string permCode)
        => _rbac is not null && _rbac.Has(permCode);

    /// <summary>
    /// 要求当前用户拥有指定权限。
    /// </summary>
    /// <param name="permCode">
    /// 权限编码。
    /// </param>
    private void Demand(string permCode)
    {
        var message = permCode;
        if (_rbac is null || !_rbac.TryDemand(permCode, out message))
            throw new InvalidOperationException(message);
    }
}
