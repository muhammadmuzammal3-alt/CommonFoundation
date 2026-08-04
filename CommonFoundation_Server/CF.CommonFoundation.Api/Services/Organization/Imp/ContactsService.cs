using AutoMapper;
using CF.CommonFoundation.Api.Controllers.v1.Organization;
using CF.CommonFoundation.Api.Models.MetaData;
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

namespace CF.CommonFoundation.Api.Services.Organization.Imp
{
    /// <summary>
    /// ContactsService
    /// </summary>
    public class ContactsService : BaseService, IContactsService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRepository<ContactEntity> _contactRepository;
        private readonly IRepository<ContactTypeEntity> _contactTypeRepository;
        private readonly IRepository<ContactContactTypeEntity> _contactContactTypeRepository;
        private readonly IRepository<ContactOrganizationEntity> _contactOrganizationRepository;
        private readonly IRepository<Domain.Core.Entities.OrganizationEntity> _organizationrepository;

        private readonly IRepository<ContactServicePointEntity> _contactServicePointRepository;
        private readonly IRepository<ContactLocationEntity> _contactLocationRepository;
        private readonly IRepository<ContactServicePointGroupEntity> _contactServicePointGroupRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="LocationsService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="httpContext"></param>
        /// <param name="sender">The sender.</param>
        public ContactsService(CFDbContext context,
            IMapper mapper,
            ILogger<ContactsController> logger,
            IHttpContextAccessor httpContext,
            IEventSender sender) : base(httpContext)
        {
            _contactRepository = new GenericRepository<ContactEntity>(context);
            _contactTypeRepository = new GenericRepository<ContactTypeEntity>(context);
            _organizationrepository = new GenericRepository<Domain.Core.Entities.OrganizationEntity>(context);

            _contactContactTypeRepository = new GenericRepository<ContactContactTypeEntity>(context);

            _contactOrganizationRepository = new GenericRepository<ContactOrganizationEntity>(context);
            _contactServicePointRepository = new GenericRepository<ContactServicePointEntity>(context);
            _contactLocationRepository = new GenericRepository<ContactLocationEntity>(context);
            _contactServicePointGroupRepository = new GenericRepository<ContactServicePointGroupEntity>(context);

            ((GenericRepository<ContactEntity>)_contactRepository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _logger = logger;
            _mapper = mapper;
        }

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>Paged Result of Organization Model</returns>
        public PagedResult<AllContactsModel> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get Contacts Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<AllContactsModel> result = null;
            try
            {
                var model  = FilterDataExist.FilterDataExistOrNot(queryStringParams.FilterData);
                List<int> contactsIds = new();
                QueryResult<ContactEntity> queryResult = new();
                if (model != null)
                {
                    contactsIds = _contactContactTypeRepository.Query(x => model.Ids.Contains(x.ContactTypeId))
                                                                 .Select(x => x.ContactId).ToList();


                    contactsIds = contactsIds.Distinct().ToList();

                    queryResult = _contactRepository.GetPaginatedByQuery(
                                    _contactRepository.Query(x => contactsIds.Contains(x.Id)),
                                    queryStringParams.FilterExpression,
                                    queryStringParams.OrderBy,
                                    queryStringParams.PageSize,
                                    queryStringParams.PageNumber);
                }
                else
                {
                   queryResult = _contactRepository.Get(queryStringParams.FilterExpression,
                                                       queryStringParams.OrderBy,
                                                       queryStringParams.PageSize,
                                                       queryStringParams.PageNumber);
                }

                

                int total = queryResult.Count;
                IEnumerable<ContactEntity> list = queryResult.List;

                var contactIds = list.Select(x => x.Id).ToList();
                var contactAndTypes = _contactContactTypeRepository.Query(x => contactIds.Contains(x.ContactId))
                                                                   .Include(x => x.ContactType).ToList();

                var contactAndOrganization = _contactOrganizationRepository.Query(x => contactIds.Contains(x.ContactId))
                                                                   .Include(x => x.Organization).ToList();

                result = new PagedResult<AllContactsModel>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x =>
                         {
                             var model = _mapper.Map<AllContactsModel>(x);

                             model.ContactTypes = _mapper.Map<List<ContactTypesModel>>(contactAndTypes
                                                                            .Where(y => y.ContactId == x.Id)
                                                                            .Select(y => y.ContactType).ToList());
                             model.Organizations = _mapper.Map<List<IdNameModelBase>>(contactAndOrganization
                                                                            .Where(y => y.ContactId == x.Id)
                                                                            .Select(y => y.Organization).ToList());
                             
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
        /// <returns>List of Organization Model</returns>
        public List<AllContactsModel> GetActive()
        {
            var result = _contactRepository.Query(x => x.IsActive == true).ToList();
            var contactIds = result.Select(x => x.Id).ToList();
            var contactAndTypes = _contactContactTypeRepository.Query(x => contactIds.Contains(x.ContactId))
                                                               .Include(x => x.ContactType).ToList();

            var contactAndOrganization = _contactOrganizationRepository.Query(x => contactIds.Contains(x.ContactId))
                                                                   .Include(x => x.Organization).ToList();

            var temp =  result.Select(x =>
            {
                var model = _mapper.Map<AllContactsModel>(x);

                model.ContactTypes = _mapper.Map<List<ContactTypesModel>>(contactAndTypes
                                                                            .Where(y => y.ContactId == x.Id)
                                                                            .Select(y => y.ContactType).ToList());
                model.Organizations = _mapper.Map<List<IdNameModelBase>>(contactAndOrganization
                                                                            .Where(y => y.ContactId == x.Id)
                                                                            .Select(y => y.Organization).ToList());
                return model;
            } ).ToList();

            return temp;
        }

        /// <summary>
        /// Create Contact
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<AllContactsModel> Create(ContactAddModel model)
        {
            var entity = _mapper.Map<ContactEntity>(model);

            //Duplicates on contact must not be allowed.
            var duplicateContact = _contactRepository.GetFirstOrDefault(x => (x.Name == model.Name || x.Surname == model.Surname)
                                                                             && (x.Email == model.Email || x.Mobile == model.Mobile));

            if (duplicateContact != null) return null;

            //check domain is correct
            if (!string.IsNullOrWhiteSpace(model.Email))
            {
                var domainsList = IsDomainAvailable(model.OrganizationIds, model.Email);
                if (domainsList != null)
                    return new AllContactsModel
                    {
                        Domains = domainsList
                    };
            }
            
            AllContactsModel returnModel = new();
            using (var trans = _contactRepository.GetTransaction())
            {
                try
                {
                    _contactRepository.Insert(entity);
                    _contactRepository.SaveChanges(UserName);

                    // Add Contact Types
                    AddContactTypes(entity.Id,model.ContactTypeIds);

                    // Add Oranizations
                    AddOrganizations(entity.Id, model.OrganizationIds);

                    // Add ServicePoints
                    AddServicePoints(entity.Id, model.ServicePointIds);

                    // Add Locations
                    AddLocations(entity.Id, model.LocationIds);

                    // Add ServicePointGroups
                    AddServicePointGroups(entity.Id, model.ServicePointGroupIds);

                    var contactAndTypes = _contactContactTypeRepository.Query(x => entity.Id == x.ContactId)
                                                               .Include(x => x.ContactType).ToList();

                    var contactAndOrganization = _contactOrganizationRepository.Query(x => entity.Id == x.ContactId)
                                                                           .Include(x => x.Organization).ToList();

                    returnModel = _mapper.Map<AllContactsModel>(entity);

                    returnModel.ContactTypes = _mapper.Map<List<ContactTypesModel>>(contactAndTypes
                                                                            .Where(y => y.ContactId == entity.Id)
                                                                            .Select(y => y.ContactType).ToList());
                    returnModel.Organizations = _mapper.Map<List<IdNameModelBase>>(contactAndOrganization
                                                                                .Where(y => y.ContactId == entity.Id)
                                                                                .Select(y => y.Organization).ToList());

                    // Commit transaction
                    await trans.CommitAsync();
                }
                catch (Exception e)
                {
                    // Rollback transaction
                    await trans.RollbackAsync();

                    // Log error message
                    _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                    // Rethrow exception
                    throw;
                }
            }

            return returnModel;
        }

        /// <summary>
        /// GetAllContactTypes
        /// </summary>
        /// <returns></returns>
        public async Task<List<ContactTypesModel>> GetAllContactTypes()
        {
            var result = await _contactTypeRepository.GetAllActiveAsync("Name");
            return result.List.Select(x => _mapper.Map<ContactTypesModel>(x)).ToList();
        }

        /// <summary>
        /// Update Contact
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<AllContactsModel> Update(ContactUpdateModel model)
        {
            var entity = _mapper.Map<ContactEntity>(model);

            //Duplicates on contact must not be allowed.
            var duplicateContact = _contactRepository.GetFirstOrDefault(x => x.Id != model.Id && (x.Name == model.Name || x.Surname == model.Surname)
                                                                             && (x.Email == model.Email || x.Telephone == model.Telephone));

            if (duplicateContact != null) return null;

            //check domain is correct
            if (!string.IsNullOrWhiteSpace(model.Email))
            {
                var domainsList = IsDomainAvailable(model.OrganizationIds, model.Email);
                if (domainsList != null)
                    return new AllContactsModel
                    {
                        Domains = domainsList
                    };
            }

            AllContactsModel returnModel = new();

            using (var trans = _contactRepository.GetTransaction())
            {
                try
                {
                    _contactRepository.Update(entity);
                    _contactRepository.SaveChanges(UserName);

                    // Add Contact Types
                    AddContactTypes(entity.Id, model.ContactTypeIds);

                    // Add Oranizations
                    AddOrganizations(entity.Id, model.OrganizationIds);

                    // Add ServicePoints
                    AddServicePoints(entity.Id, model.ServicePointIds);

                    // Add Locations
                    AddLocations(entity.Id, model.LocationIds);

                    // Add ServicePointGroups
                    AddServicePointGroups(entity.Id, model.ServicePointGroupIds);
                    var contactAndTypes = _contactContactTypeRepository.Query(x => entity.Id == x.ContactId)
                                                              .Include(x => x.ContactType).ToList();

                    var contactAndOrganization = _contactOrganizationRepository.Query(x => entity.Id == x.ContactId)
                                                                           .Include(x => x.Organization).ToList();

                    returnModel = _mapper.Map<AllContactsModel>(entity);

                    returnModel.ContactTypes = _mapper.Map<List<ContactTypesModel>>(contactAndTypes
                                                                            .Where(y => y.ContactId == entity.Id)
                                                                            .Select(y => y.ContactType).ToList());
                    returnModel.Organizations = _mapper.Map<List<IdNameModelBase>>(contactAndOrganization
                                                                                .Where(y => y.ContactId == entity.Id)
                                                                                .Select(y => y.Organization).ToList());
                    // Commit transaction
                    await trans.CommitAsync();
                }
                catch
                {
                    // Rollback transaction
                    await trans.RollbackAsync();

                    // Rethrow exception
                    throw;
                }
            }
            return returnModel;
        }

        /// <summary>
        /// DeleteById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string DeleteById(long id)
        {
            var entity = _contactRepository.Query(x => x.Id == id)
                                           .Include(x => x.ContactLocations)
                                           .Include(x => x.ContactServicePointGroups)
                                           .Include(x => x.ContactServicePoints).FirstOrDefault();

            if (entity == null) return MsgKeys.ObjectNotExists;

            if (entity.ContactLocations.Count == 0 && entity.ContactServicePointGroups.Count == 0 && entity.ContactServicePoints.Count == 0)
            {
                entity.IsActive = false;
                _contactRepository.SaveChanges(UserName);

                return MsgKeys.DeletedSuccessfully;
            }

            return MsgKeys.ChildEntityExists;
        }

        /// <summary>
        /// Endpoint to delete bulk of Global messages records. 
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Success message or Invalid inputs</returns>
        public async Task<CustomDeleteResponse> BulkDelete(CustomBulkDeleteModel model)
        {
            var query = _contactRepository.Query(x => model.Ids.Contains(x.Id))
                                          .Include(x => x.ContactLocations)
                                          .Include(x => x.ContactServicePointGroups)
                                          .Include(x => x.ContactServicePoints);

            var list = (await query.ToListAsync()).FindAll(x => x.ContactLocations.Count == 0
                                                && x.ContactServicePointGroups.Count == 0 && x.ContactServicePoints.Count == 0);
           
            return MultiDelete(model.Ids.Length, list);
        }

        /// <summary>
        /// Delete multiple records given in the list.
        /// </summary>
        /// <param name="total"></param>
        /// <param name="list"></param>
        /// <returns>Number of records deleted and Ids of that record in Response body.</returns>
        private CustomDeleteResponse MultiDelete(int total, List<ContactEntity> list)
        {
            if (list.Count > 0)
            {
                list.ForEach(x => x.IsActive = false);

                _contactRepository.SaveChanges(UserName);

                return new CustomDeleteResponse
                {
                    Deleted = list.Count,
                    Ids = list.Select(x => (long)x.Id).ToArray(),
                    Total = total
                };
            }

            return null;
        }

        /// <summary>
        ///  Endpoint to delete all Global messages records,
        ///  on the basis of filter expression. 
        /// </summary>
        /// <param name="filterExpression"></param>
        /// <returns>success message or bad request if child exist</returns>
        public CustomDeleteResponse DeleteAll(string filterExpression)
        {
            var result = _contactRepository.Get(_contactRepository.Query(),
                                                        filterExpression,
                                                        x => x.ContactServicePoints,
                                                        x => x.ContactServicePointGroups,
                                                        x => x.ContactLocations);

            return MultiDelete(result.Count, result.List.FindAll(x => x.ContactServicePoints.Count == 0 && x.ContactServicePointGroups.Count == 0 && x.ContactLocations.Count == 0));
        }

        /// <summary>
        /// Updates message severity and/or colour and/or message type and/or global category,
        /// of multiple global messages.
        /// </summary>
        /// <param name="model">User bulk update model object containing information to be updated.</param>
        /// <returns>Success or failure message.</returns>
        public async Task<bool> BulkUpdate(ContactBulkUpdateModel model)
        {
            using var trans = _contactRepository.GetTransaction();
            try
            {
                var query = _contactRepository.Query(x =>
                            model.ContactIds.Contains(x.Id));

                var list = await query.ToListAsync();

                // Bulk update function
                BulkUpdate(model, list);

                // Commit transaction
                await trans.CommitAsync();

                return true;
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
        /// Updates message severity and/or colour and/or message type and/or global category, 
        /// of multiple global messages.
        /// </summary>
        /// <param name="model">The global messages bulk update model.</param>
        /// <param name="list">The list of global messages to be updated.</param>
        private void BulkUpdate(ContactBulkUpdateModel model, List<ContactEntity> list)
        {
            list.ForEach(x =>
            {
                if (model.Status != null) x.Status = (bool)model.Status;

                if(model.OrganizationIds.Any())
                    AddOrganizations(x.Id, model.OrganizationIds);

                // Add Contact Types
                if (model.ContactTypeIds.Any())
                    AddContactTypes(x.Id, model.ContactTypeIds);

            });

            // Save changes
            _contactRepository.SaveChanges(UserName);

        }

        /// <summary>
        /// Adds the ContactTypes
        /// </summary>
        private void AddContactTypes(int conatctId, List<int> ContactTypeIds)
        {
            // Delete existing Contact Types
            _contactContactTypeRepository.Delete(x => x.ContactId == conatctId);

            // Add Contact Types
            if (ContactTypeIds.Count > 0)
            {
                foreach (var item in ContactTypeIds)
                {
                    _contactContactTypeRepository.Insert(new ContactContactTypeEntity
                    {
                        ContactId = conatctId,
                        ContactTypeId = item
                    });
                }
            }

            // Save changes
            _contactContactTypeRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// Adds the Organizations.
        /// </summary>
        private void AddOrganizations(int conatctId, List<int> OrganizationIds)
        {
            // Delete existing Organizations
            _contactOrganizationRepository.Delete(x => x.ContactId == conatctId);

            // Add Organizations
            if (OrganizationIds.Count > 0)
            {
                foreach (var item in OrganizationIds)
                {
                    _contactOrganizationRepository.Insert(new ContactOrganizationEntity
                    {
                        ContactId = conatctId,
                        OrganizationId = item
                    });
                }
            }

            // Save changes
            _contactOrganizationRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// Adds the AddServicePoints.
        /// </summary>
        private void AddServicePoints(int conatctId, List<int> ServicePointIds)
        {
            // Delete existing ServicePoints
            _contactServicePointRepository.Delete(x => x.ContactId == conatctId);

            // Add ServicePoints
            if (ServicePointIds.Count > 0)
            {
                foreach (var item in ServicePointIds)
                {
                    _contactServicePointRepository.Insert(new ContactServicePointEntity
                    {
                        ContactId = conatctId,
                        ServicePointId = item
                    });
                }
            }

            // Save changes
            _contactServicePointRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// Adds the AddLocationss.
        /// </summary>
        private void AddLocations(int conatctId, List<int> LocationIds)
        {
            // Delete existing Locations
            _contactLocationRepository.Delete(x => x.ContactId == conatctId);

            // Add Locations
            if (LocationIds.Count > 0)
            {
                foreach (var item in LocationIds)
                {
                    _contactLocationRepository.Insert(new ContactLocationEntity
                    {
                        ContactId = conatctId,
                        LocationId = item
                    });
                }
            }

            // Save changes
            _contactLocationRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// Adds the AddServicePointGroups.
        /// </summary>
        private void AddServicePointGroups(int conatctId, List<int> ServicePointGroupIds)
        {
            // Delete existing ServicePointGroups
            _contactServicePointGroupRepository.Delete(x => x.ContactId == conatctId);

            // Add ServicePointGroups
            if (ServicePointGroupIds.Count > 0)
            {
                foreach (var item in ServicePointGroupIds)
                {
                    _contactServicePointGroupRepository.Insert(new ContactServicePointGroupEntity
                    {
                        ContactId = conatctId,
                        ServicePointGroupId = item
                    });
                }
            }

            // Save changes
            _contactServicePointGroupRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// Adds the AddServicePointGroups.
        /// </summary>
        private List<string> IsDomainAvailable(List<int> organizationIds, string email)
        {
            var allowedDomains = _organizationrepository.Query(x => organizationIds.Contains(x.Id)).Select(x => x.AllowedDomains).ToList();
            allowedDomains.RemoveAll(x => x == null);
            if (allowedDomains == null || allowedDomains.Count == 0) return null;
            List<string> allowedDomainsList = new();
            allowedDomains.ForEach(x =>
            {
                allowedDomainsList.AddRange(x.Trim().Split(";"));
            });
            var emailDomain = email.Trim().Split("@").LastOrDefault().Insert(0, "@");
            if (!allowedDomainsList.Any(x => x.Trim() == emailDomain))
                return allowedDomainsList;

            return null;
        }

        /// <summary>
        /// GetServicePoints
        /// </summary>
        /// <param name="contactId"></param>
        /// <returns></returns>
        public async Task<List<ServicePointModel>> GetServicePoints(int contactId)
        {
            var query = _contactServicePointRepository.Query(x => x.ContactId == contactId)
                .Include(x => x.ServicePoint);

            var list = await query.ToListAsync();

            var modelList = list.Select(x => _mapper.Map<ServicePointModel>(x.ServicePoint)).ToList();
            return modelList;
        }

        /// <summary>
        /// GetLocations
        /// </summary>
        /// <param name="contactId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<List<LocationModel>> GetLocations(int contactId)
        {
            var query = _contactLocationRepository.Query(x => x.ContactId == contactId)
                .Include(x => x.Location)
                    .ThenInclude(x => x.Address)
                        .ThenInclude(x => x.City)
                            .ThenInclude(x => x.Country);

            var list = await query.ToListAsync();

            var modelList = list.Select(x => _mapper.Map<LocationModel>(x.Location)).ToList();
            return modelList;
        }

        /// <summary>
        /// GetServicePointGroups
        /// </summary>
        /// <param name="contactId"></param>
        /// <returns></returns>
        public async Task<List<ServicePointGroupModel>> GetServicePointGroups(int contactId)
        {
            var query = _contactServicePointGroupRepository.Query(x => x.ContactId == contactId)
                .Include(x => x.ServicePointGroup);

            var list = await query.ToListAsync();

            var modelList = list.Select(x => _mapper.Map<ServicePointGroupModel>(x.ServicePointGroup)).ToList();
            return modelList;
        }

        /// <summary>
        /// GetContactById
        /// </summary>
        /// <param name="contactId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public AllContactsModel GetContactById(int contactId)
        {
            var result = _contactRepository.Query(x => x.Id == contactId).FirstOrDefault();
            
            if(result == null) return null;

            var contactAndTypes = _contactContactTypeRepository.Query(x => x.ContactId == contactId)
                                                               .Include(x => x.ContactType).ToList();

            
            var model = _mapper.Map<AllContactsModel>(result);

            model.ContactTypes = _mapper.Map<List<ContactTypesModel>>(contactAndTypes
                                                                        .Where(y => y.ContactId == result.Id)
                                                                        .Select(y => y.ContactType).ToList());
            return model;

        }

        /// <summary>
        /// HardDeleteContactById
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<GenericResponse<int>> HardDeleteContactById(HardDeleteContactByIdModel model)
        {
            using var trans = _contactRepository.GetTransaction();
            try
            {
                if (!model.ApplyChanges.Value)
                {
                    List<int> existsList = new();

                    existsList.AddRange(_contactContactTypeRepository.Query(x => model.Id == x.ContactId).Select(x => x.ContactTypeId).ToList());
                    existsList.AddRange(_contactOrganizationRepository.Query(x => model.Id == x.ContactId).Select(x => x.OrganizationId).ToList());

                    existsList.AddRange(_contactServicePointRepository.Query(x => model.Id == x.ContactId).Select(x => x.ServicePointId).ToList());
                    existsList.AddRange(_contactLocationRepository.Query(x => model.Id == x.ContactId).Select(x => x.LocationId).ToList());
                    existsList.AddRange(_contactServicePointGroupRepository.Query(x => model.Id == x.ContactId).Select(x => x.ServicePointGroupId).ToList());

                    if (existsList.Any())
                    {
                        model.AssociatedEntities = existsList.Count;

                        return new GenericResponse<int>
                        {
                            Items = model.AssociatedEntities,
                            Type =  MessageConstants.Warning ,
                            Key = MsgKeys.PleaseConfirm
                        };
                    }
                }

                // Delete existing Contact Types
                _contactContactTypeRepository.Delete(x => x.ContactId == model.Id);

                _contactContactTypeRepository.SaveChanges(UserName);

                // Delete existing Organizations
                _contactOrganizationRepository.Delete(x => x.ContactId == model.Id);

                _contactOrganizationRepository.SaveChanges(UserName);

                // Delete existing ServicePoints
                _contactServicePointRepository.Delete(x => x.ContactId == model.Id);

                _contactServicePointRepository.SaveChanges(UserName);

                // Delete existing Locations
                _contactLocationRepository.Delete(x => x.ContactId == model.Id);

                _contactLocationRepository.SaveChanges(UserName);

                // Delete existing ServicePointGroups
                _contactServicePointGroupRepository.Delete(x => x.ContactId == model.Id);

                _contactServicePointGroupRepository.SaveChanges(UserName);

                _contactRepository.Delete(model.Id, false);

                _contactRepository.SaveChanges(UserName);

                // Commit transaction
                await trans.CommitAsync();

                return new GenericResponse<int>
                {
                    Items = model.Id,
                    Type = MessageConstants.Info,
                    Key = MsgKeys.DeletedSuccessfully
                };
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


    }
}
