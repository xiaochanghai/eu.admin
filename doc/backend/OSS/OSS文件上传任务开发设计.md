# OSS 文件上传任务开发设计

本文按 2026-12-05 当前工作区源码整理。本次分类为 DOCS，仅更新本文，不修改代码、配置及 SQL，不表示运行时行为已变化或已完成生产验收。

## 1. 当前实现与事实源

业务代码提交本地文件路径，创建 SmAliyunOssUploadTask 记录并发送 RabbitMQ 通知；Jobs 消费任务 ID，上传 OSS、保存结果，并可回写来源业务字段。API 与 Jobs 必须能够访问同一份文件，消息不携带文件内容。

| 组件 | 源码 |
| --- | --- |
| 创建参数 | [CreateOssUploadTaskInput.cs](../../../eu.core/EU.Core.Model/Insert/SM/CreateOssUploadTaskInput.cs) |
| 实体 | [SmAliyunOssUploadTask.cs](../../../eu.core/EU.Core.Model/Entity/SM/SmAliyunOssUploadTask.cs) |
| 接口 | [ISmAliyunOssUploadTaskServices.cs](../../../eu.core/EU.Core.IServices/SM/ISmAliyunOssUploadTaskServices.cs) |
| 创建、上传、回写 | [SmAliyunOssUploadTaskServices.cs](../../../eu.core/EU.Core.Services/SM/SmAliyunOssUploadTaskServices.cs) |
| 测试入口 | [SmAliyunOssUploadTaskController.cs](../../../eu.core/EU.Core.Api/Controllers/SM/SmAliyunOssUploadTaskController.cs) |
| 消费入口 | [TaskCenter.cs](../../../eu.core/EU.Core.Jobs/TaskCenter.cs) |
| 宿主与注入 | [Program.cs](../../../eu.core/EU.Core.Jobs/Program.cs)、[Helper.cs](../../../eu.core/EU.Core.Jobs/Helper.cs) |
| 消息封装 | [RabbitMQHelper.cs](../../../eu.core/Src/EU.Core.Common/Helper/RabbitMQHelper.cs) |
| 路径根目录 | [FileHelper.cs](../../../eu.core/Src/EU.Core.Common/Helper/FileHelper.cs) |

当前没有创建幂等键、数据库补投扫描、租约及心跳、最大执行次数、延迟重试、取消接口、上传进度、文件清理互斥或完成事件。旧设计中这些能力“已实现、已测试”的结论不适用于当前代码。

## 2. 接口与参数

```csharp
Task<Guid> CreateTaskAsync(CreateOssUploadTaskInput input,
    CancellationToken cancellationToken = default);
Task<string> UploadAsync(Guid taskId,
    CancellationToken cancellationToken = default);
```

创建返回任务 ID，不等待上传；执行返回 URL。已成功任务直接返回已有地址，不查询远端对象。

| 参数 | 实际含义 |
| --- | --- |
| LocalFilePath | 如 /files/112233.jpg；原值同时保存为 LocalFilePath 和 ObjectKey |
| ObjectKeyPrefix | 默认 uploads，仍校验路径段与控制字符，但不参与实际 ObjectKey 生成 |
| SourceTableName / SourceColumnName / SourceRecordId | 全空则不回写；填写时必须三项齐全且 ID 非空 |
| Remark | 可选，创建时最多 2000 字符 |

当前测试路由为 GET /api/SmAliyunOssUploadTask/TestUpload，带 AllowAnonymous，硬编码创建 /files/112233.jpg 的任务，返回 ServiceResult.OprateSuccess()，没有返回任务 ID。它会写任务、发消息，不是只读检查或正式文件接收接口；上线前需处理匿名测试入口。

没有专用 Cancel、Retry、Repair、BatchGet 或签名文件回执接口，通用 CRUD 不代表这些状态协议已经实现。

## 3. 实体与 SQL

实际表名为 **SmAliyunOssUploadTask**，继承 BasePoco → BaseEntity，公共字段遵循[数据库表设计约束](../数据库表设计约束.md)。以下仅为 ORM 声明，不是实际数据库结构验证结果。

| 业务字段 | 类型 / 长度 |
| --- | --- |
| BucketName | string(64) |
| ObjectKey / LocalFilePath | string(512) |
| FileName | string(256) |
| FileSize / FileSha256 | long? / string(64) |
| Status / AttemptCount | string(32) / int? |
| StartedTime / StartedTimeUtc | DateTime? |
| CompletedTime / CompletedTimeUtc | DateTime? |
| ResultOSSUrl | string(256) |
| SourceTableName / SourceColumnName | string(32) |
| SourceRecordId | Guid? |
| LastError / Remark | string(2000) |

上述业务字段 ORM 均标注可空。状态注释包含 Cancelling、Cancelled，但没有完整转换实现。开始和完成时间同时记录应用本地时间与 UTC；失败分支不设置完成时间。

