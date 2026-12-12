using EU.Core.Common;
using EU.Core.Model.ViewModels.Extend;
using Microsoft.AspNetCore.Mvc;

namespace EU.Core.IServices;

/// <summary>
/// IPayServices
/// </summary>	
public interface ICommonServices : IBaseServices<SmModules, SmModulesDto, InsertSmModulesInput, EditSmModulesInput>
{
    /// <summary>
    /// 自定义列模块数据返回
    /// </summary>
    /// <param name="filter">filter</param>
    /// <param name="moduleCode">模块代码</param>
    /// <returns></returns>
    Task<GridListReturn> QueryByFilter(QueryFilter filter, string moduleCode);

    /// <summary>
    /// 清空缓存
    /// </summary>
    Task<ServiceResult> ClearCache();

    /// <summary>
    /// Excel导出
    /// </summary>
    /// <param name="moduleCode"></param>
    /// <param name="paramData"></param>
    /// <param name="sorter"></param>
    /// <param name="exportExcelColumns"></param>
    /// <returns></returns>

    Task<ServiceResult<Guid>> ExportExcelAsync(QueryFilter filter, string moduleCode);

    Task<ServiceResult<ImportExcelResult>> ImportExcelAsync(ImportExcelForm import, string moduleCode);

    Task<ServiceResult> TransferExcelData(TransferExcelRequest request);

    Task<ServiceResult<List<ComboGridData>>> ComboGridData(string parentColumn, string parentId, int? current, int? pageSize, string code, string[] items, string key);
    Task<ServiceResult<List<ComboGridData>>> GetComboGridData([FromBody] ComboGridDataBody body);

    Task<ServiceResult<Guid>> Add(string moduleCode, object insertModel);

    Task<ServiceResult<Guid>> Update(string moduleCode, Guid id, object entity);

    Task<ServiceResult> Delete(string moduleCode, Guid id);
    Task<ServiceResult> Delete(string moduleCode, List<Guid> ids);

    Task<ServiceResult<object>> Query(string moduleCode, Guid id);

    /// <summary>
    /// 获取Excel导入结果
    /// </summary>
    /// <param name="importDataId">导入数据ID</param>
    /// <param name="templateId">模板ID</param>
    /// <returns></returns>
    Task<ServiceResult<ImportExcelResult>> QueryImportExcelResultAsync(Guid importDataId, Guid templateId);

    Task<OssUploadGrant> CreateGrant(OssUploadSignInput input);
    Task<Guid> CompleteAsync(string ticket, CancellationToken cancellationToken);

    /// <summary>校验已确认的通用 OSS 附件及对象，返回公开下载地址。</summary>
    Task<string> GetDownloadUrlAsync(FileAttachment attachment, CancellationToken cancellationToken);

}
