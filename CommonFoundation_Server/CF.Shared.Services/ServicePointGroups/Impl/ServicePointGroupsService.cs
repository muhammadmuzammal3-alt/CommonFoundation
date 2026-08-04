using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.Shared.Services.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.Shared.Services.ServicePointGroups.Impl
{
    /// <summary>
    /// The service point group service.
    /// </summary>
    public class ServicePointGroupsService : BaseService, IServicePointGroupsService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRepository<ServicePointGroupEntity> _repository;
        private readonly IRepository<ServicePointGroupSPEntity> _repositoryServicePointGroupSP;
        private readonly IRepository<UserGroupServicePointGroupEntity> _userGroupSPGRepository;
        private readonly IRepository<ContactContactTypeEntity> _contactContactTypeRepository;
        private readonly IRepository<ContactOrganizationEntity> _contactOrganizationRepository;
        private readonly IRepository<ContactServicePointGroupEntity> _contactServicePointGroupRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServicePointGroupsService"/> class.
        /// </summary>
        /// <param name="mapper">The mapper.</param>
        /// <param name="context">The context.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="httpContext"></param>
        public ServicePointGroupsService(IMapper mapper,
            CFDbContext context,
            IEventSender sender,
            ILogger<ServicePointGroupsService> logger,
            IHttpContextAccessor httpContext) : base(httpContext)
        {
            _mapper = mapper;
            _logger = logger;
            _repository = new GenericRepository<ServicePointGroupEntity>(context);
            _repositoryServicePointGroupSP = new GenericRepository<ServicePointGroupSPEntity>(context);
            _userGroupSPGRepository = new GenericRepository<UserGroupServicePointGroupEntity>(context);
            _contactServicePointGroupRepository = new GenericRepository<ContactServicePointGroupEntity>(context);
            _contactContactTypeRepository = new GenericRepository<ContactContactTypeEntity>(context);
            _contactOrganizationRepository = new GenericRepository<ContactOrganizationEntity>(context);

            ((GenericRepository<UserGroupServicePointGroupEntity>)_userGroupSPGRepository).AfterSave =
            ((GenericRepository<ServicePointGroupSPEntity>)_repositoryServicePointGroupSP).AfterSave =
            ((GenericRepository<ServicePointGroupEntity>)_repository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
        }



        //Read
        /// <summary>
        /// Gets the paged result.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A PagedResult.</returns>
        public Shared.Models.PagedResult<ServicePointGroupModel> GetPagedResult(QueryStringParams queryStringParams)
        {
            _logger.LogInformation("Get all service point groups called with params {QueryStringParams}", queryStringParams);
            PagedResult<ServicePointGroupModel> result = null;
            try
            {
                var queryResult = _repository.Get(
                    queryStringParams.FilterExpression,
                    queryStringParams.OrderBy,
                    queryStringParams.PageSize,
                    queryStringParams.PageNumber);

                result = new PagedResult<ServicePointGroupModel>(
                    queryResult.Count,
                    queryStringParams.PageNumber,
                    queryResult.List.Select(x => _mapper.Map<ServicePointGroupModel>(x)).ToList(),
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
        /// Gets all active.
        /// </summary>
        /// <returns>A list of entities.</returns>
        public async Task<List<ServicePointGroupModel>> GetAllActive()
        {
            var result = await _repository.GetAllActiveAsync("Name");
            var modelList = result.List.Select(x => _mapper.Map<ServicePointGroupModel>(x)).ToList();
            return modelList;
        }


        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<ServicePointGroupModel> GetById(int id)
        {
            var entity = await _repository.GetById(id);
            if (entity == null) return null;

            var model = _mapper.Map<ServicePointGroupModel>(entity);
            return model;
        }


        //Create
        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<ServicePointGroupModel> Create(ServicePointGroupModel model)
        {
            var entity = _mapper.Map<ServicePointGroupEntity>(model);

            using var trans = _repository.GetTransaction();
            try
            {
                _repository.Insert(entity);
                _repository.SaveChanges(UserName);

                // Add service points
                AddServicePointsAndUserGroups(entity.Id, model.ServicePointIds, model.UserGroupIds);

                // Add Contacts
                AddContacts(entity.Id, model.ContactIds);

                _logger.LogInformation("Service point group inserted with id: {ServicePointGroupEntityId}", entity.Id);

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

            return _mapper.Map<ServicePointGroupModel>(entity);
        }

        //Update
        /// <summary>
        /// Updates machine family.
        /// </summary>
        /// <param name="model">The machine family model.</param>
        /// <returns>A Task.</returns>
        public async Task<ServicePointGroupModel> Update(ServicePointGroupModel model)
        {
            var entity = _mapper.Map<ServicePointGroupEntity>(model);

            using var trans = _repository.GetTransaction();
            try
            {
                _repository.Update(entity);
                _repository.SaveChanges(UserName);

                // Add service points
                AddServicePointsAndUserGroups(entity.Id, model.ServicePointIds, model.UserGroupIds);

                // Add Contacts
                AddContacts(model.Id, model.ContactIds);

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

            return _mapper.Map<ServicePointGroupModel>(entity);
        }


        //Delete
        /// <summary>
        /// Deletes the entity by its id.
        /// </summary>
        /// <param name="id">The id.</param>
        public async Task<bool> Delete(int id)
        {
            var relatedSPGroup = _contactServicePointGroupRepository.GetFirstOrDefault(x => x.ServicePointGroupId == id);

            if (relatedSPGroup != null) return false;

            var query = _repository.Query(x => x.Id == id)
                .Include(x => x.ServicePointGroupSPs)
                .Include(x => x.UserGroupServicePointGroups)
                .Include(x => x.ContactServicePointGroups);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null || entity.ServicePointGroupSPs.Count > 0 || entity.UserGroupServicePointGroups.Count > 0
                || entity.ContactServicePointGroups.Count > 0) return false;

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
               .Include(x => x.UserGroupServicePointGroups)
               .Include(x => x.ContactServicePointGroups);

            var list = (await query.ToListAsync()).FindAll(
                x => x.ServicePointGroupSPs.Count == 0 && x.UserGroupServicePointGroups.Count == 0 && x.ContactServicePointGroups.Count == 0);

            return MultiDelete(model.Ids.Length, list);
        }

        /// <summary>
        /// Gets the delete response.
        /// </summary>
        /// <param name="total">The total items required to be deleted.</param>
        /// <param name="list">The list of items to be deleted.</param>
        /// <returns>An IActionResult.</returns>
        private DeleteResponse MultiDelete(int total, List<ServicePointGroupEntity> list)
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
            var result = _repository.Get(_repository.Query(), filterExpression,
                x => x.ServicePointGroupSPs, x => x.UserGroupServicePointGroups, x => x.ContactServicePointGroups);

            return MultiDelete(result.Count, result.List.FindAll(
                x => x.ServicePointGroupSPs.Count == 0 && x.UserGroupServicePointGroups.Count == 0 && x.ContactServicePointGroups.Count == 0));
        }

        /// <summary>
        /// Adds the service points.
        /// </summary>
        /// <param name="servicePointGroupId">The service point group id.</param>
        /// <param name="servicePointIds">The service point ids.</param>
        /// <param name="userGroupIds">The user group ids.</param>
        private void AddServicePointsAndUserGroups(int servicePointGroupId, int[] servicePointIds, int[] userGroupIds)
        {
            // Update Service Points
            _repositoryServicePointGroupSP.Delete(x => x.ServicePointGroupId == servicePointGroupId);
            if (servicePointIds != null)
            {
                foreach (var item in servicePointIds.Distinct().OrderBy(x => x))
                {
                    _repositoryServicePointGroupSP.Insert(new ServicePointGroupSPEntity
                    {
                        ServicePointGroupId = servicePointGroupId,
                        ServicePointId = item
                    });
                }
            }
            _repositoryServicePointGroupSP.SaveChanges(UserName);

            // Update User Groups
            _userGroupSPGRepository.Delete(x => x.ServicePointGroupId == servicePointGroupId);
            if (userGroupIds != null)
            {
                foreach (var item in userGroupIds.Distinct().OrderBy(x => x))
                {
                    _userGroupSPGRepository.Insert(new UserGroupServicePointGroupEntity
                    {
                        ServicePointGroupId = servicePointGroupId,
                        UserGroupId = item
                    });
                }
            }
            _userGroupSPGRepository.SaveChanges(UserName);
        }



        /// <summary>
        /// Gets the service points.
        /// </summary>
        /// <param name="servicePointGroupId">The service point group id.</param>
        /// <returns>A Task.</returns>
        public async Task<List<ServicePointModel>> GetServicePoints(int servicePointGroupId)
        {
            var query = _repositoryServicePointGroupSP.Query(x => x.ServicePointGroupId == servicePointGroupId)
                .Include(x => x.ServicePoint);

            var list = await query.ToListAsync();

            var modelList = list.Select(x => _mapper.Map<ServicePointModel>(x.ServicePoint)).ToList();
            return modelList;
        }


        /// <summary>
        /// Gets the User groups.
        /// </summary>
        /// <param name="servicePointGroupId">The service point group id.</param>
        /// <returns>A Task.</returns>
        public async Task<List<UserGroupModel>> GetUserGroups(int servicePointGroupId)
        {
            var query = _userGroupSPGRepository.Query(x => x.ServicePointGroupId == servicePointGroupId)
               .Include(x => x.UserGroup);

            var list = await query.ToListAsync();

            var modelList = list.Select(x => _mapper.Map<UserGroupModel>(x.UserGroup)).ToList();
            return modelList;
        }


        /// <summary>
        /// Gets the locations information against service points assicated with service point group.
        /// </summary>
        /// <param name="servicePointGroupId">The service point group id.</param>
        /// <returns>A Task.</returns>
        public async Task<object> GetLocations(int servicePointGroupId)
        {
            var query = _repositoryServicePointGroupSP
               .Query(x => x.ServicePointGroupId == servicePointGroupId && x.ServicePoint.IsActive == true)
               .Include(x => x.ServicePoint)
               .ThenInclude(x => x.Location)
               .ThenInclude(x => x.Address);

            return new
            {
                Items = (await query.ToListAsync()).Select(x => new
                {
                    ServicePointName = x.ServicePoint?.Name,
                    x.ServicePoint?.Location?.Address?.Longitude,
                    x.ServicePoint?.Location?.Address?.Latitude
                }).ToList()
            };
        }

        /// <summary>
        /// Adds the AddServicePointGroups.
        /// </summary>
        private void AddContacts(int ServicePointGroupId, List<int> ContactIds)
        {
            // Delete existing ServicePointGroups
            _contactServicePointGroupRepository.Delete(x => x.ServicePointGroupId == ServicePointGroupId);

            // Add ServicePointGroups
            if (ContactIds.Count > 0)
            {
                foreach (var item in ContactIds)
                {
                    _contactServicePointGroupRepository.Insert(new ContactServicePointGroupEntity
                    {
                        ContactId = item,
                        ServicePointGroupId = ServicePointGroupId
                    });
                }
            }

            // Save changes
            _contactServicePointGroupRepository.SaveChanges(UserName);
        }

        public async Task<List<AllContactsModel>> GetContacts(int servicePointGroupId)
        {
            var query = _contactServicePointGroupRepository.Query(x => x.ServicePointGroupId == servicePointGroupId)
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