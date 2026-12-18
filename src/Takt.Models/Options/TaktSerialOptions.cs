namespace Takt.Models.Options;

/// <summary>
/// 成品序号本地目录。对应 appsettings.json 的 Serial；登录成功后选数据根目录，解析为根\DownFile、根\BackFile，写入本对象与 SerialTxtDirs.xml。
/// 下载/上传文件名固定；备份为 yyyyMMddHHmm_task_ 或 yyyyMMddHHmm_manual_ 前缀。
/// </summary>
public sealed class TaktSerialOptions
{
    public const string SectionName = "Serial";

    /// <summary>上传文件名。默认 sndta.txt。</summary>
    public string FileName { get; set; } = "sndta.txt";

    public string DownloadDirectory { get; set; } = string.Empty;

    public string BackupDirectory { get; set; } = string.Empty;

    public string ResolveDownloadDirectory()
        => ResolveDirectory(DownloadDirectory, "DownFile");

    public string ResolveBackupDirectory()
        => ResolveDirectory(BackupDirectory, "BackFile");

    public string ResolveFileName()
        => string.IsNullOrWhiteSpace(FileName) ? "sndta.txt" : Path.GetFileName(FileName.Trim());

    private static string ResolveDirectory(string configured, string folderName)
    {
        if (!string.IsNullOrWhiteSpace(configured))
            return Path.GetFullPath(configured.Trim());

        return Path.Combine(AppContext.BaseDirectory, folderName);
    }
}
