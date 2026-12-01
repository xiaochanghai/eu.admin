/*  代码由框架生成,任何更改都可能导致被代码生成器覆盖，可自行修改。
* SmAliyunOssUploadTask.cs
*
* 功 能： N / A
* 类 名： SmAliyunOssUploadTask
*
* Ver    变更日期 负责人  变更内容
* ───────────────────────────────────
* V0.01  2026/12/1 23:54:08  SahHsiao   初版
*
* Copyright(c) 2026 EU Corporation. All Rights Reserved.
*┌──────────────────────────────────┐
*│　此技术信息为本公司机密信息，未经本公司书面同意禁止向第三方披露．　│
*│　作者：SahHsiao                                                  │
*└──────────────────────────────────┘
*/

namespace EU.Core.Model.Base;

/// <summary>
/// 阿里云OSS上传任务表 (Dto.Base)
/// </summary>
public class SmAliyunOssUploadTaskBase : BasePoco
{

    /// <summary>
    /// 创建任务时的Bucket快照
    /// </summary>
    [Display(Name = "BucketName"), Description("创建任务时的Bucket快照"), MaxLength(64, ErrorMessage = "创建任务时的Bucket快照 不能超过 64 个字符")]
    public string BucketName { get; set; }

    /// <summary>
    /// OSS文件路径，包含文件名
    /// </summary>
    [Display(Name = "ObjectKey"), Description("OSS文件路径，包含文件名"), MaxLength(512, ErrorMessage = "OSS文件路径，包含文件名 不能超过 512 个字符")]
    public string ObjectKey { get; set; }

    /// <summary>
    /// 本地文件路径，包含文件名
    /// </summary>
    [Display(Name = "LocalFilePath"), Description("本地文件路径，包含文件名"), MaxLength(512, ErrorMessage = "本地文件路径，包含文件名 不能超过 512 个字符")]
    public string LocalFilePath { get; set; }

    /// <summary>
    /// 原始文件名
    /// </summary>
    [Display(Name = "FileName"), Description("原始文件名"), MaxLength(256, ErrorMessage = "原始文件名 不能超过 256 个字符")]
    public string FileName { get; set; }

    /// <summary>
    /// 文件大小
    /// </summary>
    [Display(Name = "FileSize"), Description("文件大小")]
    public long? FileSize { get; set; }

    /// <summary>
    /// 文件SHA256小写十六进制快照
    /// </summary>
    [Display(Name = "FileSha256"), Description("文件SHA256小写十六进制快照"), MaxLength(64, ErrorMessage = "文件SHA256小写十六进制快照 不能超过 64 个字符")]
    public string FileSha256 { get; set; }

    /// <summary>
    /// 状态，Pending/Uploading/Cancelling/RetryWaiting/Succeeded/Failed/Cancelled
    /// </summary>
    [Display(Name = "Status"), Description("状态，Pending/Uploading/Cancelling/RetryWaiting/Succeeded/Failed/Cancelled"), MaxLength(32, ErrorMessage = "状态，Pending/Uploading/Cancelling/RetryWaiting/Succeeded/Failed/Cancelled 不能超过 32 个字符")]
    public string Status { get; set; }

    /// <summary>
    /// 执行次数
    /// </summary>
    [Display(Name = "AttemptCount"), Description("执行次数")]
    public int? AttemptCount { get; set; }

    /// <summary>
    /// 开始时间UTC
    /// </summary>
    [Display(Name = "StartedTimeUtc"), Description("开始时间UTC")]
    public DateTime? StartedTimeUtc { get; set; }

    /// <summary>
    /// 开始时间
    /// </summary>
    [Display(Name = "StartedTime"), Description("开始时间")]
    public DateTime? StartedTime { get; set; }

    /// <summary>
    /// 完成时间UTC
    /// </summary>
    [Display(Name = "CompletedTimeUtc"), Description("完成时间UTC")]
    public DateTime? CompletedTimeUtc { get; set; }

    /// <summary>
    /// 完成时间
    /// </summary>
    [Display(Name = "CompletedTime"), Description("完成时间")]
    public DateTime? CompletedTime { get; set; }

    /// <summary>
    /// 公开地址
    /// </summary>
    [Display(Name = "ResultOSSUrl"), Description("公开地址"), MaxLength(256, ErrorMessage = "公开地址 不能超过 256 个字符")]
    public string ResultOSSUrl { get; set; }

    /// <summary>
    /// 来源业务表名
    /// </summary>
    [Display(Name = "SourceTableName"), Description("来源业务表名"), MaxLength(32, ErrorMessage = "来源业务表名 不能超过 32 个字符")]
    public string SourceTableName { get; set; }

    /// <summary>
    /// 上传成功后回写的业务字段名
    /// </summary>
    [Display(Name = "SourceColumnName"), Description("上传成功后回写的业务字段名"), MaxLength(32, ErrorMessage = "上传成功后回写的业务字段名 不能超过 32 个字符")]
    public string SourceColumnName { get; set; }

    /// <summary>
    /// 来源业务记录主键
    /// </summary>
    [Display(Name = "SourceRecordId"), Description("来源业务记录主键")]
    public Guid? SourceRecordId { get; set; }

    /// <summary>
    /// 错误
    /// </summary>
    [Display(Name = "LastError"), Description("错误"), MaxLength(2000, ErrorMessage = "错误 不能超过 2000 个字符")]
    public string LastError { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [Display(Name = "Remark"), Description("备注"), MaxLength(2000, ErrorMessage = "备注 不能超过 2000 个字符")]
    public string Remark { get; set; }
}
