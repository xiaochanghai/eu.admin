using EU.Core.Common;
using EU.Core.Common.Const;
using EU.Core.Common.Helper;
using EU.Core.Common.LogHelper;
using EU.Core.IServices;
using EU.Core.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace EU.Core.Jobs;

/// <summary>
/// 任务处理中心
/// </summary>
public class TaskCenter
{
    private readonly ISchedulerCenter _schedulerCenter;
    private readonly IServiceScopeFactory _scopeFactory;

    static TaskCenter()
    {
        //ReloadOnChange = true 当appsettings.json被修改时重新加载

    }

    /// <summary>
    /// 初始化
    /// </summary>
    public TaskCenter(ISchedulerCenter schedulerCenter, IServiceScopeFactory scopeFactory)
    {
        _schedulerCenter = schedulerCenter;
        _scopeFactory = scopeFactory;
    }

    #region 启动任务服务
    /// <summary>
    /// 启动任务服务
    /// </summary>
    public async Task Start(CancellationToken cancellationToken = default)
    {
        await _schedulerCenter.InitJobAsync();
        if (AppSettings.app(["RabbitMQ", "Enabled"]).ObjToBool())
        {
            Logger.WriteLog("[Task]启动消息订阅");
            await RabbitMQHelper.ConsumeMsgAsync<TaskMsg>(RabbitMQConsts.CLIENT_ID_TASK_JOB, msg =>
            {
                ThreadPool.QueueUserWorkItem(TaskHelper.TaskHandleAsync, msg);
                return ConsumeAction.Accept;
            }, cancellationToken);

            await RabbitMQHelper.ConsumeMsgAsync(RabbitMQConsts.CLIENT_ID_ALIYUN_OSS_UPLOAD, async msg =>
            {
                if (!Guid.TryParse(msg, out var taskId) || taskId == Guid.Empty)
                    return ConsumeAction.Rehect;

                try
                {
                    await using var scope = _scopeFactory.CreateAsyncScope();
                    var service = scope.ServiceProvider.GetRequiredService<ISmAliyunOssUploadTaskServices>();
                    await service.UploadAsync(taskId, cancellationToken);
                    return ConsumeAction.Accept;
                }
                catch (Exception ex)
                {
                    Logger.WriteLog("RabbitMQ", $"OSS 上传任务 {taskId} 消费失败: {ex}");
                    return ConsumeAction.Retry;
                }
            }, cancellationToken);
        }
        else Logger.WriteLog("[Task] 未启动消息订阅");
        //RabbitMQHelper.ConsumeMsg<TaskMonitor>(RabbitMQConsts.CLIENT_ID_TASK_MONITOR, msg =>
        //{
        //    Logger.WriteLog($"[Task] {RabbitMQConsts.CLIENT_ID_TASK_MONITOR} msg:{msg}");
        //    return ConsumeAction.Accept;
        //});
    }

    #endregion

}