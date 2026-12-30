// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktDtassetScannerUpDtos.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：出库上传 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 出库上传。
/// </summary>
/// <remarks>
/// 对应实体 TaktDtassetScannerUp，表 DTASSET_SCANNER_UP。
/// Outs004 为出库序号。
/// </remarks>
public sealed class TaktDtassetScannerUpDto
{
    /// <summary>
    /// 主键。
    /// </summary>
    /// <remarks>
    /// 外部表自增主键。
    /// </remarks>
    public int Id { get; set; }


    /// <summary>
    /// 出库日期。
    /// </summary>
    public string? Outs001 { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    public string? Outs002 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Outs003 { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    public string? Outs004 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? Outs005 { get; set; }

    /// <summary>
    /// 展开后的中间序号。
    /// </summary>
    public string? Outs006 { get; set; }

    /// <summary>
    /// 出库目的地代码。
    /// </summary>
    public string? Outs007 { get; set; }

    /// <summary>
    /// 出库数量。
    /// </summary>
    public int? Outs008 { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库主机 IP。
    /// </summary>
    public string? OutHostIp { get; set; }

    /// <summary>
    /// 出库主机 MAC。
    /// </summary>
    public string? OutHostMac { get; set; }

    /// <summary>
    /// 出库用户。
    /// </summary>
    public string? OutUser { get; set; }

    /// <summary>
    /// 出库时间。
    /// </summary>
    public string? OutDateTime { get; set; }

    /// <summary>
    /// 扩展字符1。
    /// </summary>
    public string? StudfChar1 { get; set; }

    /// <summary>
    /// 扩展字符2。
    /// </summary>
    public string? StudfChar2 { get; set; }

    /// <summary>
    /// 扩展字符3。
    /// </summary>
    public string? StudfChar3 { get; set; }

    /// <summary>
    /// 扩展字符4。
    /// </summary>
    public string? StudfChar4 { get; set; }

    /// <summary>
    /// 扩展整数1。
    /// </summary>
    public int? StudfInt1 { get; set; }

    /// <summary>
    /// 扩展整数2。
    /// </summary>
    public int? StudfInt2 { get; set; }

    /// <summary>
    /// 扩展整数3。
    /// </summary>
    public int? StudfInt3 { get; set; }

    /// <summary>
    /// 扩展整数4。
    /// </summary>
    public int? StudfInt4 { get; set; }
}

/// <summary>
/// 出库上传查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// 日期条件使用 Start、End 后缀表示期间。
/// </remarks>
public sealed class TaktDtassetScannerUpQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 出库日期期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public string? Outs001Start { get; set; }

    /// <summary>
    /// 出库日期期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public string? Outs001End { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    public string? Outs002 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Outs003 { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    public string? Outs004 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? Outs005 { get; set; }

    /// <summary>
    /// 展开后的中间序号。
    /// </summary>
    public string? Outs006 { get; set; }

    /// <summary>
    /// 出库目的地代码。
    /// </summary>
    public string? Outs007 { get; set; }

    /// <summary>
    /// 出库数量。
    /// </summary>
    public int? Outs008 { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库主机 IP。
    /// </summary>
    public string? OutHostIp { get; set; }

    /// <summary>
    /// 出库主机 MAC。
    /// </summary>
    public string? OutHostMac { get; set; }

    /// <summary>
    /// 出库用户。
    /// </summary>
    public string? OutUser { get; set; }

    /// <summary>
    /// 出库时间期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public string? OutDateTimeStart { get; set; }

    /// <summary>
    /// 出库时间期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public string? OutDateTimeEnd { get; set; }

    /// <summary>
    /// 扩展字符1。
    /// </summary>
    public string? StudfChar1 { get; set; }

    /// <summary>
    /// 扩展字符2。
    /// </summary>
    public string? StudfChar2 { get; set; }

    /// <summary>
    /// 扩展字符3。
    /// </summary>
    public string? StudfChar3 { get; set; }

    /// <summary>
    /// 扩展字符4。
    /// </summary>
    public string? StudfChar4 { get; set; }

    /// <summary>
    /// 扩展整数1。
    /// </summary>
    public int? StudfInt1 { get; set; }

    /// <summary>
    /// 扩展整数2。
    /// </summary>
    public int? StudfInt2 { get; set; }

    /// <summary>
    /// 扩展整数3。
    /// </summary>
    public int? StudfInt3 { get; set; }

    /// <summary>
    /// 扩展整数4。
    /// </summary>
    public int? StudfInt4 { get; set; }
}

/// <summary>
/// 出库上传新增。
/// </summary>
public class TaktDtassetScannerUpCreateDto
{
    /// <summary>
    /// 出库日期。
    /// </summary>
    public string? Outs001 { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    public string? Outs002 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Outs003 { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    public string? Outs004 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? Outs005 { get; set; }

    /// <summary>
    /// 展开后的中间序号。
    /// </summary>
    public string? Outs006 { get; set; }

    /// <summary>
    /// 出库目的地代码。
    /// </summary>
    public string? Outs007 { get; set; }

    /// <summary>
    /// 出库数量。
    /// </summary>
    public int? Outs008 { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库主机 IP。
    /// </summary>
    public string? OutHostIp { get; set; }

    /// <summary>
    /// 出库主机 MAC。
    /// </summary>
    public string? OutHostMac { get; set; }

    /// <summary>
    /// 出库用户。
    /// </summary>
    public string? OutUser { get; set; }

    /// <summary>
    /// 出库时间。
    /// </summary>
    public string? OutDateTime { get; set; }

    /// <summary>
    /// 扩展字符1。
    /// </summary>
    public string? StudfChar1 { get; set; }

    /// <summary>
    /// 扩展字符2。
    /// </summary>
    public string? StudfChar2 { get; set; }

    /// <summary>
    /// 扩展字符3。
    /// </summary>
    public string? StudfChar3 { get; set; }

    /// <summary>
    /// 扩展字符4。
    /// </summary>
    public string? StudfChar4 { get; set; }

    /// <summary>
    /// 扩展整数1。
    /// </summary>
    public int? StudfInt1 { get; set; }

    /// <summary>
    /// 扩展整数2。
    /// </summary>
    public int? StudfInt2 { get; set; }

    /// <summary>
    /// 扩展整数3。
    /// </summary>
    public int? StudfInt3 { get; set; }

    /// <summary>
    /// 扩展整数4。
    /// </summary>
    public int? StudfInt4 { get; set; }
}

/// <summary>
/// 出库上传更新。
/// </summary>
/// <remarks>
/// 继承新增字段。OriginalOuts004 为原出库序号，OriginalOuts006 为原中间序号。
/// </remarks>
public sealed class TaktDtassetScannerUpUpdateDto : TaktDtassetScannerUpCreateDto
{
    /// <summary>
    /// 原出库序号。
    /// </summary>
    public string OriginalOuts004 { get; set; } = string.Empty;

    /// <summary>
    /// 原中间序号。
    /// </summary>
    public string OriginalOuts006 { get; set; } = string.Empty;
}

/// <summary>
/// 出库上传导入。
/// </summary>
public sealed class TaktDtassetScannerUpImportDto
{
    /// <summary>
    /// 出库日期。
    /// </summary>
    public string? Outs001 { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    public string? Outs002 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Outs003 { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    public string? Outs004 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? Outs005 { get; set; }

    /// <summary>
    /// 展开后的中间序号。
    /// </summary>
    public string? Outs006 { get; set; }

    /// <summary>
    /// 出库目的地代码。
    /// </summary>
    public string? Outs007 { get; set; }

    /// <summary>
    /// 出库数量。
    /// </summary>
    public int? Outs008 { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库主机 IP。
    /// </summary>
    public string? OutHostIp { get; set; }

    /// <summary>
    /// 出库主机 MAC。
    /// </summary>
    public string? OutHostMac { get; set; }

    /// <summary>
    /// 出库用户。
    /// </summary>
    public string? OutUser { get; set; }

    /// <summary>
    /// 出库时间。
    /// </summary>
    public string? OutDateTime { get; set; }

    /// <summary>
    /// 扩展字符1。
    /// </summary>
    public string? StudfChar1 { get; set; }

    /// <summary>
    /// 扩展字符2。
    /// </summary>
    public string? StudfChar2 { get; set; }

    /// <summary>
    /// 扩展字符3。
    /// </summary>
    public string? StudfChar3 { get; set; }

    /// <summary>
    /// 扩展字符4。
    /// </summary>
    public string? StudfChar4 { get; set; }

    /// <summary>
    /// 扩展整数1。
    /// </summary>
    public int? StudfInt1 { get; set; }

    /// <summary>
    /// 扩展整数2。
    /// </summary>
    public int? StudfInt2 { get; set; }

    /// <summary>
    /// 扩展整数3。
    /// </summary>
    public int? StudfInt3 { get; set; }

    /// <summary>
    /// 扩展整数4。
    /// </summary>
    public int? StudfInt4 { get; set; }
}

/// <summary>
/// 出库上传导出。
/// </summary>
public sealed class TaktDtassetScannerUpExportDto
{
    /// <summary>
    /// 出库日期。
    /// </summary>
    public string? Outs001 { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    public string? Outs002 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    public string? Outs003 { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    public string? Outs004 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    public string? Outs005 { get; set; }

    /// <summary>
    /// 展开后的中间序号。
    /// </summary>
    public string? Outs006 { get; set; }

    /// <summary>
    /// 出库目的地代码。
    /// </summary>
    public string? Outs007 { get; set; }

    /// <summary>
    /// 出库数量。
    /// </summary>
    public int? Outs008 { get; set; }

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库主机 IP。
    /// </summary>
    public string? OutHostIp { get; set; }

    /// <summary>
    /// 出库主机 MAC。
    /// </summary>
    public string? OutHostMac { get; set; }

    /// <summary>
    /// 出库用户。
    /// </summary>
    public string? OutUser { get; set; }

    /// <summary>
    /// 出库时间。
    /// </summary>
    public string? OutDateTime { get; set; }

    /// <summary>
    /// 扩展字符1。
    /// </summary>
    public string? StudfChar1 { get; set; }

    /// <summary>
    /// 扩展字符2。
    /// </summary>
    public string? StudfChar2 { get; set; }

    /// <summary>
    /// 扩展字符3。
    /// </summary>
    public string? StudfChar3 { get; set; }

    /// <summary>
    /// 扩展字符4。
    /// </summary>
    public string? StudfChar4 { get; set; }

    /// <summary>
    /// 扩展整数1。
    /// </summary>
    public int? StudfInt1 { get; set; }

    /// <summary>
    /// 扩展整数2。
    /// </summary>
    public int? StudfInt2 { get; set; }

    /// <summary>
    /// 扩展整数3。
    /// </summary>
    public int? StudfInt3 { get; set; }

    /// <summary>
    /// 扩展整数4。
    /// </summary>
    public int? StudfInt4 { get; set; }
}
