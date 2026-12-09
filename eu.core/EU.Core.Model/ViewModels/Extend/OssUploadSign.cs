namespace EU.Core.Model.ViewModels.Extend;

public class OssUploadSignInput
{
    public string FileName { get; set; }
    public long Size { get; set; }
    /// <summary>相对 OSS 目录，例如 files/advertisement；最终对象追加随机文件名。</summary>
    public string ObjectPath { get; set; }
}

public class OssUploadGrant
{
    public Guid FileId { get; set; }
    public string ObjectKey { get; set; }
    public string UploadUrl { get; set; }
    public Dictionary<string, string> Fields { get; set; }
    public string Ticket { get; set; }
}

public sealed record OssUploadReceipt(Guid Id, Guid User, 
    //long Tenant, Guid? Company, Guid? Group,
    string FileName, string Extension, long Size, string Bucket, DateTimeOffset Expires,
    string ObjectPath = "files/advertisement");
