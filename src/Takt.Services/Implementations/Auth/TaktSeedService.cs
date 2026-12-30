// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktSeedService.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：按 Database:SeedData 调用与 InitDb 平级的 Seed。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Serilog;
using Takt.Models.Options;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;

using Takt.Models.Repositories;

namespace Takt.Services.Implementations.Auth;

/// <summary>
/// 初始化种子服务。
/// </summary>
/// <remarks>
/// 配置键 Database:SeedData 与 Database:InitDb 平级。
/// 同一连接串成功后不再重复 Seed；并发调用等待进行中的写入。
/// </remarks>
public sealed class TaktSeedService : ITaktSeedService
{
    /// <summary>
    /// 数据库配置。
    /// </summary>
    private readonly TaktDbOptions _dbOptions;
    private readonly ITaktDbContext _dbContext;

    /// <summary>
    /// 种子写入锁。
    /// </summary>
    private readonly object _gate = new();

    /// <summary>
    /// 进行中的种子写入完成信号。
    /// </summary>
    private ManualResetEventSlim? _done;

    /// <summary>
    /// 已成功写入种子的连接串与用户键。
    /// </summary>
    private string? _appliedKey;

    /// <summary>
    /// 上一次写入失败的异常。
    /// </summary>
    private Exception? _lastError;

    /// <summary>
    /// 构造种子服务。
    /// </summary>
    /// <param name="dbOptions">
    /// 数据库配置，含 SeedData。
    /// </param>
    /// <param name="dbContext">
    /// 全局唯一数据上下文。
    /// </param>
    public TaktSeedService(TaktDbOptions dbOptions, ITaktDbContext dbContext)
    {
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    /// <summary>
    /// 按 Database:SeedData 写入或更新种子。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。为空时 CreatedBy 只写系统用户。
    /// </param>
    /// <remarks>
    /// 尚未登录时传入空字符串。登录成功后的业务写入使用登录用户:系统用户。
    /// 启动后台写入尚未结束时，登录调用会等待同一写入。
    /// 按业务键判断：不存在则插入，已存在则按当前种子更新。
    /// </remarks>
    public void Apply(string userName)
    {
        var key = _dbOptions.ConnectionString;
        ManualResetEventSlim? wait = null;
        var run = false;
        lock (_gate)
        {
            if (_done is { IsSet: false })
            {
                wait = _done;
            }
            else if (string.Equals(_appliedKey, key, StringComparison.Ordinal))
            {
                if (_lastError is not null)
                    throw new InvalidOperationException("ui.text.failedtowriteseeddataatstartup.error", _lastError);
                return;
            }
            else
            {
                _done = new ManualResetEventSlim(false);
                run = true;
            }
        }

        if (wait is not null)
        {
            wait.Wait();
            Apply(userName ?? string.Empty);
            return;
        }

        if (!run)
            return;

        try
        {
            var db = _dbContext;
            Log.Information("开始写入种子 SeedData={SeedData}", _dbOptions.SeedData);
            db.Seed(_dbOptions.SeedData, userName ?? string.Empty);
            Log.Information("种子写入完成");
            lock (_gate)
            {
                _appliedKey = key;
                _lastError = null;
            }
        }
        catch (Exception ex)
        {
            lock (_gate)
            {
                _appliedKey = null;
                _lastError = ex;
            }

            throw;
        }
        finally
        {
            lock (_gate)
                _done?.Set();
        }
    }
}
