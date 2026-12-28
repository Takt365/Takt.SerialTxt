// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Dtos.Auth
// 文件名称：TaktSerialTxtDtos.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：成品序号上传行 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Auth;

/// <summary>
/// 成品序号上传行。
/// </summary>
/// <remarks>
/// 对应实体 TaktSerialTxt，表 Takt_Wpf_SerialTxt。
/// 拼接顺序与宽度：日付 8、出荷伝票番号 9、明細番号 3、品目コード 10、合計数量 7、シリアルNO 7、箱の入り数 3、仕入先 20、品番テキスト 40。一行 107 个字符。
/// InitDb 开启时与日志表、权限表、多语言表一起 CodeFirst。不包含 DTASSET_* 业务表。
/// </remarks>
public sealed class TaktSerialTxtDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 出库日期。
    /// </summary>
    /// <remarks>
    /// layout：日付，宽度 8。来源 DTASSET_SCANNER_UP.OUTS001。
    /// </remarks>
    public string OutboundDate { get; set; } = string.Empty;

    /// <summary>
    /// 出货单号。
    /// </summary>
    /// <remarks>
    /// layout：出荷伝票番号，宽度 9。来源 DTASSET_SCANNER_UP.OUTS002。
    /// </remarks>
    public string DeliveryNo { get; set; } = string.Empty;

    /// <summary>
    /// 行号。
    /// </summary>
    /// <remarks>
    /// layout：明細番号，宽度 3。取 OUTS006 右侧 3 位，不补零。
    /// </remarks>
    public string LineNumber { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码。
    /// </summary>
    /// <remarks>
    /// layout：品目コード，宽度 10。来源 DTASSET_SCANNER_UP.OUTS005。
    /// </remarks>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 合计数量。
    /// </summary>
    /// <remarks>
    /// layout：合計数量，宽度 7。由 OUTS004 末两位换算后左补零。
    /// </remarks>
    public string TotalQuantity { get; set; } = string.Empty;

    /// <summary>
    /// 序列号。
    /// </summary>
    /// <remarks>
    /// layout：シリアルNO，宽度 7。来源 OUTS006 左补零。
    /// </remarks>
    public string SerialCode { get; set; } = string.Empty;

    /// <summary>
    /// 装箱数量。
    /// </summary>
    /// <remarks>
    /// layout：箱の入り数，宽度 3。查询写入固定值 001。
    /// </remarks>
    public string PackingQuantity { get; set; } = string.Empty;

    /// <summary>
    /// 运输方式。
    /// </summary>
    /// <remarks>
    /// layout：仕入先，宽度 20。来源 DTASSET_SCANNER_UP.OUTS007。
    /// </remarks>
    public string TransportMode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述。
    /// </summary>
    /// <remarks>
    /// layout：品番テキスト，宽度 40。来源 DTASSET_INVMB.MB002，去掉空格。
    /// </remarks>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。最长 500 个字符，可空。
    /// </remarks>
    public string? Remark { get; set; }
}

/// <summary>
/// 成品序号上传行查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// 日期条件使用 Start、End 后缀表示期间。
/// </remarks>
public sealed class TaktSerialTxtQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 出库日期期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public string? OutboundDateStart { get; set; }

    /// <summary>
    /// 出库日期期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public string? OutboundDateEnd { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    /// <remarks>
    /// layout：出荷伝票番号，宽度 9。来源 DTASSET_SCANNER_UP.OUTS002。
    /// </remarks>
    public string DeliveryNo { get; set; } = string.Empty;

    /// <summary>
    /// 行号。
    /// </summary>
    /// <remarks>
    /// layout：明細番号，宽度 3。取 OUTS006 右侧 3 位，不补零。
    /// </remarks>
    public string LineNumber { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码。
    /// </summary>
    /// <remarks>
    /// layout：品目コード，宽度 10。来源 DTASSET_SCANNER_UP.OUTS005。
    /// </remarks>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 合计数量。
    /// </summary>
    /// <remarks>
    /// layout：合計数量，宽度 7。由 OUTS004 末两位换算后左补零。
    /// </remarks>
    public string TotalQuantity { get; set; } = string.Empty;

    /// <summary>
    /// 序列号。
    /// </summary>
    /// <remarks>
    /// layout：シリアルNO，宽度 7。来源 OUTS006 左补零。
    /// </remarks>
    public string SerialCode { get; set; } = string.Empty;

    /// <summary>
    /// 装箱数量。
    /// </summary>
    /// <remarks>
    /// layout：箱の入り数，宽度 3。查询写入固定值 001。
    /// </remarks>
    public string PackingQuantity { get; set; } = string.Empty;

    /// <summary>
    /// 运输方式。
    /// </summary>
    /// <remarks>
    /// layout：仕入先，宽度 20。来源 DTASSET_SCANNER_UP.OUTS007。
    /// </remarks>
    public string TransportMode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述。
    /// </summary>
    /// <remarks>
    /// layout：品番テキスト，宽度 40。来源 DTASSET_INVMB.MB002，去掉空格。
    /// </remarks>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 空值表示不过滤。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 空值表示不过滤。
    /// </remarks>
    public string? Remark { get; set; }
}

