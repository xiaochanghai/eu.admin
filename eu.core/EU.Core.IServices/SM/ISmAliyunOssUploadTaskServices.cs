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
namespace EU.Core.IServices;

/// <summary>
/// 阿里云OSS上传任务表(自定义服务接口)
/// </summary>	
public interface ISmAliyunOssUploadTaskServices : IBaseServices<SmAliyunOssUploadTask, SmAliyunOssUploadTaskDto, InsertSmAliyunOssUploadTaskInput, EditSmAliyunOssUploadTaskInput>
{
    /// <summary>创建任务并发送 RabbitMQ 消息，返回任务 ID；由 Jobs 异步上传。</summary>
    /// <exception cref="OssTaskPublishException">任务已创建但消息投递未确认，异常包含可补发的 TaskId。</exception>
    Task<Guid> CreateTaskAsync(CreateOssUploadTaskInput input, CancellationToken cancellationToken = default);

    /// <summary>上传指定任务并回写来源字段。成功任务重复调用直接返回已有地址。</summary>
    /// <remarks>旧版 OSS SDK 不支持取消正在进行的上传；取消在上传前及上传完成保存结果后检查。</remarks>
    Task<string> UploadAsync(Guid taskId, CancellationToken cancellationToken = default);


    /// <summary>
    /// 
    /// </summary>
    /// <param name="bucket"></param>
    /// <param name="objectKey"></param>
    /// <param name="path"></param>
    /// <returns></returns>
    Task UploadAsync(string bucket, string objectKey, string path);
}
