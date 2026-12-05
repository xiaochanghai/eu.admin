-- MySQL 8.0 / InnoDB / utf8mb4；由用户提供的 SQL Server 脚本转换。
-- 保留原脚本删表重建语义：执行会删除 SmAliyunOssUploadTask 的全部现有数据。
-- 执行前选择目标数据库并备份；本脚本不是保留数据的升级迁移。
-- DDL 隐式提交，不能通过 ROLLBACK 恢复；恢复须使用执行前的结构与数据备份。
-- uniqueidentifier -> char(36)，bit -> tinyint(1)，datetime -> datetime(3)。
-- 保留源字段顺序、长度、可空性和默认值，不额外添加业务状态约束。
-- SQL Server 非聚集主键转换为 InnoDB 主键，物理上使用聚集主键。
-- 按仓库 BaseEntity 约束补充 IsActive、IsDeleted 索引；审计字段仍由现有 ORM 管理。

DROP TABLE IF EXISTS `SmAliyunOssUploadTask`;

CREATE TABLE `SmAliyunOssUploadTask` (
  `ID` char(36) NOT NULL COMMENT 'ID',
  `CreatedBy` char(36) NULL COMMENT '创建人',
  `CreatedTime` datetime(3) NULL COMMENT '创建时间',
  `UpdateBy` char(36) NULL COMMENT '修改人',
  `UpdateTime` datetime(3) NULL COMMENT '修改时间',
  `ImportDataId` char(36) NULL COMMENT '导入数据ID',
  `ModificationNum` int NULL COMMENT '修改次数',
  `Tag` int NULL DEFAULT 1 COMMENT '修改标志',
  `GroupId` char(36) NULL COMMENT '集团ID',
  `CompanyId` char(36) NULL COMMENT '公司ID',
  `BucketName` varchar(64) NULL COMMENT '创建任务时的Bucket快照',
  `ObjectKey` varchar(512) NULL COMMENT 'OSS文件路径，包含文件名',
  `LocalFilePath` varchar(512) NULL COMMENT '本地文件路径，包含文件名',
  `FileName` varchar(256) NULL COMMENT '原始文件名',
  `FileSize` bigint NULL COMMENT '文件大小',
  `FileSha256` varchar(64) NULL COMMENT '文件SHA256小写十六进制快照',
  `Status` varchar(32) NULL COMMENT '状态，Pending/Uploading/Cancelling/RetryWaiting/Succeeded/Failed/Cancelled',
  `AttemptCount` int NULL COMMENT '执行次数',
  `StartedTimeUtc` datetime(3) NULL COMMENT '开始时间UTC',
  `StartedTime` datetime(3) NULL COMMENT '开始时间',
  `CompletedTimeUtc` datetime(3) NULL COMMENT '完成时间UTC',
  `CompletedTime` datetime(3) NULL COMMENT '完成时间',
  `ResultOSSUrl` varchar(256) NULL COMMENT '公开地址',
  `SourceTableName` varchar(32) NULL COMMENT '来源业务表名',
  `SourceColumnName` varchar(32) NULL COMMENT '上传成功后回写的业务字段名',
  `SourceRecordId` char(36) NULL COMMENT '来源业务记录主键',
  `LastError` varchar(2000) NULL COMMENT '错误',
  `AuditStatus` varchar(32) NULL COMMENT '审核状态',
  `Remark` varchar(2000) NULL COMMENT '备注',
  `IsActive` tinyint(1) NULL DEFAULT 1 COMMENT '有效标志',
  `IsDeleted` tinyint(1) NULL DEFAULT 0 COMMENT '删除标志',
  `CurrentNode` varchar(32) NULL COMMENT '当前节点',
  PRIMARY KEY (`ID`),
  KEY `index_SmAliyunOssUploadTask_Enabled` (`IsActive`),
  KEY `index_SmAliyunOssUploadTask_IsDeleted` (`IsDeleted`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci
  COMMENT='阿里云OSS上传任务表';