/// <summary>
/// 成品序号上传行新增。
/// </summary>
/// <remarks>
/// 不包含主键。
/// </remarks>
public class TaktSerialTxtCreateDto
{
    /// <summary>
    /// 出库日期。
    /// </summary>
    /// <remarks>
    /// layout：日付，宽度 8。来源 DTASSET_SCANNER_UP.OUTS001。
    /// </remarks>
    public string OutboundDate { get; set; } = string.Empty;

    /// <summary>
    /// 出货单号。
    /// </summary>
    /// <remarks>
    /// layout：出荷伝票番号，宽度 9。来源 DTASSET_SCANNER_UP.OUTS002。
    /// </remarks>
    public string DeliveryNo { get; set; } = string.Empty;

    /// <summary>
    /// 行号。
    /// </summary>
    /// <remarks>
    /// layout：明細番号，宽度 3。取 OUTS006 右侧 3 位，不补零。
    /// </remarks>
    public string LineNumber { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码。
    /// </summary>
    /// <remarks>
    /// layout：品目コード，宽度 10。来源 DTASSET_SCANNER_UP.OUTS005。
    /// </remarks>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 合计数量。
    /// </summary>
    /// <remarks>
    /// layout：合計数量，宽度 7。由 OUTS004 末两位换算后左补零。
    /// </remarks>
    public string TotalQuantity { get; set; } = string.Empty;

    /// <summary>
    /// 序列号。
    /// </summary>
    /// <remarks>
    /// layout：シリアルNO，宽度 7。来源 OUTS006 左补零。
    /// </remarks>
    public string SerialCode { get; set; } = string.Empty;

    /// <summary>
    /// 装箱数量。
    /// </summary>
    /// <remarks>
    /// layout：箱の入り数，宽度 3。查询写入固定值 001。
    /// </remarks>
    public string PackingQuantity { get; set; } = string.Empty;

    /// <summary>
    /// 运输方式。
    /// </summary>
    /// <remarks>
    /// layout：仕入先，宽度 20。来源 DTASSET_SCANNER_UP.OUTS007。
    /// </remarks>
    public string TransportMode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述。
    /// </summary>
    /// <remarks>
    /// layout：品番テキスト，宽度 40。来源 DTASSET_INVMB.MB002，去掉空格。
    /// </remarks>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。最长 500 个字符，可空。
    /// </remarks>
    public string? Remark { get; set; }
}

/// <summary>
/// 成品序号上传行更新。
/// </summary>
/// <remarks>
/// 继承新增字段，并按 Id 更新。
/// </remarks>
public sealed class TaktSerialTxtUpdateDto : TaktSerialTxtCreateDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;
}

/// <summary>
/// 成品序号上传行导入。
/// </summary>
/// <remarks>
/// 导入字段与新增字段一致，不包含主键。
/// </remarks>
public sealed class TaktSerialTxtImportDto
{
    /// <summary>
    /// 出库日期。
    /// </summary>
    /// <remarks>
    /// layout：日付，宽度 8。来源 DTASSET_SCANNER_UP.OUTS001。
    /// </remarks>
    public string OutboundDate { get; set; } = string.Empty;

