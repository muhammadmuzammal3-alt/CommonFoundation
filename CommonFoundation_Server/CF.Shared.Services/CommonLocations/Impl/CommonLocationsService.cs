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
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Helpers;
using CF.Shared.Services.Location;
using CF.TotalCare.Domain.Database;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.Shared.Services.CommonLocations.Impl
{    /// <summary>
     /// The Location service implementation
     /// </summary>
    public class CommonLocationsService : BaseService, ICommonLocationsService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly ISharedLocationsService _locationsService;
        private readonly IRepository<LocationEntity> _repository;
        private readonly IRepository<ContactLocationEntity> _contactLocationRepository;
        private readonly IRepository<ContactContactTypeEntity> _contactContactTypeRepository;
        private readonly IRepository<ContactOrganizationEntity> _contactOrganizationRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommonLocationsService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="httpContext"></param>
        /// <param name="locationsService">The locations service.</param>
        public CommonLocationsService(CFDbContext context,
            IMapper mapper,
            ILogger<CommonLocationsService> logger,
            IEventSender sender,
            IHttpContextAccessor httpContext,
            ISharedLocationsService locationsService) : base(httpContext)
        {
            _repository = new GenericRepository<LocationEntity>(context);
            _contactLocationRepository = new GenericRepository<ContactLocationEntity>(context);
            _contactContactTypeRepository = new GenericRepository<ContactContactTypeEntity>(context);
            _contactOrganizationRepository = new GenericRepository<ContactOrganizationEntity>(context);

            ((GenericRepository<LocationEntity>)_repository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _logger = logger;
            _locationsService = locationsService;
            _mapper = mapper;
        }

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>Location Model</returns>
        public PagedResult<LocationModel> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get all locations Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<LocationModel> result = null;
            try
            {
                QueryResult<LocationEntity> queryResult = _repository.Get(
                        queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber,
                        x => x.Organization,
                        x => x.Address,
                        x => x.Address.City,
                        x => x.Address.City.Country,
                        x => x.HolidayProfile,
                        x => x.HolidayProfile.Organization,
                        x => x.WorkingSchedule,
                        x => x.WorkingSchedule.Organization);

                int total = queryResult.Count;
                IEnumerable<LocationEntity> list = queryResult.List;

                result = new PagedResult<LocationModel>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x => _locationsService.ToModel(x)).ToList(),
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
        /// <returns>List of active location services.</returns>
        public async Task<Object> GetActive()
        {
            var result = await _repository.GetAllActiveAsync("Id desc",
                x => x.Address,
                x => x.Address.City,
                x => x.Address.City.Country,
                x => x.HolidayProfile,
                x => x.WorkingSchedule);

            return (new { Items = result.List.Select(x => _locationsService.ToAllModel(x)).ToList() });
        }

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        /// <returns>Null, if not found</returns>
        public async Task<LocationModel> Get(int id)
        {
            var query = _repository.Query(x => x.Id == id)
                .Include(x => x.Organization)
                .Include(x => x.Address)
                .ThenInclude(x => x.City)
                .ThenInclude(x => x.Country)
                .Include(x => x.HolidayProfile)
                .ThenInclude(x => x.Organization)
                .Include(x => x.WorkingSchedule)
                .ThenInclude(x => x.Organization);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null) return null;

            return _locationsService.ToModel(entity);
        }


        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult.</returns>
        /// <returns>Null, if the model state is invalid</returns>
        public async Task<LocationModel> Post(LocationModel model)
        {
            using var trans = _repository.GetTransaction();
            try
            {
                var entity = _mapper.Map<LocationEntity>(model);

                entity = _locationsService.AddOrganizationLocation(model.OrganizationId, model.Address, entity);
                _locationsService.SaveLocationRepositoryChanges();

                // Add Contacts
                AddContacts(entity.Id, model.ContactIds);

                // Commit transaction
                await trans.CommitAsync();

                _logger.LogInformation("{LocationEntity} inserted with id: {LocationEntityId}", nameof(LocationEntity), entity.Id);

                return await Get(entity.Id);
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

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        /// <returns>Null, if model state is not valid.</returns>
        public async Task<LocationModel> Put(int id, LocationModel model)
        {
            using var trans = _repository.GetTransaction();
            try
            {
                _locationsService.UpdateLocation(model);

                // Add Contacts
                AddContacts(model.Id, model.ContactIds);

                // Commit transaction
                await trans.CommitAsync();

                _logger.LogInformation("{LocationEntity} updated with id: {LocationEntityId}", nameof(LocationEntity), id);

                return await Get(id);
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

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        public async Task<String> Delete(int id)
        {
            var query = _repository.Query(x => x.Id == id).Include(x => x.ServicePoints).Include(x => x.ContactLocations);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null) return MsgKeys.ObjectNotExists;

            if (entity.ServicePoints.Count == 0 && entity.ContactLocations.Count == 0)
            {
                entity.IsActive = false;
                _repository.SaveChanges(UserName);

                return MsgKeys.DeletedSuccessfully;
            }

            return MsgKeys.ChildEntityExists;
        }



        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Delete Response.</returns>
        /// <returns>Null, if model state is not valid.</returns>
        public async Task<DeleteResponse> BulkDelete(BulkDeleteModel model)
        {
            var query = _repository.Query(x => model.Ids.Contains(x.Id))
                .Include(x => x.ServicePoints).Include(x => x.ContactLocations);

            var list = (await query.ToListAsync())
                .FindAll(x => x.ServicePoints.Count == 0 && x.ContactLocations.Count == 0);

            return MultiDelete(model.Ids.Count(), list);
        }

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>Delete Response.</returns>
        /// <returns>Null, if model state is not valid.</returns>
        public DeleteResponse DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Delete all locations called with params: {QueryStringParams}", queryStringParams);

            var result = _repository.Get(_repository.Query(),
                queryStringParams.FilterExpression,
                x => x.ServicePoints, x => x.ContactLocations);

            var total = result.List.Count();

            var list = result.List.FindAll(x => x.ServicePoints.Count == 0 && x.ContactLocations.Count == 0);

            return MultiDelete(total, list);
        }

        /// <summary>
        /// Gets the delete response.
        /// </summary>
        /// <param name="total">The total items required to be deleted.</param>
        /// <param name="list">The list of items to be deleted.</param>
        /// <returns>Delete Response.</returns>
        /// <returns>Null, if the list is empty.</returns>
        private DeleteResponse MultiDelete(int total, List<LocationEntity> list)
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
        /// Adds the AddLocationss.
        /// </summary>
        private void AddContacts(int LocationId, List<int> ContactIds)
        {
            // Delete existing Locations
            _contactLocationRepository.Delete(x => x.LocationId == LocationId);

            // Add Locations
            if (ContactIds.Count > 0)
            {
                foreach (var item in ContactIds)
                {
                    _contactLocationRepository.Insert(new ContactLocationEntity
                    {
                        ContactId = item,
                        LocationId = LocationId
                    });
                }
            }

            // Save changes
            _contactLocationRepository.SaveChanges(UserName);
        }

        public async Task<List<AllContactsModel>> GetContacts(int locationId)
        {

            var query = _contactLocationRepository.Query(x => x.LocationId == locationId)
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
