using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.ReportsManager.Api.Controllers.v1.Common;
using CF.ReportsManager.Api.Models;
using CF.Shared.Models;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Constants;
using CF.Shared.Services.Helpers;
using CF.Shared.Services.Localizations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Xml;

namespace CF.ReportsManager.Api.Services.Reports.Impl
{
    /// <summary>
    /// The Repor service implementation
    /// </summary>
    public class ReportService : BaseService, IReportService
    {
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRepository<ReportEntity> _repositoryReport;
        private readonly IRepository<RolesReportEntity> _repositoryReportRoles;
        private readonly IRepository<ApplicationReportEntity> _repositoryReportApplications;
        private readonly IRepository<ReportTypeEntity> _repositoryReportTypes;
        private readonly ILocalizationsService _localizationsService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="configuration"></param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="localizationsService"></param>
        /// <param name="httpContext"></param>
        /// <param name="sender">The sender.</param>
        public ReportService(CFDbContext context,
            IConfiguration configuration,
            IMapper mapper,
            ILogger<ReportService> logger,
            ILocalizationsService localizationsService,
            IHttpContextAccessor httpContext,
            IEventSender sender) : base(httpContext)
        {
            if (sender is null)
            {
                throw new ArgumentNullException(nameof(sender));
            }

            _repositoryReport = new GenericRepository<ReportEntity>(context);

            ((GenericRepository<ReportEntity>)_repositoryReport).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _repositoryReportRoles = new GenericRepository<RolesReportEntity>(context);
            _repositoryReportApplications = new GenericRepository<ApplicationReportEntity>(context);
            _repositoryReportTypes = new GenericRepository<ReportTypeEntity>(context);

            _localizationsService = localizationsService;
            _configuration = configuration;
            _logger = logger;
            _mapper = mapper;
        }

        /// <summary>
        /// Get the list of data sources.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        /// 
        public List<DataSourceModel> GetDataSources()
        {
            var count = 0;
            List<DataSourceModel> dataSourceList = new List<DataSourceModel>();

            //getting all db sources from configuration file.
            var getDbs = _configuration.GetSection("DBConnections").GetChildren().Select(s => s.Key).ToList();

            foreach (var db in getDbs)
            {
                DataSourceModel dataSourceObj = new DataSourceModel();
                dataSourceObj.Id = ++count;
                dataSourceObj.DataSourceName = db;
                dataSourceList.Add(dataSourceObj);
            }
            return dataSourceList;
        }

        /// <summary>
        /// Get the list of data sources.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        /// 
        public async Task<IEnumerable<ReportTypesModel>> GetReportTypes()
        {
            var result = await _repositoryReportTypes.GetAllActiveAsync("Id desc");

            return result.List.Select(x =>
            {
                var model = _mapper.Map<ReportTypesModel>(x);
                return model;

            }).ToList();
        }

        /// <summary>
        /// download the report.
        /// </summary>
        /// <param name="controller"></param>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A address Model.</returns>
        public async Task<FileContentResult> DownloadReport(AdminReportsController controller, int id)
        {
            try
            {
                var entityReports = _repositoryReport.Query(a => a.Id == id);
                var result = await entityReports.FirstOrDefaultAsync();

                if (entityReports is null)
                {
                    return null;
                }

                byte[] fileBytes = System.Text.UTF8Encoding.UTF8.GetBytes(result.XmlContent);
                var fileName = result.ReportName + ".repx";
                var contentType = "application/octet-stream";

                return controller.File(fileBytes, contentType, fileName);
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
            }
            return null;
        }

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        /// 
        public async Task<PagedResult<ReportsModel>> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            await Task.CompletedTask;

