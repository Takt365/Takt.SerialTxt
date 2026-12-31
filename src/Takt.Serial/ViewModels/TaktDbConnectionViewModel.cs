// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.ViewModels
// 文件名称：TaktDbConnectionViewModel.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：只读数据库会话：连接串来自 ConnectionStrings 中与 Database:DbType 同名的键；提供测试连接。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Configuration;
using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models.Enums;
using Takt.Models.Options;
using Takt.Models.Repositories;
using Takt.Models.Security;
using Takt.Services.Interfaces.Auth;
using Takt.Serial.Localization;
using Takt.Serial.Services;

namespace Takt.Serial.ViewModels;

/// <summary>
/// 数据库会话（连接串/InitDb 只读自配置；可测试连通性）。
/// </summary>
/// <remarks>
/// 连接串来源：<c>ConnectionStrings</c> 下与 <c>Database:DbType</c> 同名的键。
/// 配置中的 Password 为 Windows DPAPI（CurrentUser）Base64 密文，启动时由 TaktDbConnectionSecret 解密。
/// 默认 DbType 为 SqlServer。
/// 行为开关：<c>Database:InitDb</c>（测试连接不执行 InitDb）。
/// </remarks>
public partial class TaktDbConnectionViewModel : ObservableObject
{
    private readonly TaktDbOptions _dbOptions;
    private readonly ITaktDbContext _dbContext;
    private readonly TaktConnectionSettings _parsed;
    private readonly ITaktSerialTxtOperLogService _operLogService;
    private readonly ITaktAppStatusService _appStatus;
    private readonly ITaktDialogService _dialogs;
    private readonly ITaktRbacService _rbac;

    /// <summary>
    /// 服务器（自连接串解析，仅供提示文案）。
    /// </summary>
    public string Server => _parsed.Server;

    /// <summary>
    /// 数据库（自连接串解析，仅供提示文案）。
    /// </summary>
    public string Database => _parsed.Database;

    /// <summary>
    /// 是否执行 InitDb（<c>Database:InitDb</c>）。
    /// </summary>
    public bool InitDb => _dbOptions.InitDb;

    /// <summary>
    /// 由 InitDb 推导的工作模式（仅展示文案）。
    /// </summary>
    public TaktDbWorkMode WorkMode => TaktDbWorkModeHelper.FromOptions(InitDb);

    /// <summary>
    /// 测试连接忙碌。
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(TestConnectionCommand))]
    public partial bool IsBusy { get; set; }

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="configuration">
    /// 应用配置。
    /// </param>
    /// <param name="dbOptions">
    /// <c>Database</c> 节。
    /// </param>
    /// <param name="dbContext">
    /// 全局唯一数据上下文。
    /// </param>
    /// <param name="operLogService">
    /// 操作日志。
    /// </param>
    /// <param name="appStatus">
    /// 状态栏。
    /// </param>
    /// <param name="dialogs">
    /// 对话框。
    /// </param>
    /// <param name="rbac">
    /// 权限校验。
    /// </param>
    /// <remarks>
    /// 后续数据库操作使用数据上下文中已解密的连接串。
    /// </remarks>
    public TaktDbConnectionViewModel(
        IConfiguration configuration,
        TaktDbOptions dbOptions,
        ITaktDbContext dbContext,
        ITaktSerialTxtOperLogService operLogService,
        ITaktAppStatusService appStatus,
        ITaktDialogService dialogs,
        ITaktRbacService rbac)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _operLogService = operLogService ?? throw new ArgumentNullException(nameof(operLogService));
        _appStatus = appStatus ?? throw new ArgumentNullException(nameof(appStatus));
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));
        _rbac = rbac ?? throw new ArgumentNullException(nameof(rbac));
        _parsed = TaktConnectionSettings.FromConnectionString(_dbContext.ConnectionString);
    }

    /// <summary>
    /// 返回启动时已写入数据库上下文的明文连接串。
    /// </summary>
    /// <returns>
    /// 全局唯一数据上下文中的连接串。
    /// </returns>
    public string BuildConnectionString() => _dbContext.ConnectionString;

    /// <summary>
    /// 脱敏连接串摘要（密码替换为 ***）。
    /// </summary>
    /// <returns>
    /// 密码已遮蔽的连接串。
    /// </returns>
    public string MaskedConnectionString() => TaktSecretSanitizer.Mask(_dbContext.ConnectionString);

    /// <summary>
    /// 测试当前 <c>Database:DbType</c> 对应连接串的连通性（不执行 InitDb）。
    /// </summary>
    /// <returns>
    /// 测试完成后的任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanTest))]
    private async Task TestConnectionAsync()
    {
        var sw = Stopwatch.StartNew();
        if (!_rbac.TryDemand(TaktPermCodes.ActionSystemTest, out var denyTest))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", denyTest);
            return;
        }

        try
        {
            IsBusy = true;
            _appStatus.Set(
                "ui.text.connecting.status",
                TaktLocalizer.Fill(
                    "ui.text.connectingserverdatabase.status",
                    ("Server", Server),
                    ("Database", Database)));

            if (!_dbContext.TestConnection())
                throw new InvalidOperationException("ui.text.databaseconnectionfailed.error");

            sw.Stop();
            var body = BuildConnectionSuccessBody();
            _operLogService.Write(
                "connect",
                nameof(TestConnectionAsync),
                MaskedConnectionString(),
                body,
                string.Empty,
                true,
                (int)sw.ElapsedMilliseconds,
                true,
                InitDb);
            _appStatus.Set("ui.text.connectionsuccessful.success", body);
            await _dialogs.ShowInfoAsync("ui.text.connectionresults.message", body, "ui.text.msgconnectivitytestedonly.message\nui.text.msgdbnotinitialized.message");
        }
        catch (Exception ex)
        {
            sw.Stop();
            _operLogService.Write(
                "connect",
                nameof(TestConnectionAsync),
                MaskedConnectionString(),
                TaktSecretSanitizer.Mask(ex.ToString()),
                TaktSecretSanitizer.Mask(ex.ToString()),
                false,
                (int)sw.ElapsedMilliseconds,
                true,
                InitDb,
                ex);
            _appStatus.Set("ui.text.connectionfailed.error", "ui.text.connectionfailed2.error" + ex.Message);
            await _dialogs.ShowErrorAsync("ui.text.connectionfailed.error", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 当前是否可以测试连接。
    /// </summary>
    /// <returns>
    /// 非忙碌且具备测试数据库连接权限时为 true。
    /// </returns>
    private bool CanTest() => !IsBusy && _rbac.Has(TaktPermCodes.ActionSystemTest);

    /// <summary>
    /// 组装连接成功对话框正文。
    /// </summary>
    /// <returns>
    /// 含服务器、数据库与工作模式的正文。
    /// </returns>
    private string BuildConnectionSuccessBody()
    {
        var modeName = TaktLocalizer.T(TaktDbWorkModeHelper.GetDisplayName(WorkMode));
        return string.Join(
            Environment.NewLine,
            "ui.text.connectionsuccessful.success",
            string.Empty,
            "ui.text.connectioninformation.message",
            "  " + TaktLocalizer.Fill("ui.text.serverserver.message", ("server", Server)),
            "  " + TaktLocalizer.Fill("ui.text.databasedatabase.message", ("database", Database)),
            "  " + TaktLocalizer.Fill("ui.text.workingmodemodename.message", ("modeName", modeName)));
    }
}

