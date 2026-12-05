namespace EU.Core.Model.Insert;

/// <summary>可信业务代码的任务创建参数，不作为公共 HTTP 输入。</summary>
public class CreateOssUploadTaskInput
{
    public string LocalFilePath { get; set; }
    /// <summary>OSS 目录前缀，文件名由任务 ID 生成以避免相互覆盖。</summary>
    public string ObjectKeyPrefix { get; set; } = "uploads";
    public string SourceTableName { get; set; }
    public string SourceColumnName { get; set; }
    public Guid? SourceRecordId { get; set; }
    public string Remark { get; set; }
}