[MySQL 脚本](20261201_sm_oss_upload_task_mysql.sql)和[SQL Server 脚本](20261201_sm_oss_upload_task_sqlserver.sql)仍创建旧设计的 **SmOssUploadTask**，包含 CallerCode、IdempotencyKey、StateVersion、租约等字段，缺少当前来源回写字段，长度也有差异。它们不能作为当前实体的直接建表或迁移脚本。本次不修改或执行 SQL，不能以旧脚本推断当前部署结构正确。

## 4. 创建与文件路径

创建顺序：校验输入和取消令牌 → 拼接并规范化路径 → 新建 Guid、Pending 和 AttemptCount=0 → 保存 Bucket 与来源 → 校验部分字段长度 → 读取大小及 SHA256 → 检查无外部事务 → 短事务插入并提交 → 发送任务 ID → 返回。

每次调用都新建任务，没有创建幂等。同路径会指向同一对象，不是按任务 ID 隔离对象；输入模型关于按任务 ID 生成文件名的注释已与赋值不一致。

GetPhysicsPath() 返回 Environment.CurrentDirectory 加目录分隔符和 wwwroot。服务直接拼接 LocalFilePath，再调用 Path.GetFullPath；示例对应当前工作目录下 wwwroot/files/112233.jpg。API 和 Jobs 工作目录可不同，须保证映射到相同文件；当前无独立共享根目录配置。

SDK 调用前只去掉对象键开头第一个斜杠：

```csharp
objectKey = objectKey.StartsWith("/") ? objectKey[1..] : objectKey;
```

实际对象键是 files/112233.jpg，数据库仍保留 /files/112233.jpg。多重前导斜杠不会全部删除。

根目录包含关系、符号链接、扩展名白名单、最大大小限制目前均被注释。绝对路径规范化不代表防止目录穿越，不应直接开放任意路径给不可信调用者。

## 5. RabbitMQ 行为

常量 CLIENT_ID_ALIYUN_OSS_UPLOAD 对应队列 TASK-ALIYUN-OSS-UPLOAD。消息为 UTF-8 Guid 字符串，不是 JSON。

队列和消息持久化，但 publisher confirms 及其跟踪关闭，mandatory=false。字符串 SendMsgAsync 捕获异常返回 false，创建服务未检查该值，也没有补投扫描。返回任务 ID 不保证消息送达或任务最终执行；接口关于 OssTaskPublishException 的注释不对应当前实现。

Jobs 在 RabbitMQ:Enabled=true 时订阅 OSS，与 MQTT 开关无关。每条有效消息从宿主 IServiceScopeFactory 创建异步作用域，解析服务并等待执行后释放。公共 helper 支持 Func<string, Task<ConsumeAction>>，同步字符串回调保持兼容，等待回调后手工确认，prefetch=1、通道消费分发并发=1；不等于跨实例全局并发限制。

| 消费结果 | 消息处理 |
| --- | --- |
| 无效或空 Guid | Rehect，NACK 且不重新入队 |
| 上传服务正常返回 | Accept，ACK |
| 服务解析或执行异常 | 记录异常，Retry，NACK 并立即重新入队 |

不存在、停用或状态不允许上传的任务也会重复入队。当前没有次数上限、业务退避或本模块死信配置，持续失败可能形成热循环。

## 6. 执行状态和上传结果

先查未删除且启用的任务，Succeeded 直接返回。其他任务先校验来源、构建 URL，然后条件领取。

| 起点 | 目标 | 条件或动作 |
| --- | --- | --- |
| 新建 | Pending | 次数为 0 |
| Pending / Failed / RetryWaiting | Uploading | 条件更新成功，次数加 1，设置开始时间，清空完成时间及错误 |
| Uploading | Succeeded | 完成事务提交，保存 URL 和完成时间 |
| Uploading | Failed | 执行 try 内异常时尝试保存错误，再抛出 |

领取失败抛出异常。领取前的来源或 URL 校验异常不进入后续失败保存分支。RetryWaiting 只是允许领取状态，没有等待调度实现；没有 Uploading 租约恢复，进程中断可留下无法再次领取的任务。

无 ResultOSSUrl 时重新核对文件长度和 SHA256，再调用服务自身 UploadAsync(bucket, objectKey, path)。SDK 用路径重新打开文件，不是上传刚校验的流。返回后先独立保存 URL，再执行完成事务。已有 URL 的重试跳过文件和 OSS 上传，只继续完成事务，不复核远端对象。

SDK 为 Aliyun.OSS.SDK.NetCore 2.14.1，使用 V4 签名、SetRegion 和 Task.Factory.FromAsync 包装 BeginPutObject/EndPutObject。没有远端元数据复核、ETag 持久化或进度上报。

