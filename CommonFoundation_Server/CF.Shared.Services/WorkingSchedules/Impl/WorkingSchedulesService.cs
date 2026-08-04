using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.Shared.Services.WorkingSchedules.Impl
{
    /// <summary>
    /// The Working Schedule service implementation
    /// </summary>
    public class WorkingSchedulesService : BaseService, IWorkingSchedulesService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRepository<WorkingScheduleEntity> _repository;
        private readonly IRepository<WorkingScheduleDetailEntity> _detailRepository;
        /// <summary>
        /// Initializes a new instance of the <see cref="WorkingSchedulesService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="httpContext"></param>
        /// <param name="sender">The sender.</param>
        public WorkingSchedulesService(CFDbContext context,
            IMapper mapper,
            ILogger<WorkingSchedulesService> logger,
            IHttpContextAccessor httpContext,
            IEventSender sender) : base(httpContext)
        {
            _repository = new GenericRepository<WorkingScheduleEntity>(context);
            _detailRepository = new GenericRepository<WorkingScheduleDetailEntity>(context);

            ((GenericRepository<WorkingScheduleDetailEntity>)_detailRepository).AfterSave =
            ((GenericRepository<WorkingScheduleEntity>)_repository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _logger = logger;
            _mapper = mapper;
        }

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>Paged Result of Working Schedule</returns>
        public PagedResult<WorkingScheduleModel> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get all working schedules Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<WorkingScheduleModel> result = null;
            try
            {
                QueryResult<WorkingScheduleEntity> queryResult = _repository.Get(
                        queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber,
                        x => x.Organization,
                        x => x.Detail);

                int total = queryResult.Count;
                IEnumerable<WorkingScheduleEntity> list = queryResult.List;

                result = new PagedResult<WorkingScheduleModel>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x => _mapper.Map<WorkingScheduleModel>(x)).ToList(),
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
        /// <returns>An list of working Schedule models</returns>
        public async Task<IEnumerable<WorkingScheduleModel>> GetActive()
        {
            var result = await _repository.GetAllActiveAsync("Name");
            return result.List.Select(x => _mapper.Map<WorkingScheduleModel>(x)).ToList();
        }

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An working schedule model</returns>     
        public async Task<WorkingScheduleModel> Get(int id)
        {
            var entity = await _repository.GetById(id);
            var query = _repository.Query(x => x.Id == id)
                                       .Include(x => x.Organization)
                                       .Include(x => x.Detail)
                                       .Include(x => x.ServicePoints)
                                            .ThenInclude(x => x.ServicePointGroupSPs)
                                                    .ThenInclude(x => x.ServicePointGroup).FirstOrDefault();

            if (query == null) return null;

            var model = _mapper.Map<WorkingScheduleModel>(query);

            //Getting SR Groups
            var spGroupList = query.ServicePoints.Select(y => y.ServicePointGroupSPs.Select(z => z.ServicePointGroup).ToList()).FirstOrDefault();

            //Assiging SR Groups
            model.ServicePointGroups = _mapper.Map<List<ServicePointGroupModel>>(spGroupList);

            //Removing unnecessary nested data
            model.ServicePoints.ForEach(y =>
            {
                y.ServicePointGroupSPs = null;
            });

            return model;
        }
        /// <summary>
        /// Gets the details of working schedule.
        /// </summary>
        /// <param name="workingScheduleId">The working schedule id.</param>
        /// <returns>A list of WorkingScheduleDetailModelS.</returns>
        private List<WorkingScheduleDetailModel> GetDetail(int workingScheduleId)
        {
            var query = _detailRepository.Query(x => x.WorkingScheduleId == workingScheduleId,
                x => x.OrderBy(x => x.DayInWeek).ThenBy(x => x.StartTime));
            var result = _detailRepository.Get(query);

            return result.List.Select(x => _mapper.Map<WorkingScheduleDetailModel>(x)).ToList();
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>Working Schedule.</returns>
        public async Task<WorkingScheduleModel> Post(WorkingScheduleModel model)
        {
            var entity = _mapper.Map<WorkingScheduleEntity>(model);
            using (var trans = _repository.GetTransaction())
            {
                try
                {
                    _repository.Insert(entity);
                    _repository.SaveChanges(UserName);

                    if (model.Detail != null)
                        foreach (var item in model.Detail)
                        {
                            var detail = _mapper.Map<WorkingScheduleDetailEntity>(item);
                            detail.WorkingScheduleId = entity.Id;
                            _detailRepository.Insert(detail);
                        }

                    _detailRepository.SaveChanges(UserName);

                    // Commit transaction
                    await trans.CommitAsync();
                }
                catch (Exception e)
                {
                    // Rollback transaction
                    await trans.RollbackAsync();

                    // Log error message
                   _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                    throw;
                }
            }
            return _mapper.Map<WorkingScheduleModel>(entity);
        }

        /// <summary>
        /// Check if record with same name exists.
        /// </summary>
        /// <param name="model">The working schedule model.</param>
        /// <returns>true, returns error message, else returns empty string.</returns>
        public string Exists(WorkingScheduleModel model)
        {
            var query = _repository.Query(x => x.Id != model.Id && x.Name.Trim().ToUpper() == model.Name.Trim().ToUpper());
            var result = _repository.Get(query);
            return (result.List.Count == 0 ? string.Empty :
                ((result.List[0].IsActive == null || !result.List[0].IsActive.Value) ?
                MsgKeys.InActiveRecordWithSameNameExists : MsgKeys.RecordWithSameNameExists));
        }


        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>String response.</returns>
        public async Task<WorkingScheduleModel> Put(int id, WorkingScheduleModel model)
        {
            using (var trans = _repository.GetTransaction())
            {
                try
                {
                    var entity = _mapper.Map<WorkingScheduleEntity>(model);
                    _repository.Update(entity);
                    _repository.SaveChanges(UserName);

                    _detailRepository.Delete(x => x.WorkingScheduleId == entity.Id);

                    if (model.Detail != null)
                        foreach (var item in model.Detail)
                        {
                            var detail = _mapper.Map<WorkingScheduleDetailEntity>(item);
                            detail.WorkingScheduleId = entity.Id;
                            _detailRepository.Insert(detail);
                        }

                    _detailRepository.SaveChanges(UserName);

                    // Commit transaction
                    await trans.CommitAsync();
                }
                catch (Exception e)
                {
                    // Rollback transaction
                    await trans.RollbackAsync();

                    // Log error message
                   _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                    // Show Error message
                    throw;
                }
            }
            return await Get(id);

        }



        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        public async Task<string> Delete(int id)
        {
            var query = _repository.Query(x => x.Id == id).Include(x => x.Locations).Include(x => x.ServicePoints);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null) return MsgKeys.ObjectNotExists;

            if (entity.Locations.Count == 0 && entity.ServicePoints.Count == 0)
            {
                entity.IsActive = false;
                _repository.SaveChanges(UserName);

                return MsgKeys.DeletedSuccessfully;
            }

            return MsgKeys.ChildEntityExists;
        }


        /// <summary>
        /// Gets the working schedules of a specific organization.
        /// </summary>
        /// <param name="organizationId">The id of the organization.</param>
        /// <returns>An object containing list of working schedules.</returns>
        public IEnumerable<WorkingScheduleModel> GetByOrganizationId(int organizationId)
        {
            var query = _repository.Query(x => x.OrganizationId == organizationId && x.IsActive == true);
            var result = _repository.Get(query);

            return result.List.Select(x => _mapper.Map<WorkingScheduleModel>(x)).ToList();
        }

        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Success or failure code with respective message.</returns>
        public async Task<DeleteResponse> BulkDelete(BulkDeleteModel model)
        {
            var query = _repository.Query(x => model.Ids.Contains(x.Id))
                .Include(x => x.Locations)
                .Include(x => x.ServicePoints);

            var list = (await query.ToListAsync()).FindAll(x => x.Locations.Count == 0 && x.ServicePoints.Count == 0);

            return MultiDelete(model.Ids.Count(), list);
        }

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        public DeleteResponse DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            var result = _repository.Get(_repository.Query(),
                queryStringParams.FilterExpression,
                x => x.Locations,
                x => x.ServicePoints);

            var total = result.Count;

            var list = result.List.FindAll(x => x.Locations.Count == 0 && x.ServicePoints.Count == 0);

            return MultiDelete(total, list);
        }

        /// <summary>
        /// Gets the delete response.
        /// </summary>
        /// <param name="total">The total items required to be deleted.</param>
        /// <param name="list">The list of items to be deleted.</param>
        /// <returns>An IActionResult.</returns>
        private DeleteResponse MultiDelete(int total, List<WorkingScheduleEntity> list)
        {
            if (list.Count > 0)
            {
                list.ForEach(x => x.IsActive = false);
                _repository.SaveChanges(UserName);

                return new DeleteResponse
                {
                    Deleted = list.Count,
                    Total = total,
                    Ids = list.Select(x => x.Id).ToArray()
                };
            }

            return null;
        }

    }

}
