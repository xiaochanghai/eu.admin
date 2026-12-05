/*  代码由框架生成,任何更改都可能导致被代码生成器覆盖，可自行修改。
* SmAliyunOssUploadTask.cs
*
* 功 能： N / A
* 类 名： SmAliyunOssUploadTask
*
* Ver    变更日期 负责人  变更内容
* ───────────────────────────────────
* V1.0  2026/12/1 23:31:03  SahHsiao   初版
*
* Copyright(c) 2026 SUZHOU EU Corporation. All Rights Reserved.
*┌──────────────────────────────────┐
*│　此技术信息为本公司机密信息，未经本公司书面同意禁止向第三方披露．　│
*│　版权所有：SahHsiao                                │
*└──────────────────────────────────┘
*/

using Aliyun.OSS;
using Aliyun.OSS.Common;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace EU.Core.Services;

/// <summary>
/// 阿里云OSS上传任务表 (服务)
/// </summary>
public class SmAliyunOssUploadTaskServices : BaseServices<SmAliyunOssUploadTask, SmAliyunOssUploadTaskDto, InsertSmAliyunOssUploadTaskInput, EditSmAliyunOssUploadTaskInput>, ISmAliyunOssUploadTaskServices
{

    public SmAliyunOssUploadTaskServices(IBaseRepository<SmAliyunOssUploadTask> dal
          )
    {
        BaseDal = dal;
    }

    public async Task<Guid> CreateTaskAsync(CreateOssUploadTaskInput input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        cancellationToken.ThrowIfCancellationRequested();

        var path = ValidateFilePath(FileHelper.GetPhysicsPath() + input.LocalFilePath);
        var prefix = (input.ObjectKeyPrefix ?? "uploads").Replace('\\', '/').Trim('/');
        if (prefix.Split('/').Any(x => x is "." or "..") || prefix.Any(char.IsControl))
            throw new ArgumentException("OSS 目录前缀无效。");

        var id = Guid.NewGuid();
        var task = new SmAliyunOssUploadTask
        {
            ID = id,
            BucketName = AppSettings.app(["AliyunOss", "BucketName"]),
            LocalFilePath = input.LocalFilePath,
            ObjectKey = input.LocalFilePath,
            FileName = Path.GetFileName(path),
            Status = "Pending",
            AttemptCount = 0,
            SourceTableName = input.SourceTableName,
            SourceColumnName = input.SourceColumnName,
            SourceRecordId = input.SourceRecordId,
            Remark = input.Remark
        };
        ValidateSource(task);
        if (task.BucketName.Length > 64 || task.ObjectKey.Length > 512 || task.FileName.Length > 256
            || (task.Remark?.Length ?? 0) > 2000)
            throw new ArgumentException("任务字段超过数据库允许的长度。");
        //_ = BuildResultUrl(task); // 提前验证 URL 长度，防止上传后才发现无法保存。
        await using (var stream = OpenFile(path))
        {
            task.FileSize = stream.Length;
            task.FileSha256 = Convert.ToHexString(await SHA256.HashDataAsync(stream, cancellationToken)).ToLowerInvariant();
        }
        EnsureNoTransaction();

        await Db.Ado.BeginTranAsync();
        try
        {
            //if (task.SourceRecordId.HasValue) await LockSourceAsync(task);
            cancellationToken.ThrowIfCancellationRequested();
            await Db.Insertable(task).ExecuteCommandAsync();
            await Db.Ado.CommitTranAsync();
        }
        catch
        {
            await Db.Ado.RollbackTranAsync();
            throw;
        }
        await RabbitMQHelper.SendMsgAsync(RabbitMQConsts.CLIENT_ID_ALIYUN_OSS_UPLOAD, id.ObjToString());
        return id;
    }