**当前 SDK 重载的空 catch 会吞掉上传异常。** 配置缺失检查在 try 之前，仍会抛出；实际 SDK 失败却可能正常返回，随后保存 URL、回写业务字段、标记成功并 ACK。当前 Succeeded 不能可靠证明云端对象存在，这是待修复项，本次未修改代码。

URL 读取 AliyunOss:OutEndpoint，要求无查询参数、片段或用户信息的绝对 HTTPS 地址。以 baseUrl、斜杠、按段转义的原始 ObjectKey 拼接，最多 256 字符；前导和尾部斜杠未统一处理，示例输入会产生双斜杠。异常文案仍写 PublicBaseUrl，实际键是 OutEndpoint。

## 7. 来源回写

来源三项全空时仅完成任务。填写时表名、字段名须为字母或下划线开头、最长 32 字符的合法标识符；禁止回写 BaseEntity 公共属性和任务表自身。SQL 值参数化，标识符校验后按数据库引用。

CompleteAsync 使用 ReadCommitted 事务：同值 UPDATE 锁定来源行 → 检查存在、启用、未删除和公司/集团匹配 → 查询同来源有效且非 Cancelled 任务 → 按 CreatedTime 降序及 ID 降序取最新任务 → 非最新则拒绝，否则回写 URL → 条件标记 Succeeded 并提交。完成条件更新失败会回滚业务回写。

回写标识符引用仅支持 MySQL、SQL Server。创建侧 LockSourceAsync 已注释，不能宣称创建与完成采用完整共同锁协议，仍需验证并发创建与完成。WriteBackTargets 白名单、UploadAsync 中的用户公司/集团权限检查也被注释；来源 SQL 的公司/集团条件不能替代完整授权或租户隔离。

## 8. 配置、依赖注入与生命周期

配置通过 AppSettings 读取，本文不记录真实凭据和地址。

| 配置项 | 当前作用 |
| --- | --- |
| RabbitMQ:Enabled | Jobs 消费开关 |
| RabbitMQ:Connection / Port / UserName / Password | 公共 helper 连接配置 |
| AliyunOss:BucketName | 创建时 Bucket 快照 |
| AliyunOss:Endpoint | 上传端点 |
| AliyunOss:AccessKeyId / AccessKeySecret | SDK 凭据 |
| AliyunOss:Region | V4 签名区域 |
| AliyunOss:OutEndpoint | 结果 URL 基地址 |

当前不使用旧设计的 StorageProfiles、SharedFileRoot、扫描、租约和重试额度参数。LocalRoot、AllowedExtensions、MaxFileSizeBytes、WriteBackTargets 对应检查被注释，配置存在不表示限制生效。

服务构造函数目前仅依赖 IBaseRepository<SmAliyunOssUploadTask>，不再依赖 IConfiguration 或 IAliyunOssTaskStorage。Jobs 通过 AddAppServices 注册服务和仓储，AppSettings 初始化配置。仓库虽保留 AliyunOssTaskStorage 实现，但当前上传链路未调用它。历史 IConfiguration 解析异常应结合实际运行程序集判断；将来恢复构造依赖时仍需同步宿主注册，自动扫描不会注册任意依赖或对象属性。

Program 向 TaskCenter 和执行服务传递停止令牌。服务在开始、哈希计算及上传返回后检查取消，SDK 路径上传未接收取消令牌，不能保证中止在途传输。

公共 helper 的消费循环仍由内部后台任务运行，入口返回仅代表启动。Jobs 无完整的在途上传等待及 hosted service 反序停止；StartHostedServicesAsync 仍只在 MQTT 开启时调用。不能宣称已实现取消结束确认、优雅退出或崩溃自动恢复。

## 9. 待完善与验收

待完善：SDK 异常传播、发布失败补偿、键与 URL 规范化、同路径对象覆盖策略、路径及回写白名单、匿名测试入口、重试退避和上限、Uploading 恢复、创建/回写并发保护、SDK 取消及宿主停止等待、SQL 与实体对齐。

后续至少验证成功上传和对象访问、SDK 失败不误报成功、Broker 不可用、无效消息、文件缺失或哈希变化、重复消息、回写失败后重试、并发领取与来源任务创建、Jobs 中断、不同工作目录、MySQL/SQL Server 回写。数据库和云端验证须在授权的隔离环境执行。

本次仅核对源码、工作区差异和 SQL 文本，没有运行构建、测试、数据库脚本或外部联调，不沿用旧文档中测试通过及租约、清理互斥已实现的结论。

上线前核对实际 SmAliyunOssUploadTask 表，处理成功语义和访问边界问题，再验证文件可见性、配置、消息执行。回滚应停止生产和消费，保留任务、本地文件及对象，不直接删表，不依据当前成功标记自动清理。本文不提供未经验证的数据库迁移步骤。
