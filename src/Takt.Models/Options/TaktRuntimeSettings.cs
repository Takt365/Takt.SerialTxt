namespace Takt.Models.Options;

/// <summary>
/// 启动时从配置解析出的连接串与 InitDb。
/// </summary>
public sealed class TaktRuntimeSettings
{
    public required string ConnectionString { get; init; }

    public bool InitDb { get; init; }
}