    /// <summary>
    /// 出货单号。
    /// </summary>
    /// <remarks>
    /// layout：出荷伝票番号，宽度 9。来源 DTASSET_SCANNER_UP.OUTS002。
    /// </remarks>
    public string DeliveryNo { get; set; } = string.Empty;

    /// <summary>
    /// 行号。
    /// </summary>
    /// <remarks>
    /// layout：明細番号，宽度 3。取 OUTS006 右侧 3 位，不补零。
    /// </remarks>
    public string LineNumber { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码。
    /// </summary>
    /// <remarks>
    /// layout：品目コード，宽度 10。来源 DTASSET_SCANNER_UP.OUTS005。
    /// </remarks>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 合计数量。
    /// </summary>
    /// <remarks>
    /// layout：合計数量，宽度 7。由 OUTS004 末两位换算后左补零。
    /// </remarks>
    public string TotalQuantity { get; set; } = string.Empty;

    /// <summary>
    /// 序列号。
    /// </summary>
    /// <remarks>
    /// layout：シリアルNO，宽度 7。来源 OUTS006 左补零。
    /// </remarks>
    public string SerialCode { get; set; } = string.Empty;

    /// <summary>
    /// 装箱数量。
    /// </summary>
    /// <remarks>
    /// layout：箱の入り数，宽度 3。查询写入固定值 001。
    /// </remarks>
    public string PackingQuantity { get; set; } = string.Empty;

    /// <summary>
    /// 运输方式。
    /// </summary>
    /// <remarks>
    /// layout：仕入先，宽度 20。来源 DTASSET_SCANNER_UP.OUTS007。
    /// </remarks>
    public string TransportMode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述。
    /// </summary>
    /// <remarks>
    /// layout：品番テキスト，宽度 40。来源 DTASSET_INVMB.MB002，去掉空格。
    /// </remarks>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。最长 500 个字符，可空。
    /// </remarks>
    public string? Remark { get; set; }
}

/// <summary>
/// 成品序号上传行导出。
/// </summary>
/// <remarks>
/// 导出列表字段。
/// </remarks>
public sealed class TaktSerialTxtExportDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 出库日期。
    /// </summary>
    /// <remarks>
    /// layout：日付，宽度 8。来源 DTASSET_SCANNER_UP.OUTS001。
    /// </remarks>
    public string OutboundDate { get; set; } = string.Empty;

    /// <summary>
    /// 出货单号。
    /// </summary>
    /// <remarks>
    /// layout：出荷伝票番号，宽度 9。来源 DTASSET_SCANNER_UP.OUTS002。
    /// </remarks>
    public string DeliveryNo { get; set; } = string.Empty;

    /// <summary>
    /// 行号。
    /// </summary>
    /// <remarks>
    /// layout：明細番号，宽度 3。取 OUTS006 右侧 3 位，不补零。
    /// </remarks>
    public string LineNumber { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码。
    /// </summary>
    /// <remarks>
    /// layout：品目コード，宽度 10。来源 DTASSET_SCANNER_UP.OUTS005。
    /// </remarks>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 合计数量。
    /// </summary>
    /// <remarks>
    /// layout：合計数量，宽度 7。由 OUTS004 末两位换算后左补零。
    /// </remarks>
    public string TotalQuantity { get; set; } = string.Empty;

    /// <summary>
    /// 序列号。
    /// </summary>
    /// <remarks>
    /// layout：シリアルNO，宽度 7。来源 OUTS006 左补零。
    /// </remarks>
    public string SerialCode { get; set; } = string.Empty;

    /// <summary>
    /// 装箱数量。
    /// </summary>
    /// <remarks>
    /// layout：箱の入り数，宽度 3。查询写入固定值 001。
    /// </remarks>
    public string PackingQuantity { get; set; } = string.Empty;

    /// <summary>
    /// 运输方式。
    /// </summary>
    /// <remarks>
    /// layout：仕入先，宽度 20。来源 DTASSET_SCANNER_UP.OUTS007。
    /// </remarks>
    public string TransportMode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述。
    /// </summary>
    /// <remarks>
    /// layout：品番テキスト，宽度 40。来源 DTASSET_INVMB.MB002，去掉空格。
    /// </remarks>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。最长 500 个字符，可空。
    /// </remarks>
    public string? Remark { get; set; }
}
