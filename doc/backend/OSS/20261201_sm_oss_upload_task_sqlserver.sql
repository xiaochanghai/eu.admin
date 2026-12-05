if exists (select 1
            from  sysobjects
           where  id = object_id('SmAliyunOssUploadTask')
            and   type = 'U')
   drop table SmAliyunOssUploadTask
go

/*==============================================================*/
/* Table: SmAliyunOssUploadTask                                 */
/*==============================================================*/
create table SmAliyunOssUploadTask (
   ID                   uniqueidentifier     not null,
   CreatedBy            uniqueidentifier     null,
   CreatedTime          datetime             null,
   UpdateBy             uniqueidentifier     null,
   UpdateTime           datetime             null,
   ImportDataId         uniqueidentifier     null,
   ModificationNum      int                  null,
   Tag                  int                  null default 1,
   GroupId              uniqueidentifier     null,
   CompanyId            uniqueidentifier     null,
   BucketName           varchar(64)          null,
   ObjectKey            varchar(512)         null,
   LocalFilePath        varchar(512)         null,
   FileName             varchar(256)         null,
   FileSize             bigint               null,
   FileSha256           varchar(64)          null,
   Status               varchar(32)          null,
   AttemptCount         int                  null,
   StartedTimeUtc       datetime             null,
   StartedTime          datetime             null,
   CompletedTimeUtc     datetime             null,
   CompletedTime        datetime             null,
   ResultOSSUrl         varchar(256)         null,
   SourceTableName      varchar(32)          null,
   SourceColumnName     varchar(32)          null,
   SourceRecordId       uniqueidentifier     null,
   LastError            varchar(2000)        null,
   AuditStatus          varchar(32)          null,
   Remark               varchar(2000)        null,
   IsActive             bit                  null default 'true',
   IsDeleted            bit                  null default 'false',
   CurrentNode          varchar(32)          null,
   constraint PK_SMALIYUNOSSUPLOADTASK primary key nonclustered (ID)
)
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'ID')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'ID'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   'ID',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'ID'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'CreatedBy')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'CreatedBy'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '创建人',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'CreatedBy'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'CreatedTime')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'CreatedTime'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '创建时间',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'CreatedTime'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'UpdateBy')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'UpdateBy'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '修改人',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'UpdateBy'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'UpdateTime')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'UpdateTime'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '修改时间',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'UpdateTime'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'ImportDataId')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'ImportDataId'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '导入数据ID',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'ImportDataId'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'ModificationNum')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'ModificationNum'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '修改次数',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'ModificationNum'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'Tag')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'Tag'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '修改标志',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'Tag'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'GroupId')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'GroupId'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '集团ID',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'GroupId'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'CompanyId')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'CompanyId'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '公司ID',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'CompanyId'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'BucketName')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'BucketName'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '创建任务时的Bucket快照',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'BucketName'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'ObjectKey')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'ObjectKey'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   'OSS文件路径，包含文件名',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'ObjectKey'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'LocalFilePath')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'LocalFilePath'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '本地文件路径，包含文件名',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'LocalFilePath'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'FileName')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'FileName'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '原始文件名',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'FileName'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'FileSize')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'FileSize'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '文件大小',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'FileSize'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'FileSha256')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'FileSha256'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '文件SHA256小写十六进制快照',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'FileSha256'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'Status')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'Status'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '状态，Pending/Uploading/Cancelling/RetryWaiting/Succeeded/Failed/Cancelled',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'Status'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'AttemptCount')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'AttemptCount'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '执行次数',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'AttemptCount'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'StartedTimeUtc')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'StartedTimeUtc'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '开始时间UTC',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'StartedTimeUtc'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'StartedTime')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'StartedTime'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '开始时间',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'StartedTime'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'CompletedTimeUtc')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'CompletedTimeUtc'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '完成时间UTC',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'CompletedTimeUtc'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'CompletedTime')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'CompletedTime'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '完成时间',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'CompletedTime'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'ResultOSSUrl')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'ResultOSSUrl'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '公开地址',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'ResultOSSUrl'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'SourceTableName')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'SourceTableName'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '来源业务表名',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'SourceTableName'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'SourceColumnName')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'SourceColumnName'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '上传成功后回写的业务字段名',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'SourceColumnName'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'SourceRecordId')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'SourceRecordId'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '来源业务记录主键',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'SourceRecordId'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'LastError')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'LastError'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '错误',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'LastError'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'AuditStatus')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'AuditStatus'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '审核状态',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'AuditStatus'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'Remark')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'Remark'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '备注',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'Remark'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'IsActive')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'IsActive'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '有效标志',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'IsActive'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'IsDeleted')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'IsDeleted'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '删除标志',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'IsDeleted'
go

if exists(select 1 from sys.extended_properties p where
      p.major_id = object_id('SmAliyunOssUploadTask')
  and p.minor_id = (select c.column_id from sys.columns c where c.object_id = p.major_id and c.name = 'CurrentNode')
)
begin
   declare @CurrentUser sysname
select @CurrentUser = user_name()
execute sp_dropextendedproperty 'MS_Description', 
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'CurrentNode'

end


select @CurrentUser = user_name()
execute sp_addextendedproperty 'MS_Description', 
   '当前节点',
   'user', @CurrentUser, 'table', 'SmAliyunOssUploadTask', 'column', 'CurrentNode'
go