            _logger.LogInformation("Get all reports Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<ReportsModel> result = null;
            try
            {
                QueryResult<ReportEntity> queryResult = _repositoryReport.Get(queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber,
                       x => x.ReportType);

                int total = queryResult.Count;
                IEnumerable<ReportEntity> list = queryResult.List;

                result = new PagedResult<ReportsModel>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x =>
                         {
                             var model = _mapper.Map<ReportsModel>(x);

                             model.ReportName = ILocalizationsService.CreateUniqueKey($"{model.Id}_1", ScreenIds.ReportUploadScreenId);
                             model.ReportMenuName = ILocalizationsService.CreateUniqueKey($"{model.Id}_2", ScreenIds.ReportUploadScreenId);
                             model.Description = ILocalizationsService.CreateUniqueKey($"{model.Id}_3", ScreenIds.ReportUploadScreenId);
                             return model;
                         }).ToList(),
                         queryStringParams.PageSize
                     );
            }
            catch (ArgumentException e)
            {
                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
            
            return result;
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An list of all active addresses.</returns>
        public async Task<IEnumerable<ReportsModel>> GetActive()
        {
            var result = await _repositoryReport.GetAllActiveAsync("Id desc");

            return result.List.Select(x =>
            {
                var model = _mapper.Map<ReportsModel>(x);

                model.ReportName = ILocalizationsService.CreateUniqueKey($"{model.Id}_1", ScreenIds.ReportUploadScreenId);
                model.ReportMenuName = ILocalizationsService.CreateUniqueKey($"{model.Id}_2", ScreenIds.ReportUploadScreenId);
                model.Description = ILocalizationsService.CreateUniqueKey($"{model.Id}_3", ScreenIds.ReportUploadScreenId);

                return model;
            }).ToList();
        }

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A address Model.</returns>
        public async Task<ReportsModel> Get(int id)
        {
            var entityReports = _repositoryReport.Query(a => a.Id == id)
                                                .Include(s => s.RolesReports)
                                                .ThenInclude(d => d.Role)
                                                .Include(v => v.ApplicationsReport)
                                                .ThenInclude(b => b.Application)
                                                .Include(x => x.ReportType);

            ReportEntity result = await entityReports.FirstOrDefaultAsync();

            if (result is null)
            {
                return null;
            }

            var model = _mapper.Map<ReportsModel>(result);

            model.Applications = _mapper.Map<List<ApplicationModel>>(result.ApplicationsReport.Select(s => s.Application));
            model.Roles = _mapper.Map<List<RolesModel>>(result.RolesReports.Select(d => d.Role));
            model.DataSource = GetDataSources().Where(a => a.DataSourceName == model.DataSourceName).FirstOrDefault();

            model.ReportName = ILocalizationsService.CreateUniqueKey($"{model.Id}_1", ScreenIds.ReportUploadScreenId);
            model.ReportMenuName = ILocalizationsService.CreateUniqueKey($"{model.Id}_2", ScreenIds.ReportUploadScreenId);
            model.Description = ILocalizationsService.CreateUniqueKey($"{model.Id}_3", ScreenIds.ReportUploadScreenId);

            _logger.LogInformation("Get {ReportUILabelEntity} of id: {ReportsEntityId}", nameof(ReportEntity), result.Id);

            return model;
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <param name="file"></param>
        /// <returns>An ActionResult.</returns>
        /// <returns>An null if input parameters are not valid.</returns>
        public ReportsModel Post(ReportsModel model, IFormFile file)
        {
            if (file == null) return null;

            using var trans = _repositoryReport.GetTransaction();
            try
            {
                //read xml file as a string and store in db
                MemoryStream ms = new MemoryStream();
                file.CopyTo(ms);
                var fileBytes = ms.ToArray();
                string xmlString = System.Text.UTF8Encoding.UTF8.GetString(fileBytes);

                var reportEntity = _mapper.Map<ReportEntity>(model);
                reportEntity.XmlContent = xmlString;
                _repositoryReport.Insert(reportEntity);
                _repositoryReport.SaveChanges(UserName);

                //saving roles list against report
                if (model.RolesIds != null && model.RolesIds.Count() > 0)
                {
                    foreach (var role in model.RolesIds)
                    {
                        RolesReportEntity entityRoles = new RolesReportEntity();
                        entityRoles.ReportId = reportEntity.Id;
                        entityRoles.RoleId = role;

                        _repositoryReportRoles.Insert(entityRoles);
                    }
                    _repositoryReportRoles.SaveChanges(UserName);
                }

                //saving appliication list against report
                if (model.ApplicationIds != null && model.ApplicationIds.Count() > 0)
                {
                    foreach (var application in model.ApplicationIds)
                    {
                        ApplicationReportEntity entityApplications = new ApplicationReportEntity();
                        entityApplications.ReportId = reportEntity.Id;
                        entityApplications.ApplicationId = application;

                        _repositoryReportApplications.Insert(entityApplications);
                    }
                    _repositoryReportApplications.SaveChanges(UserName);
                }

                ReportsModel response = _mapper.Map<ReportsModel>(reportEntity);

                //Add key to Translation table if it not exist already
                UpsertLocalizationKeys(reportEntity.Id, model);

                _logger.LogInformation("{ReportUILabelEntity} inserted with id: {ReportsEntityId}", nameof(ReportEntity), reportEntity.Id);

                trans.Commit();

                return response;
            }
            catch (Exception e)
            {
                trans.Rollback();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// Update or insert localization keys
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        private void UpsertLocalizationKeys(int id, ReportsModel model)
        {
            _localizationsService.UpsertKey($"{id}_1", model.ReportName, ScreenIds.ReportUploadScreenId);
            _localizationsService.UpsertKey($"{id}_2", model.ReportMenuName, ScreenIds.ReportUploadScreenId);
            _localizationsService.UpsertKey($"{id}_3", model.Description, ScreenIds.ReportUploadScreenId);
        }

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <param name="file"></param>
        /// <returns>A Task.</returns>
        /// <returns>Null if input parameters are invalid.</returns>
        public async Task<ReportsModel> Put(int id, ReportsModel model, IFormFile file)
        {
            await using var trans = _repositoryReport.GetTransaction();
            try
            {
                var reportEntity = _mapper.Map<ReportEntity>(model);

                //override file content if file is uploaded in while edit reports otherwise leave xml
                //content as it is
                if (file != null)
                {
                    MemoryStream ms = new MemoryStream();
                    file.CopyTo(ms);
                    var fileBytes = ms.ToArray();
                    string xmlString = System.Text.UTF8Encoding.UTF8.GetString(fileBytes);
                    reportEntity.XmlContent = xmlString;
                }
                else
                {
                    var getXmlContent = _repositoryReport.Query(a => a.Id == id).AsNoTracking().FirstOrDefault();
                    reportEntity.XmlContent = getXmlContent.XmlContent;
                }

                _repositoryReport.Update(reportEntity);
                _repositoryReport.SaveChanges(UserName);

                //deleting previous roles and adding new ones
                _repositoryReportRoles.Delete(s => s.ReportId == reportEntity.Id);
                _repositoryReportRoles.SaveChanges(UserName);

                if (model.RolesIds != null && model.RolesIds.Count() > 0)
                {
                    foreach (var role in model.RolesIds)
                    {
                        RolesReportEntity entityRoles = new RolesReportEntity();
                        entityRoles.ReportId = reportEntity.Id;
                        entityRoles.RoleId = role;

                        // Insert report and role association
                        _repositoryReportRoles.Insert(entityRoles);
                    }
                    _repositoryReportRoles.SaveChanges(UserName);
                }

                //deleting previous applications and adding new ones
                _repositoryReportApplications.Delete(s => s.ReportId == reportEntity.Id);
                _repositoryReportApplications.SaveChanges(UserName);

                if (model.ApplicationIds != null && model.ApplicationIds.Count() > 0)
                {
                    foreach (var application in model.ApplicationIds)
                    {
                        ApplicationReportEntity entityApplication = new ApplicationReportEntity();
                        entityApplication.ReportId = reportEntity.Id;
                        entityApplication.ApplicationId = application;

                        // Insert report and role association
                        _repositoryReportApplications.Insert(entityApplication);
                    }
                    _repositoryReportApplications.SaveChanges(UserName);
                }

                ReportsModel response = _mapper.Map<ReportsModel>(reportEntity);

                //Add key to Translation table if it not exist already
                UpsertLocalizationKeys(id, model);

                _logger.LogInformation("{ReportUILabelEntity} updated with id: {ReportsEntityId}", nameof(ReportEntity), reportEntity.Id);

                trans.Commit();

                return response;
            }
            catch (Exception e)
            {
                trans.Rollback();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        public string Delete(int id)
        {
            var query = _repositoryReport.Query(x => x.Id == id).Include(x => x.ApplicationsReport)
                                                                .Include(s => s.RolesReports)
                                                                .FirstOrDefault();

            _logger.LogInformation("{ReportUILabelEntity} deleted with id: {ReportsEntityId}", nameof(ReportEntity), query.Id);

            if (query == null) return MsgKeys.ObjectNotExists;

            query.IsActive = false;
            _repositoryReport.SaveChanges(UserName);

            return MsgKeys.DeletedSuccessfully;
        }

        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Delete Response.</returns>
        /// <returns>Null, if model state is not valid.</returns>
        public DeleteResponse BulkDelete(BulkDeleteModel model)
        {
            var query = _repositoryReport.Query(x => model.Ids.Contains(x.Id))
                                         .Include(a => a.ApplicationsReport)
                                         .Include(s => s.RolesReports);

            var list = query.ToList();

            return MultiDelete(model.Ids.Count(), list);
        }

        /// <summary>
        /// Gets the delete response.
        /// </summary>
        /// <param name="total">The total items required to be deleted.</param>
        /// <param name="list">The list of items to be deleted.</param>
        /// <returns>Delete Response.</returns>
        /// <returns>Null, if the list is empty.</returns>
        private DeleteResponse MultiDelete(int total, List<ReportEntity> list)
        {
            if (list.Count > 0)
            {
                list.ForEach(x => x.IsActive = false);
                _repositoryReportApplications.SaveChanges(UserName);

                return new DeleteResponse
                {
                    Deleted = list.Count,
                    Total = total,
                    Ids = list.Select(x => x.Id).ToArray()
                };
            }

            return null;
        }
        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        public DeleteResponse DeleteAll(QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Delete all ReportsEntity called with params: {QueryStringParams}", queryStringParams);

            var result = _repositoryReport.Get(_repositoryReport.Query(),
                queryStringParams.FilterExpression,
                x => x.ApplicationsReport,
                x => x.RolesReports);

            var total = result.List.Count();

            var list = result.List;

            return MultiDelete(total, list);
        }
    }
}
