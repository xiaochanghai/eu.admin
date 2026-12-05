# 后端开发文档索引

本目录存放 `eu.core/**` 的后端开发、架构、数据库和交付约束文档。

项目级功能与架构入口：

- [EU-Admin 项目说明索引](../eu-admin-guide/README.md)
- [完整功能模块地图](../eu-admin-guide/功能模块地图.md)
- [系统架构总览](../eu-admin-guide/系统架构总览.md)
- [实现链路与源码索引](../eu-admin-guide/实现链路与源码索引.md)
- [业务模块实现明细](../eu-admin-guide/业务模块实现明细.md)
- [系统模块实现明细](../eu-admin-guide/系统模块实现明细.md)
- [实现核查报告](../eu-admin-guide/实现核查报告.md)

## 入口

- [依赖安全更新](依赖安全更新.md)
- 前端配置接口：[`SmConfig.md`](SmConfig.md)
- 系统配置缓存：[`ConfigCache.md`](ConfigCache.md)
- OSS 文件上传任务开发设计：[`OSS/OSS文件上传任务开发设计.md`](OSS/OSS文件上传任务开发设计.md)（含 MySQL、SQL Server 配套建表脚本，待实现）
- Agent 强制约束：[`../../eu.core/AGENTS.md`](../../eu.core/AGENTS.md)
- 数据库表设计硬约束：[`数据库表设计约束.md`](数据库表设计约束.md)
- SmModule 页面元数据专题索引：[`SmModule/README.md`](SmModule/README.md)
- 后端解决方案：[`../../eu.core/EU.Core.sln`](../../eu.core/EU.Core.sln)

新增后端开发文档应放在本目录或其按模块划分的子目录中；行为、API、数据库、宿主生命周期或发布方式变化时，应同步更新对应事实源和本索引。
