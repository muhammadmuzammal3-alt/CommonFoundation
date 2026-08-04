
using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Models.Constants;
using CF.Shared.Models.Helpers;
using CF.Shared.Models.Models;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Helpers;
using CF.Shared.Services.Location;
using CF.Shared.Services.ServicePoints;
using CF.TotalCare.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Dynamic.Core.Exceptions;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace CF.Shared.Services.Impl
{
    /// <summary>
    /// The machines service.
    /// </summary>
    public class ServicePointsService : BaseService, IServicePointsService
    {
        private readonly ILogger _logger;

        protected readonly ISharedLocationsService _locations;
        protected readonly IRepository<ServicePointEntity> _repository;
        protected readonly IRepository<ServicePointActivationHistoryEntity> _spActivationHistoryrepository;
        protected readonly IMapper _mapper;

        private readonly IRepository<ServicePointGroupSPEntity> _repositoryServicePointGroupSP;
        private readonly IRepository<ServicePointMachineHistoryEntity> _repositoryServicePointMachineHistory;
        private readonly IRepository<ContactServicePointEntity> _contactServicePointRepository;
        private readonly IRepository<ContactContactTypeEntity> _contactContactTypeRepository;
        private readonly IRepository<ContactOrganizationEntity> _contactOrganizationRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServicePointsService"/> class.
        /// </summary>
        /// <param name="mapper">The mapper.</param>
        /// <param name="context">The context.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="locations">The locations service.</param>
        /// <param name="httpContext"></param>
        public ServicePointsService(IMapper mapper,
            CFDbContext context,
            IEventSender sender,
            ILogger<ServicePointsService> logger,
            ISharedLocationsService locations,
            IHttpContextAccessor httpContext) : base(httpContext)
        {
            _mapper = mapper;
            _logger = logger;
            _locations = locations;

            _spActivationHistoryrepository = new GenericRepository<ServicePointActivationHistoryEntity>(context);
            _repository = new GenericRepository<Domain.Core.Entities.ServicePointEntity>(context);
            _repositoryServicePointGroupSP = new GenericRepository<ServicePointGroupSPEntity>(context);
            _repositoryServicePointMachineHistory = new GenericRepository<ServicePointMachineHistoryEntity>(context);
            _contactServicePointRepository = new GenericRepository<ContactServicePointEntity>(context);
            _contactContactTypeRepository = new GenericRepository<ContactContactTypeEntity>(context);
            _contactOrganizationRepository = new GenericRepository<ContactOrganizationEntity>(context);

            ((GenericRepository<ServicePointMachineHistoryEntity>)_repositoryServicePointMachineHistory).AfterSave =
            ((GenericRepository<ServicePointGroupSPEntity>)_repositoryServicePointGroupSP).AfterSave =
            ((GenericRepository<Domain.Core.Entities.ServicePointEntity>)_repository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
        }

        /// <summary>
        /// Bulks the update with expression.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="filterExpression">The filter expression.</param>
        /// <returns>A Task.</returns>
        public async Task<string> BulkUpdate(SPsBulkUpdateBase model, string filterExpression)
        {
            using var trans = _repository.GetTransaction();
            try
            {
                var query = _repository.Query();
                var result = _repository.Get(query, filterExpression, x => x.Location,
                                                        x => x.Location.Address,
                                                        x => x.Location.Address.City,
                                                        x => x.Location.Address.City.Country,
                                                        x => x.Location.HolidayProfile,
                                                        x => x.Location.WorkingSchedule,
                                                        x => x.HolidayProfile,
                                                        x => x.WorkingSchedule,
                                                        x => x.InactivationReason,
                                                        x => x.Machine);

                if (result.List.Count > 0)
                {
                    // Bulk update function
                    BulkUpdate(model, result.List);

                    // Commit transaction
                    await trans.CommitAsync();
                }

                return MsgKeys.UpdatedSuccessfully;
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

        /// <summary>
        /// Bulks the update shared.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="list">The list.</param>
        private void BulkUpdate(SPsBulkUpdateBase model, List<ServicePointEntity> list)
        {
            foreach(var entity in list)
            {
                if (!model.HolidayProfileId.Equals(null)) 
                    entity.HolidayProfileId = (int)model.HolidayProfileId;

                if (!model.WorkingScheduleId.Equals(null))
                    entity.WorkingScheduleId = (int)model.WorkingScheduleId;

                if (!model.IsActivated.Equals(null))
                    entity.IsActivated = (bool)model.IsActivated;

                _repository.Update(entity);

                //AddServicePointActivationHistory
                AddServicePointActivationHistory(entity);
            }
            _repository.SaveChanges(UserName);

        }

        /// <summary>
        /// Bulks the update from model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        public async Task<string> BulkUpdate(SPsBulkUpdate model)
        {
            using var trans = _repository.GetTransaction();
            try
            {
                var query = _repository.Query(x => model.ServicePointsIds.Contains(x.Id));

                var result = _repository.Get(query, null, x => x.Location,
                                                        x => x.Location.Address,
                                                        x => x.Location.Address.City,
                                                        x => x.Location.Address.City.Country,
                                                        x => x.Location.HolidayProfile,
                                                        x => x.Location.WorkingSchedule,
                                                        x => x.HolidayProfile,
                                                        x => x.WorkingSchedule,
                                                        x => x.InactivationReason,
                                                        x => x.Machine).List;

                // Bulk update function
                BulkUpdate(model, result);

                // Commit transaction
                await trans.CommitAsync();

                return MsgKeys.UpdatedSuccessfully;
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

        private QueryResult<Domain.Core.Entities.ServicePointEntity> Get(
              string filter = null,
              string orderBy = "Id desc",
              int pageSize = 10,
              int currentPage = 1,
              List<int> ids = null,
              params Expression<Func<Domain.Core.Entities.ServicePointEntity, object>>[] includes)
        {
            int count;
            IQueryable<Domain.Core.Entities.ServicePointEntity> query = _repository.Query();

            foreach (Expression<Func<Domain.Core.Entities.ServicePointEntity, object>> include in includes)
                query = query.Include(include);

            try
            {
                if (filter != null)
                    query = query.Where(filter);

                if (ids != null)
                    query = query.Where(x => ids.Contains(x.Id));

                if (orderBy != null)
                    query = query.OrderBy(orderBy);

                count = query.Count();

                query = query.Skip((currentPage - 1) * pageSize)
                    .Take(pageSize);
            }
            catch (ParseException e)
            {
                throw new ArgumentException("Invalid Parameters", e);
            }

            return new QueryResult<Domain.Core.Entities.ServicePointEntity>() { Count = count, List = query.ToList() };
        }

        private static QueryResult<ServicePointModel> Get(IQueryable<ServicePointModel> query,
                                                          string filter = null,
                                                          string orderBy = "Id desc",
                                                          int pageSize = 10,
                                                          int currentPage = 1,
                                                          List<int> ids = null)
        {
            int count;

            try
            {
                if (filter != null)
                    query = query.Where(filter);

                if (ids != null)
                    query = query.Where(x => ids.Contains(x.Id));

                if (orderBy != null)
                    query = query.OrderBy(orderBy);

                count = query.Count();

                query = query.AsQueryable().Skip((currentPage - 1) * pageSize)
                    .Take(pageSize);
            }
            catch (ParseException e)
            {
                throw new ArgumentException("Invalid Parameters", e);
            }

            return new QueryResult<ServicePointModel>() { Count = count, List = query.ToList() };
        }

        //Read
        /// <summary>
        /// Gets the paged result.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A PagedResult.</returns>
        public virtual Shared.Models.PagedResult<ServicePointModel> GetPagedResult(QueryStringParams queryStringParams)
        {
            _logger.LogInformation("Get all service points called with params {QueryStringParams}", queryStringParams);
            Shared.Models.PagedResult<ServicePointModel> result = null;

            try
            {
                QueryResult<Domain.Core.Entities.ServicePointEntity> queryResult = null;

                //todo: location filter
                string location = "location.name";

                if(string.IsNullOrWhiteSpace(queryStringParams.FilterExpression))
                    queryStringParams.SetFilterExpression(null);


                // todo: Filter on the basis of service point groups
                var model = FilterDataExist.FilterDataExistOrNot(queryStringParams.FilterData);

                if (model != null)
                {
                    var listOfServicePiontids = _repositoryServicePointGroupSP
                                                    .Query(x => model.Ids.Contains(x.ServicePointGroupId))
                                                    .Select(x => x.ServicePointId).ToList();

                    if ((!string.IsNullOrWhiteSpace(queryStringParams.FilterExpression)
                      && queryStringParams.FilterExpression.Contains(location))
                      || queryStringParams.OrderBy.Contains(location))
                    {
                        return LocationFilter(queryStringParams, listOfServicePiontids);
                    }

                    queryResult = Get(
                    queryStringParams.FilterExpression,
                    queryStringParams.OrderBy,
                    queryStringParams.PageSize,
                    queryStringParams.PageNumber,
                    listOfServicePiontids,
                    x => x.Location,
                    x => x.Location.Address,
                    x => x.Location.Address.City,
                    x => x.Location.Address.City.Country,
                    x => x.Location.HolidayProfile,
                    x => x.Location.WorkingSchedule,
                    x => x.HolidayProfile,
                    x => x.WorkingSchedule,
                    x => x.InactivationReason,
                    x => x.Machine);

                }
                else
                {
                    if ((!string.IsNullOrWhiteSpace(queryStringParams.FilterExpression)
                        && queryStringParams.FilterExpression.Contains(location))
                        || queryStringParams.OrderBy.Contains(location))
                    {
                        return LocationFilter(queryStringParams, null);
                    }

                    queryResult = _repository.Get(
                    queryStringParams.FilterExpression,
                    queryStringParams.OrderBy,
                    queryStringParams.PageSize,
                    queryStringParams.PageNumber,
                    x => x.Location,
                    x => x.Location.Address,
                    x => x.Location.Address.City,
                    x => x.Location.Address.City.Country,
                    x => x.HolidayProfile,
                    x => x.WorkingSchedule,
                    x => x.InactivationReason,
                    x => x.Machine);
                }
               
                result = new Shared.Models.PagedResult<ServicePointModel>(
                    queryResult.Count,
                    queryStringParams.PageNumber,
                    queryResult.List.Select((x) =>
                    {
                        var model = _mapper.Map<ServicePointModel>(x);

                        model.Location = _locations.ToAllModel(x.Location);

                        if (model.InactivationReason == null)
                        {
                            model.InactivationReason = new InactivationReasonModel
                            {
                                Name = "",
                                Code = ""
                            };
                        }
                           
                        return model;
                    }).ToList(),
                    queryStringParams.PageSize);



            }
            catch (Exception e)
            {
                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());
                throw;
            }
            return result;
        }

        /// <summary>
        /// This function is excecuted if location has been filter.
        /// </summary>
        /// <param name="queryStringParams"></param>
        /// <param name="listOfServicePiontids"></param>
        /// <returns></returns>
        private Shared.Models.PagedResult<ServicePointModel> LocationFilter(QueryStringParams queryStringParams,
                                                                            List<int> listOfServicePiontids =null)
        {
            var query = _repository.Query()
                                .Include(x => x.Location)
                                .ThenInclude(x => x.Address)
                                    .ThenInclude(x => x.City)
                                        .ThenInclude(x => x.Country)
                                .Include(x => x.Location)
                                    .ThenInclude(x => x.HolidayProfile)
                                .Include(x => x.Location)
                                    .ThenInclude(x => x.WorkingSchedule)
                                .Include(x => x.HolidayProfile)
                                .Include(x => x.WorkingSchedule)
                                .Include(x => x.InactivationReason)
                                .Include(x => x.Machine).ToList();



            var locationFilteredList = query.Select(x =>
            {
                var modelSP = _mapper.Map<ServicePointModel>(x);

                modelSP.Location = _locations.ToAllModel(x.Location);

                return modelSP;
            }).ToList();


            var queryResult = Get(locationFilteredList.AsQueryable(),
                                queryStringParams.FilterExpression,
                                queryStringParams.OrderBy,
                                queryStringParams.PageSize,
                                queryStringParams.PageNumber,
                                listOfServicePiontids);

            var result = new Shared.Models.PagedResult<ServicePointModel>(
                    queryResult.Count,
                    queryStringParams.PageNumber,
                    queryResult.List,
                    queryStringParams.PageSize);

            return result;
            
        }

        /// <summary>
        /// Gets all active.
        /// </summary>
        /// <returns>A list of entities.</returns>
        public async Task<List<ServicePointModel>> GetAllActive()
        {
            var result = await _repository.GetAllActiveAsync("Name");
            var modelList = result.List.Select(x => _mapper.Map<ServicePointModel>(x)).ToList();
            return modelList;
        }

        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<ServicePointModel> GetById(int id)
        {
            var entity = await _repository.GetById(id);
  
            if (entity == null) return null;

            var model = _mapper.Map<ServicePointModel>(entity);
            return model;
        }

        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<List<SPActivationHistoryModel>> GetActivationHistoryById(int servicePointId)
        {
            var activationHistoryEntityList = await _spActivationHistoryrepository.Query(x => x.ServicePointId == servicePointId).ToListAsync();

            var activationHistoryModelList = _mapper.Map<List<SPActivationHistoryModel>>(activationHistoryEntityList);

            activationHistoryModelList.RemoveAll(x => x.Until is null);

            return activationHistoryModelList;
        }

        //Create
        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<ServicePointModel> Create(ServicePointModel model)
        {
            var entity = _mapper.Map<Domain.Core.Entities.ServicePointEntity>(model);

            //SP Code must be unique
            var Exist = _repository.Query(x => x.Code.Equals(model.Code)).FirstOrDefault();

            if (Exist != null) return null;

            using var trans = _repository.GetTransaction();
            try
            {
                _repository.Insert(entity);
                _repository.SaveChanges(UserName);

                // Insert log in service point machine history
                _repositoryServicePointMachineHistory.Insert(new ServicePointMachineHistoryEntity
                {
                    MachineId = entity.MachineId,
                    ServicePointId = entity.Id
                });
                _repositoryServicePointMachineHistory.SaveChanges(UserName);

                // Add service point groups
                AddServicePointGroups(entity.Id, model.ServicePointGroupIds);

                //AddServicePointActivationHistory
                AddServicePointActivationHistory(entity);

                // Add Contacts
                AddContacts(entity.Id, model.ContactIds);

                _logger.LogInformation("Service point inserted with id: {ServicePointEntityId}", entity.Id);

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

            return _mapper.Map<ServicePointModel>(entity);
        }



        //Update
        /// <summary>
        /// Updates machine with all its related data.
        /// </summary>
        /// <param name="model">The machine model.</param>
        /// <returns>A Task.</returns>
        public virtual ServicePointModel Update(ServicePointUpdateModel model)
        {
            var entity = _mapper.Map<Domain.Core.Entities.ServicePointEntity>(model);

            //SP Should be unique
            var duplicateCodeExist = _repository.GetFirstOrDefault(x => x.Code.Equals(model.Code) && x.Id != model.Id);

            if (duplicateCodeExist != null) return null;

            using var trans = _repository.GetTransaction();
            try
            {
                // Insert service point history (if machine changed)
                var dbEntity = _repository.Query(x => x.Id == model.Id).AsNoTracking().FirstOrDefault();
                if (dbEntity != null && dbEntity.MachineId != model.MachineId)
                {
                    _repositoryServicePointMachineHistory.Insert(new ServicePointMachineHistoryEntity
                    {
                        MachineId = model.MachineId,
                        ServicePointId = model.Id
                    });
                    _repositoryServicePointMachineHistory.SaveChanges(UserName);
                }

                _repository.Update(entity);

                _repository.SaveChanges(UserName);

                // Add service point groups
                AddServicePointGroups(entity.Id, model.ServicePointGroupIds);

                //AddServicePointActivationHistory
                AddServicePointActivationHistory(entity);

                // Add Contacts
                if(model.ContactIds != null)
                    AddContacts(entity.Id, model.ContactIds);

                // Commit transaction
                trans.CommitAsync();
            }
            catch (Exception e)
            {
                // Rollback transaction
                 trans.RollbackAsync();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());
                throw;
            }

            return _mapper.Map<ServicePointModel>(entity);
        }



        //Delete
        /// <summary>
        /// Deletes the entity by its id.
        /// </summary>
        /// <param name="id">The id.</param>
        public async Task<bool> Delete(int id)
        {
            var query = _repository.Query(x => x.Id == id).Include(x => x.ServicePointGroupSPs).Include(x => x.ContactServicePoints);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null || entity.ServicePointGroupSPs.Count > 0 || entity.ContactServicePoints.Count > 0) return false;

            entity.IsActive = false;
            _repository.SaveChanges(UserName);
            return true;
        }

        /// <summary>
        /// Deletes multiple entities by its ids.
        /// </summary>
        /// <param name="model">The model.</param>
        public async Task<DeleteResponse> Delete(BulkDeleteModel model)
        {
            var query = _repository.Query(x => model.Ids.Contains(x.Id))
                                    .Include(x => x.ServicePointGroupSPs)
                                    .Include(x => x.ContactServicePoints);

            var list = (await query.ToListAsync()).FindAll(x => x.ServicePointGroupSPs.Count == 0 && x.ContactServicePoints.Count == 0);

            return MultiDelete(model.Ids.Count(), list);
        }

        /// <summary>
        /// Gets the delete response.
        /// </summary>
        /// <param name="total">The total items required to be deleted.</param>
        /// <param name="list">The list of items to be deleted.</param>
        /// <returns>An IActionResult.</returns>
        private DeleteResponse MultiDelete(int total, List<Domain.Core.Entities.ServicePointEntity> list)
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

        /// <summary>
        /// Deletes the entities by filter expression.
        /// </summary>
        /// <param name="filterExpression">The filter expression.</param>
        public DeleteResponse Delete(string filterExpression)
        {
            var result = _repository.Get(_repository.Query(), filterExpression, x => x.ServicePointGroupSPs, x => x.ContactServicePoints);
            return MultiDelete(result.Count, result.List.FindAll(x => x.ServicePointGroupSPs.Count == 0 && x.ContactServicePoints.Count == 0));
        }


        /// <summary>
        /// Adds the service point groups.
        /// </summary>
        /// <param name="servicePointId">The service point id.</param>
        /// <param name="servicePointGroupIds">The service point group ids.</param>
        public void AddServicePointGroups(int servicePointId, int[] servicePointGroupIds)
        {
            _repositoryServicePointGroupSP.Delete(x => x.ServicePointId == servicePointId);
            if (servicePointGroupIds != null)
            {
                foreach (var item in servicePointGroupIds.Distinct().OrderBy(x => x))
                {
                    _repositoryServicePointGroupSP.Insert(new ServicePointGroupSPEntity
                    {
                        ServicePointGroupId = item,
                        ServicePointId = servicePointId
                    });
                }
            }
            _repositoryServicePointGroupSP.SaveChanges(UserName);
        }

        /// <summary>
        /// Adds the Service Point Activation History.
        /// </summary>
        /// <param name="entity"></param>
        public void AddServicePointActivationHistory(ServicePointEntity entity)
        {

            var result = _spActivationHistoryrepository.Query(x => x.ServicePointId == entity.Id).OrderByDescending(x => x.Since).FirstOrDefault();

            //If there is no activation History, then add new.
            if (result is null) 
                AddToHistory(entity);
            //If there is activation history has been change, then change.
            else
            {
                if(entity.IsActivated != result.CurrentState) 
                    UpdateUntilDate(result, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
                else 
                    UpdateUntilDate(result, entity.InactivationDate);

                if (entity.IsActivated != result.CurrentState)
                    AddToHistory(entity);
            }
        }

        private void UpdateUntilDate(ServicePointActivationHistoryEntity result, long? until)
        {
            result.Until = until;
            _spActivationHistoryrepository.Update(result);

            _spActivationHistoryrepository.SaveChanges(UserName);
        }

        private void AddToHistory(ServicePointEntity entity)
        {
            _spActivationHistoryrepository.Insert(new ServicePointActivationHistoryEntity
            {
                ServicePointId = entity.Id,
                Since = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                CurrentState = entity.IsActivated,
                Until = (entity.IsActivated is false) ? entity.InactivationDate : null
            });

            _spActivationHistoryrepository.SaveChanges(UserName);
        }

        /// <summary>
        /// GetServicePoints.
        /// </summary>
        /// <param name="servicePointId"></param>
        /// <returns>A Task.</returns>
        public async Task<List<ServicePointGroupModel>> GetServicePoints(int servicePointId)
        {
            var query = _repositoryServicePointGroupSP.Query(x => x.ServicePointId == servicePointId)
                .Include(x => x.ServicePointGroup);

            var list = await query.ToListAsync();

            var modelList = list.Select(x => _mapper.Map<ServicePointGroupModel>(x.ServicePointGroup)).ToList();
            return modelList;
        }

        /// <summary>
        /// Adds the AddServicePoints.
        /// </summary>
        private void AddContacts(int ServicePointId, List<int> ContactIds)
        {
            // Delete existing ServicePoints
            _contactServicePointRepository.Delete(x => x.ServicePointId == ServicePointId);

            // Add ServicePoints
            if (ContactIds.Count > 0)
            {
                foreach (var item in ContactIds)
                {
                    _contactServicePointRepository.Insert(new ContactServicePointEntity
                    {
                        ContactId = item,
                        ServicePointId = ServicePointId
                    });
                }
            }

            // Save changes
            _contactServicePointRepository.SaveChanges(UserName);
        }

        public async Task<List<AllContactsModel>> GetContacts(int servicePointId)
        {
            var query = _contactServicePointRepository.Query(x => x.ServicePointId == servicePointId)
                .Select(x => x.Contact);

            var list = await query.ToListAsync();

            if (list == null || !(list.Count > 0)) return new();

            var contactIds = list.Select(x => x.Id).ToList();
            var contactAndTypes = _contactContactTypeRepository.Query(x => contactIds.Contains(x.ContactId))
                                                               .Include(x => x.ContactType).ToList();

            var contactAndOrganization = _contactOrganizationRepository.Query(x => contactIds.Contains(x.ContactId))
                                                                  .Include(x => x.Organization).ToList();

            var temp = list.Select(x =>
            {
                var model = _mapper.Map<AllContactsModel>(x);

                model.ContactTypes = _mapper.Map<List<IdNameModelBase>>(contactAndTypes.Where(y => y.ContactId == x.Id)
                                                    .Select(y => y.ContactType).ToList());
                model.Organizations = _mapper.Map<List<IdNameModelBase>>(contactAndOrganization
                                                                           .Where(y => y.ContactId == x.Id)
                                                                           .Select(y => y.Organization).ToList());
                return model;
            }).ToList();

            return temp;
        }
    }
}
