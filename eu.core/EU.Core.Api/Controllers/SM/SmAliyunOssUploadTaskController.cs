/*  代码由框架生成,任何更改都可能导致被代码生成器覆盖，可自行修改。
* SmAliyunOssUploadTask.cs
*
* 功 能： N / A
* 类 名： SmAliyunOssUploadTask
*
* Ver    变更日期 负责人  变更内容
* ───────────────────────────────────
* V1.0  2026/12/1 23:31:02  SahHsiao   初版
*
* Copyright(c) 2026 SUZHOU EU Corporation. All Rights Reserved.
*┌──────────────────────────────────┐
*│　此技术信息为本公司机密信息，未经本公司书面同意禁止向第三方披露．　│
*│　版权所有：SahHsiao                                │
*└──────────────────────────────────┘
*/
namespace EU.Core.Api.Controllers;

/// <summary>
/// 阿里云OSS上传任务表(Controller)
/// </summary>
[ApiController, GlobalActionFilter]
[Authorize(Permissions.Name), ApiExplorerSettings(GroupName = Grouping.GroupName_SM)]
public class SmAliyunOssUploadTaskController : BaseController<ISmAliyunOssUploadTaskServices, SmAliyunOssUploadTask, SmAliyunOssUploadTaskDto, InsertSmAliyunOssUploadTaskInput, EditSmAliyunOssUploadTaskInput>
{
    public SmAliyunOssUploadTaskController(ISmAliyunOssUploadTaskServices service) : base(service)
    {
    }
}