    public async Task<string> UploadAsync(Guid taskId, CancellationToken cancellationToken = default)
    {
        if (taskId == Guid.Empty)
            throw new ArgumentException("任务 ID 不能为空。", nameof(taskId));

        cancellationToken.ThrowIfCancellationRequested();
        EnsureNoTransaction();

        var task = await Db.Queryable<SmAliyunOssUploadTask>()
            .Where(x => x.ID == taskId && !x.IsDeleted && x.IsActive == true).FirstAsync()
            ?? throw new InvalidOperationException("上传任务不存在或已禁用。");

        // 后台无用户上下文时是可信内部调用；有用户上下文时不能跨公司/集团执行。
        //if (UserId.HasValue && (task.CompanyId != CompanyId || task.GroupId != GroupId))
        //    throw new UnauthorizedAccessException("不允许执行其他公司或集团的任务。");

        if (task.Status == "Succeeded")
            return task.ResultOSSUrl;

        ValidateSource(task);
        var url = string.IsNullOrEmpty(task.ResultOSSUrl) ? BuildResultUrl(task) : task.ResultOSSUrl;
        var now = DateTime.Now;
        var utcNow = DateTime.UtcNow;
        var claimed = await Db.Updateable<SmAliyunOssUploadTask>()
            .SetColumns(x => new SmAliyunOssUploadTask
            {
                Status = "Uploading",
                AttemptCount = (x.AttemptCount ?? 0) + 1,
                StartedTime = now,
                StartedTimeUtc = utcNow,
                CompletedTime = null,
                CompletedTimeUtc = null,
                LastError = null
            })
            .Where(x => x.ID == taskId && !x.IsDeleted && x.IsActive == true
                && (x.Status == "Pending" || x.Status == "Failed" || x.Status == "RetryWaiting"))
            .ExecuteCommandAsync();

        if (claimed != 1)
            throw new InvalidOperationException("任务正在执行或当前状态不允许上传。");

        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (task.ResultOSSUrl.IsNullOrEmpty())
            {
                var path = ValidateFilePath(FileHelper.GetPhysicsPath() + task.LocalFilePath);

                await using var stream = OpenFile(path);

                var hash = Convert.ToHexString(await SHA256.HashDataAsync(stream, cancellationToken)).ToLowerInvariant();
                if (stream.Length != task.FileSize || hash != task.FileSha256)
                    throw new InvalidOperationException("本地文件已发生变化，请重新创建任务。");

                stream.Position = 0;

                await UploadAsync(task.BucketName, task.ObjectKey, path);
                // 持久化上传结果，回写失败后的重试不再读取本地文件或重复上传。
                var saved = await Db.Updateable<SmAliyunOssUploadTask>()
                    .SetColumns(x => x.ResultOSSUrl == url)
                    .Where(x => x.ID == taskId && x.Status == "Uploading").ExecuteCommandAsync();

                if (saved != 1)
                    throw new InvalidOperationException("上传结果保存失败，任务状态已改变。");
            }
            cancellationToken.ThrowIfCancellationRequested();
            await CompleteAsync(task, url);

            return url;
        }
        catch (Exception error)
        {
            // 不持久化 SDK 原始异常文本，避免请求签名或凭据进入任务表。
            var message = error is OperationCanceledException ? "调用已取消，可重试。"
                : error is InvalidOperationException ? error.Message
                : "执行失败：" + error.GetType().Name + "，请检查服务配置及文件。";
            try
            {
                await Db.Updateable<SmAliyunOssUploadTask>()
                    .SetColumns(x => new SmAliyunOssUploadTask { Status = "Failed", LastError = message })
                    .Where(x => x.ID == taskId && x.Status == "Uploading").ExecuteCommandAsync();
            }
            catch (Exception saveError)
            {
                throw new AggregateException("任务执行失败，且失败状态保存失败。", error, saveError);
            }
            throw;
        }
    }


    public async Task UploadAsync(string bucket, string objectKey, string path)
    {

        var endpoint = AppSettings.app(["AliyunOss", "Endpoint"]);
        if (endpoint.IsNullOrEmpty())
            throw new InvalidOperationException("缺少 AliyunOss:Endpoint 配置。");

        var accessKeyId = AppSettings.app(["AliyunOss", "AccessKeyId"]);
        if (accessKeyId.IsNullOrEmpty())
            throw new InvalidOperationException("缺少 AliyunOss:AccessKeyId 配置。");

        var accessKeySecret = AppSettings.app(["AliyunOss", "AccessKeySecret"]);
        if (accessKeySecret.IsNullOrEmpty())
            throw new InvalidOperationException("缺少 AliyunOss:AccessKeySecret 配置。");

        var region = AppSettings.app(["AliyunOss", "Region"]);
        if (region.IsNullOrEmpty())
            throw new InvalidOperationException("缺少 AliyunOss:Region 配置。");

        try
        {
            objectKey = objectKey.StartsWith("/") ? objectKey[1..] : objectKey;
            var client = new OssClient(endpoint, accessKeyId, accessKeySecret,
                new ClientConfiguration { SignatureVersion = SignatureVersion.V4 });
            client.SetRegion(region);
            // 必须等待 SDK 完成后再释放流或允许重试，不能用 WaitAsync 提前放弃仍在上传的请求。
            await Task<PutObjectResult>.Factory.FromAsync(
                (callback, state) => client.BeginPutObject(bucket, objectKey, path, callback, state),
                client.EndPutObject, null);
        }
        catch (Exception E)
        {

        }
    }

    private async Task CompleteAsync(SmAliyunOssUploadTask task, string url)
    {
        await Db.Ado.BeginTranAsync(IsolationLevel.ReadCommitted);
        try
        {
            if (task.SourceRecordId.HasValue)
            {
                await LockSourceAsync(task);
                // 创建和回写都锁同一业务行；在锁内选择最新任务，旧任务不能覆盖新任务。
                var peers = await Db.Queryable<SmAliyunOssUploadTask>()
                    .Where(x => x.SourceTableName == task.SourceTableName && x.SourceColumnName == task.SourceColumnName
                        && x.SourceRecordId == task.SourceRecordId && !x.IsDeleted && x.IsActive == true
                        && x.Status != "Cancelled")
                    .Select(x => new SmAliyunOssUploadTask { ID = x.ID, CreatedTime = x.CreatedTime }).ToListAsync();

                var latest = peers.OrderByDescending(x => x.CreatedTime).ThenByDescending(x => x.ID).FirstOrDefault();
                if (latest?.ID != task.ID)
                    throw new InvalidOperationException("该业务字段已有更新的上传任务，本任务不再回写。");

                await Db.Ado.ExecuteCommandAsync(
                    $"UPDATE {Quote(task.SourceTableName)} SET {Quote(task.SourceColumnName)}=@url WHERE {SourceWhere(task)}",
                    SourceParameters(task).Append(new SugarParameter("@url", url)).ToArray());
            }
            var now = DateTime.Now;
            var utcNow = DateTime.UtcNow;

            var completed = await Db.Updateable<SmAliyunOssUploadTask>()
                .SetColumns(x => new SmAliyunOssUploadTask
                { Status = "Succeeded", ResultOSSUrl = url, CompletedTime = now, CompletedTimeUtc = utcNow, LastError = null })
                .Where(x => x.ID == task.ID && x.Status == "Uploading" && !x.IsDeleted && x.IsActive == true)
                .ExecuteCommandAsync();

            if (completed != 1)
                throw new InvalidOperationException("任务状态发生变化，业务回写已回滚。");

            await Db.Ado.CommitTranAsync();
        }
        catch
        {
            await Db.Ado.RollbackTranAsync();
            throw;
        }
    }

    private void EnsureNoTransaction()
    {
        if (Db.Ado.Transaction != null)
            throw new InvalidOperationException("请在业务事务提交后调用上传任务方法。");
    }

    private void ValidateSource(SmAliyunOssUploadTask task)
    {
        if (task.SourceTableName == null && task.SourceColumnName == null && task.SourceRecordId == null)
            return;

        if (string.IsNullOrWhiteSpace(task.SourceTableName) || string.IsNullOrWhiteSpace(task.SourceColumnName)
            || !task.SourceRecordId.HasValue || task.SourceRecordId == Guid.Empty)
            throw new ArgumentException("来源表、来源字段及来源数据 ID 必须同时填写或全部为空。");

        if (!Regex.IsMatch(task.SourceTableName, @"\A[A-Za-z_][A-Za-z0-9_]{0,31}\z")
            || !Regex.IsMatch(task.SourceColumnName, @"\A[A-Za-z_][A-Za-z0-9_]{0,31}\z")
            || typeof(EU.Core.Model.Models.RootTkey.BaseEntity).GetProperties()
                .Any(x => string.Equals(x.Name, task.SourceColumnName, StringComparison.OrdinalIgnoreCase))
            || string.Equals(task.SourceTableName, nameof(SmAliyunOssUploadTask), StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("来源表或回写字段不允许使用。");

        //if (!_configuration.GetSection("AliyunOss:WriteBackTargets").GetChildren().Any(x =>
        //    x["TableName"] == task.SourceTableName && x["ColumnName"] == task.SourceColumnName))
        //    throw new ArgumentException("来源表及字段未配置在 AliyunOss:WriteBackTargets 白名单中。");
    }

    private string ValidateFilePath(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !Path.IsPathFullyQualified(value))
            throw new ArgumentException("必须提供本地文件的绝对路径。");
        //var root = Path.GetFullPath(RequiredSetting("LocalRoot"));
        var path = Path.GetFullPath(value);
        //var relative = Path.GetRelativePath(root, path);
        //if (relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar)
        //    || Path.IsPathRooted(relative) || path.Length > 512)
        //    throw new ArgumentException("文件必须位于 AliyunOss:LocalRoot 目录内。");
        //for (var current = new FileInfo(path) as FileSystemInfo; current != null;
        //    current = current is FileInfo file ? file.Directory : ((DirectoryInfo)current).Parent)
        //{
        //    if ((current.Attributes & FileAttributes.ReparsePoint) != 0)
        //        throw new ArgumentException("上传路径不允许包含符号链接或目录联接。");
        //}
        //var extensions = _configuration.GetSection("AliyunOss:AllowedExtensions").Get<string[]>();
        //if (extensions == null || !extensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase))
        //    throw new ArgumentException("文件扩展名未配置在 AliyunOss:AllowedExtensions 白名单中。");
        return path;
    }

    private FileStream OpenFile(string path)
    {
        var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous);
        //var maxSize = _configuration.GetValue<long?>("AliyunOss:MaxFileSizeBytes") ?? 104857600;
        //if (maxSize <= 0 || stream.Length > maxSize)
        //{
        //    stream.Dispose();
        //    throw new ArgumentException("文件大小超过 AliyunOss:MaxFileSizeBytes 限制。");
        //}
        return stream;
    }

    private string BuildResultUrl(SmAliyunOssUploadTask task)
    {
        var baseUrl = AppSettings.app(["AliyunOss", "OutEndpoint"]);
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri) || uri.Scheme != "https"
            || !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment) || !string.IsNullOrEmpty(uri.UserInfo))
            throw new InvalidOperationException("AliyunOss:PublicBaseUrl 必须是无查询参数的 HTTPS 地址。");
        var url = baseUrl + "/" + string.Join("/", task.ObjectKey.Split('/').Select(Uri.EscapeDataString));
        if (url.Length > 256) throw new ArgumentException("结果地址超过 ResultOSSUrl 的 256 字符限制，请缩短 OSS 目录前缀。");
        return url;
    }

    private string Quote(string name) => Db.CurrentConnectionConfig.DbType switch
    {
        SqlSugar.DbType.MySql => "`" + name + "`",
        SqlSugar.DbType.SqlServer => "[" + name + "]",
        _ => throw new NotSupportedException("业务回写当前支持 MySQL 和 SQL Server。")
    };

    private string SourceWhere(SmAliyunOssUploadTask task) => $"{Quote("ID")}=@sourceId AND {Quote("IsDeleted")}=@deleted"
        + $" AND {Quote("IsActive")}=@active"
        + (task.CompanyId.HasValue ? $" AND {Quote("CompanyId")}=@company" : $" AND {Quote("CompanyId")} IS NULL")
        + (task.GroupId.HasValue ? $" AND {Quote("GroupId")}=@group" : $" AND {Quote("GroupId")} IS NULL");

    private static SugarParameter[] SourceParameters(SmAliyunOssUploadTask task) =>
    [new("@sourceId", task.SourceRecordId), new("@deleted", false), new("@active", true),
        new("@company", task.CompanyId), new("@group", task.GroupId)];

    private async Task LockSourceAsync(SmAliyunOssUploadTask task)
    {
        // 即使值相同，UPDATE 仍会取得行写锁。不能用受影响行数判不存在：MySQL 可返回 0。
        await Db.Ado.ExecuteCommandAsync(
            $"UPDATE {Quote(task.SourceTableName)} SET {Quote(task.SourceColumnName)}={Quote(task.SourceColumnName)} WHERE {SourceWhere(task)}",
            SourceParameters(task));
        var count = await Db.Ado.GetIntAsync($"SELECT COUNT(*) FROM {Quote(task.SourceTableName)} WHERE {SourceWhere(task)}",
            SourceParameters(task));
        if (count != 1) throw new InvalidOperationException("来源记录不存在、已禁用或不属于当前公司/集团。");
    }
}
