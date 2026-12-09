namespace EU.Core.Model.ViewModels.Extend;

public class OssUploadCompleteInput
{
    public string Ticket { get; set; }
}

public sealed record OssFileUploadReceipt(Guid Id, Guid User, string FileName, string Extension,
    long Size, string Bucket, DateTimeOffset Expires, string ObjectPath);
