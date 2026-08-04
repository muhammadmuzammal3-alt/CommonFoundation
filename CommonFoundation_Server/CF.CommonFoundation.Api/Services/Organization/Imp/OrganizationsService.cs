using AutoMapper;
using CF.AssetsManager;
using CF.CommonFoundation.Api.Models.MetaData;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.Domain.Core.Repository.Impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Models.Helpers;
using CF.Shared.Models.Models;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services.Organization.Imp
{
    /// <summary>
    /// Organization Service Implementation
    /// </summary>
    public class OrganizationsService : BaseService, IOrganizationsService
    {
        /// <summary>
        /// The path where files for the repository will be stored.
        /// </summary>
        public static readonly string PATH_NAME = "OrganizationModels";

        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRepository<LocationEntity> _locationRepository;
        private readonly CF.Shared.Services.Location.ISharedLocationsService _locationsService;
        private readonly IRepository<Domain.Core.Entities.OrganizationEntity> _repository;
        private readonly IRepository<Domain.Core.Entities.DateFormatEntity> _dateFormateRepository;
        private readonly IRepository<Domain.Core.Entities.ThousandSeparatorEntity> _thousandSeparatorRepository;
        private readonly IRepository<OrganizationTypeEntity> _organizationTypeRepository;
        private readonly IStorageManager _storageManager;
        private readonly IRepository<ContactOrganizationEntity> _contactOrganizationRepository;
        private readonly IRepository<ContactContactTypeEntity> _contactContactTypeRepository;
        private readonly IRepository<EmailAlertEntity> _emailAlertRepository;
        private readonly IRepository<SMSAlertEntity> _smsAlertRepository;
        private readonly IRepository<ViberAlertEntity> _viberAlertRepository;
        private readonly ICustomRepository<ConnectionSecurityEntity> _connectionSecurityRepository;
        private readonly ICustomRepository<EncodingEntity> _encodingRepository;


        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationsService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="httpContext"></param>
        /// <param name="storageManager"></param>
        /// <param name="locationsService">The locations service.</param>
        public OrganizationsService(CFDbContext context,
            IMapper mapper,
            ILogger<OrganizationsService> logger,
            IEventSender sender, IHttpContextAccessor httpContext,
             IStorageManager storageManager,
            CF.Shared.Services.Location.ISharedLocationsService locationsService) : base(httpContext)
        {
            _locationRepository = new GenericRepository<LocationEntity>(context);
            _repository = new GenericRepository<Domain.Core.Entities.OrganizationEntity>(context);
            _dateFormateRepository = new GenericRepository<Domain.Core.Entities.DateFormatEntity>(context);
            _organizationTypeRepository = new GenericRepository<OrganizationTypeEntity>(context);
            _thousandSeparatorRepository = new GenericRepository<Domain.Core.Entities.ThousandSeparatorEntity>(context);
            _contactOrganizationRepository = new GenericRepository<ContactOrganizationEntity>(context);
            _contactContactTypeRepository = new GenericRepository<ContactContactTypeEntity>(context);

            _emailAlertRepository = new GenericRepository<EmailAlertEntity>(context);
            _smsAlertRepository = new GenericRepository<SMSAlertEntity>(context);
            _viberAlertRepository = new GenericRepository<ViberAlertEntity>(context);
            _connectionSecurityRepository = new CustomRepository<ConnectionSecurityEntity>(context);
            _encodingRepository = new CustomRepository<EncodingEntity>(context);


            ((GenericRepository<Domain.Core.Entities.OrganizationEntity>)_repository).AfterSave =
            ((GenericRepository<OrganizationTypeEntity>)_organizationTypeRepository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _storageManager = storageManager;
            _logger = logger;
            _locationsService = locationsService;
            _mapper = mapper;
        }

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>Paged Result of Organization Model</returns>
        public PagedResult<OrganizationModel> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get Organizations Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<OrganizationModel> result = null;
            try
            {
                QueryResult<OrganizationEntity> queryResult = _repository.Get(
                        queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber,
                        x => x.OrganizationType,
                        x => x.DateFormat,
                        x => x.ThousandSeparator,
                        x => x.DecimalSeparator,
                        x => x.EmailAlert,
                        x => x.EmailAlert.ConnectionSecurity,
                        x => x.SMSAlert,
                        x => x.SMSAlert.Encoding,
                        x => x.ViberAlert);

                int total = queryResult.Count;
                IEnumerable<OrganizationEntity> list = queryResult.List;

                result = new PagedResult<OrganizationModel>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x =>
                         {
                             var model = _mapper.Map<OrganizationModel>(x);

                             model.CommunicationChannelEmail = _mapper.Map<EmailAlertUpdateModel>(x.EmailAlert);
                             if(model.CommunicationChannelEmail != null && !string.IsNullOrWhiteSpace(model.CommunicationChannelEmail.Password))
                                 model.CommunicationChannelEmail.Password = EncryptionHelper.DecryptString(model.CommunicationChannelEmail.Password);
                             
                             model.CommunicationChannelSms = _mapper.Map<SMSAlertUpdateModel>(x.SMSAlert);
                             model.CommunicationChannelViber = _mapper.Map<ViberAlertUpdateModel>(x.ViberAlert);

                             return model;  
                         } ).ToList(),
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
        public async Task<IEnumerable<OrganizationModel>> GetActive()
        {
            var result = await _repository.GetAllActiveAsync("Name");
            return result.List.Select(x => _mapper.Map<OrganizationModel>(x)).ToList();
        }

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An organization Model.</returns>
        public async Task<OrganizationModel> Get(int id)
        {
            var entity = await _repository.GetById(id);

            if (entity == null)
            {
                return null;
            }

            return _mapper.Map<OrganizationModel>(entity);
        }


        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <param name="file"></param>
        /// <returns>An organization Model.</returns>
        public async Task<OrganizationModel> Post(OrganizationModel model, IFormFile file)
        {
            var entity = _mapper.Map<Domain.Core.Entities.OrganizationEntity>(model);

            using (var trans = _repository.GetTransaction())
            {
                try
                {
                    _repository.Insert(entity);
                    _repository.SaveChanges(UserName);

                    if (file != null)
                    {
                        // Build file path
                        string path = $"{PATH_NAME}/{entity.Id}{Path.GetExtension(file.FileName)}";
                        if (await SaveOrganizationImage(path, file))
                        {
                            // update image file name and path
                            entity.FilePath = path;

                            // update entity
                            _repository.Update(entity);
                            _repository.SaveChanges(UserName);
                        }
                    }

                    // Add organization locations
                    _locationsService.SaveOrganizationLocations(entity.Id, model.Locations);

                    // Add Contacts
                    AddContacts(entity.Id, model.ContactIds);

                    _logger.LogInformation("Organization inserted with id: {OrganizationEntityId}", entity.Id);

                    // Commit transaction
                    await trans.CommitAsync();
                }
                catch
                {
                    // Rollback transaction
                    await trans.RollbackAsync();

                    // If transaction is not successfull remove files from storage.
                    await _storageManager.RemoveFile(entity.FilePath);

                    // Show Error message
                    throw;
                }
            }

            return _mapper.Map<OrganizationModel>(entity);
        }
        /// <summary>
        /// Saves the machine model images.
        /// </summary>
        /// <param name="path"></param>
        /// <param name="file">The files collection.</param>
        private async Task<bool> SaveOrganizationImage(string path,
          IFormFile file)
        {
            try
            {
                // File storage result
                bool fileSaved = false;

                // Save image in database
                await using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    fileSaved = await _storageManager.StoreFile(path, stream);
                }
                if (fileSaved)
                {
                    return true;
                }
            }
            catch (Exception e)
            {
                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
            return false;
        }

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <param name="file"></param>
        /// <returns>An organization model </returns>
        /// <returns>null, if the model is not found</returns>
        public async Task<OrganizationModel> Put(int id, OrganizationModel model, IFormFile file)
        {

            var entity = _mapper.Map<Domain.Core.Entities.OrganizationEntity>(model);
            if (id != entity.Id)
            {
                return null;
            }

            // User cannot delete default organization even if setting isActive false.
            if (Domain.Core.Entities.OrganizationEntity.IsFixed(entity.Id)) entity.IsActive = true;

            using (var trans = _repository.GetTransaction())
            {
                try
                {
                    if (file != null)
                    {
                        if (entity.FilePath != null)
                        {
                            await _storageManager.RemoveFile(entity.FilePath);
                        }
                        // Build file path
                        string path = $"{PATH_NAME}/{entity.Id}{Path.GetExtension(file.FileName)}";
                        if (await SaveOrganizationImage(path, file))
                        {
                            // update image file name and path
                            entity.FilePath = path;
                        }
                    }
                    else
                    {
                        var getPrevPath = _repository.Query(a => a.Id == id).AsNoTracking().FirstOrDefault();
                        entity.FilePath = getPrevPath.FilePath;

                    }

                    _repository.Update(entity);
                    _repository.SaveChanges(UserName);

                    // Add organization locations
                    if (model.Locations.Count() != 0)
                    {
                        _locationsService.SaveOrganizationLocations(entity.Id, model.Locations);
                    }

                    // Add Contacts
                    AddContacts(model.Id, model.ContactIds);

                    _logger.LogInformation("Organization updated with id: {0OrganizationEntityId}", entity.Id);

                    // Commit transaction
                    await trans.CommitAsync();
                }
                catch (Exception)
                {
                    // Rollback transaction
                    await trans.RollbackAsync();

                    // Show Error message
                    throw;
                }
            }

            return _mapper.Map<OrganizationModel>(entity);
        }

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        public async Task<String> Delete(int id)
        {
            if (Domain.Core.Entities.OrganizationEntity.IsFixed(id)) return MsgKeys.NotAllowed;

            var query = _repository.Query(x => x.Id == id)
                .Include(x => x.Users)
                .Include(x => x.WorkingSchedules)
                .Include(x => x.HolidayProfiles)
                .Include(x => x.ContactOrganizations);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null) return MsgKeys.ObjectNotExists;


            if (entity.Users.Count == 0 &&
                entity.WorkingSchedules.Count == 0 &&
                entity.HolidayProfiles.Count == 0 &&
                entity.ContactOrganizations.Count == 0)
            {
                entity.IsActive = false;
                _repository.SaveChanges(UserName);

                return MsgKeys.DeletedSuccessfully;
            }

            return MsgKeys.ChildEntityExists;
        }

        /// <summary>
        /// Get all organization types.
        /// </summary>
        /// <returns>List of Organization Type Models</returns>
        public IEnumerable<OrganizationTypeModel> GetTypes()
        {
            return _organizationTypeRepository.Get().List.Select(x => _mapper.Map<OrganizationTypeModel>(x));
        }

        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Success or failure code with respective message.</returns>
        /// <returns>Null if the model state is not valid</returns>
        public async Task<DeleteResponse> BulkDelete(BulkDeleteModel model)
        {
            var query = _repository.Query(x => model.Ids.Contains(x.Id))
                .Include(x => x.Users)
                .Include(x => x.WorkingSchedules)
                .Include(x => x.HolidayProfiles)
                .Include(x => x.ContactOrganizations);

            var list = (await query.ToListAsync()).FindAll(x => !Domain.Core.Entities.OrganizationEntity.IsFixed(x.Id) &&
                                x.Users.Count == 0 &&
                                x.WorkingSchedules.Count == 0 &&
                                x.HolidayProfiles.Count == 0 &&
                                x.ContactOrganizations.Count == 0);

            return MultiDelete(model.Ids.Length, list);
        }

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        public DeleteResponse DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Delete all organizations called with params: {QueryStringParams}", queryStringParams);

            var result = _repository.Get(_repository.Query(),
                queryStringParams.FilterExpression,
                x => x.Users,
                x => x.WorkingSchedules,
                x => x.HolidayProfiles,
                x => x.ContactOrganizations);

            var total = result.List.Count();

            var list = result.List.FindAll(x => !Domain.Core.Entities.OrganizationEntity.IsFixed(x.Id) &&
                                x.Users.Count == 0 &&
                                x.WorkingSchedules.Count == 0 &&
                                x.HolidayProfiles.Count == 0 &&
                                x.ContactOrganizations.Count == 0);

            return MultiDelete(total, list);
        }

        /// <summary>
        /// Gets the delete response.
        /// </summary>
        /// <param name="total">The total items required to be deleted.</param>
        /// <param name="list">The list of items to be deleted.</param>
        /// <returns>An IActionResult.</returns>
        private DeleteResponse MultiDelete(int total, List<Domain.Core.Entities.OrganizationEntity> list)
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
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An organization Model.</returns>
        public async Task<EmailAlertUpdateModel> PostEmailAlert(EmailAlertAddModel model)
        {
            var entity = _mapper.Map<EmailAlertEntity>(model);

            using (var trans = _emailAlertRepository.GetTransaction())
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(entity.Password))
                        entity.Password = EncryptionHelper.EncryptString(entity.Password);

                    _emailAlertRepository.Insert(entity);
                    _emailAlertRepository.SaveChanges(UserName);

                    _logger.LogInformation("EmailAlert inserted with id: {OrganizationEntityId}", entity.Id);

                    //Associate with organization
                    var organization = _repository.Query(x => x.Id == model.OrganizationId).FirstOrDefault();

                    organization.EmailAlertId = entity.Id;
                    _repository.Update(organization);
                    _repository.SaveChanges(UserName);


                    // Commit transaction
                    await trans.CommitAsync();
                }
                catch
                {
                    // Rollback transaction
                    await trans.RollbackAsync();

                    _logger.LogInformation("Email Alert not inserted. ", entity.Id);

                    // Show Error message
                    throw;
                }
            }
            var returnModel = _mapper.Map<EmailAlertUpdateModel>(entity);
            if (!string.IsNullOrWhiteSpace(returnModel.Password))
                returnModel.Password = EncryptionHelper.DecryptString(returnModel.Password);

            returnModel.ConnectionSecurity = _mapper.Map<IdNameModelBase>(_connectionSecurityRepository.Query(x => x.Id == entity.ConnectionSecurityId).FirstOrDefault());

            return returnModel;
        }


        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An organization model </returns>
        /// <returns>null, if the model is not found</returns>
        public async Task<EmailAlertUpdateModel> PutEmailAlert(EmailAlertUpdateModel model)
        {

            var entity = _mapper.Map<EmailAlertEntity>(model);

            using (var trans = _emailAlertRepository.GetTransaction())
            {
                try
                {
                    entity.Password = EncryptionHelper.EncryptString(entity.Password);

                    _emailAlertRepository.Update(entity);
                    _emailAlertRepository.SaveChanges(UserName);

                    _logger.LogInformation("Email Alert updated with id: {0OrganizationEntityId}", entity.Id);

                    model.ConnectionSecurity = _mapper.Map<IdNameModelBase>(_connectionSecurityRepository.Query(x => x.Id == entity.ConnectionSecurityId).FirstOrDefault());

                    // Commit transaction
                    await trans.CommitAsync();
                }
                catch (Exception)
                {
                    // Rollback transaction
                    await trans.RollbackAsync();

                    // Show Error message
                    throw;
                }
            }

            return model;
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An organization Model.</returns>
        public async Task<SMSAlertUpdateModel> PostSMSAlert(SMSAlertAddModel model)
        {
            var entity = _mapper.Map<SMSAlertEntity>(model);

            using (var trans = _smsAlertRepository.GetTransaction())
            {
                try
                {
                    _smsAlertRepository.Insert(entity);
                    _smsAlertRepository.SaveChanges(UserName);

                    _logger.LogInformation("SMS Alert inserted with id: {OrganizationEntityId}", entity.Id);

                    //Associate with organization
                    var organization = _repository.Query(x => x.Id == model.OrganizationId).FirstOrDefault();

                    organization.SMSAlertId = entity.Id;
                    _repository.Update(organization);
                    _repository.SaveChanges(UserName);



                    // Commit transaction
                    await trans.CommitAsync();
                }
                catch
                {
                    // Rollback transaction
                    await trans.RollbackAsync();

                    _logger.LogInformation("SMS Alert not inserted. ", entity.Id);

                    // Show Error message
                    throw;
                }
            }
            var returnModel = _mapper.Map<SMSAlertUpdateModel>(entity);
            returnModel.Encoding = _mapper.Map<IdNameModelBase>(_encodingRepository.Query(x => x.Id == entity.EncodingId).FirstOrDefault());

            return returnModel;
        }


        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An organization model </returns>
        /// <returns>null, if the model is not found</returns>
        public async Task<SMSAlertUpdateModel> PutSMSAlert(SMSAlertUpdateModel model)
        {

            var entity = _mapper.Map<SMSAlertEntity>(model);

            using (var trans = _smsAlertRepository.GetTransaction())
            {
                try
                {
                    _smsAlertRepository.Update(entity);
                    _smsAlertRepository.SaveChanges(UserName);

                    _logger.LogInformation("Email Alert updated with id: {0OrganizationEntityId}", entity.Id);

                    model.Encoding = _mapper.Map<IdNameModelBase>(_encodingRepository.Query(x => x.Id == entity.EncodingId).FirstOrDefault());

                    // Commit transaction
                    await trans.CommitAsync();
                }
                catch (Exception)
                {
                    // Rollback transaction
                    await trans.RollbackAsync();

                    // Show Error message
                    throw;
                }
            }

            return model;
        }


        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An organization Model.</returns>
        public async Task<ViberAlertUpdateModel> PostViberAlert(ViberAlertAddModel model)
        {
            var entity = _mapper.Map<ViberAlertEntity>(model);

            using (var trans = _viberAlertRepository.GetTransaction())
            {
                try
                {
                    _viberAlertRepository.Insert(entity);
                    _viberAlertRepository.SaveChanges(UserName);

                    _logger.LogInformation("EmailAlert inserted with id: {OrganizationEntityId}", entity.Id);

                    //Associate with organization
                    var organization = _repository.Query(x => x.Id == model.OrganizationId).FirstOrDefault();

                    organization.ViberAlertId = entity.Id;
                    _repository.Update(organization);
                    _repository.SaveChanges(UserName);

                    // Commit transaction
                    await trans.CommitAsync();
                }
                catch
                {
                    // Rollback transaction
                    await trans.RollbackAsync();

                    _logger.LogInformation("Email Alert not inserted. ", entity.Id);

                    // Show Error message
                    throw;
                }
            }

            return _mapper.Map<ViberAlertUpdateModel>(entity);
        }


        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An organization model </returns>
        /// <returns>null, if the model is not found</returns>
        public async Task<ViberAlertUpdateModel> PutViberAlert(ViberAlertUpdateModel model)
        {

            var entity = _mapper.Map<ViberAlertEntity>(model);

            using (var trans = _viberAlertRepository.GetTransaction())
            {
                try
                {
                    _viberAlertRepository.Update(entity);
                    _viberAlertRepository.SaveChanges(UserName);

                    _logger.LogInformation("Email Alert updated with id: {0OrganizationEntityId}", entity.Id);

                    // Commit transaction
                    await trans.CommitAsync();
                }
                catch (Exception)
                {
                    // Rollback transaction
                    await trans.RollbackAsync();

                    // Show Error message
                    throw;
                }
            }

            return model;
        }

        /// <summary>
        /// GetDateFormates
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<DateFormatModel>> GetDateFormates()
        {
            var result = await _dateFormateRepository.GetAllActiveAsync("Format");

            return result.List.Select(x => _mapper.Map<DateFormatModel>(x)).ToList();
        }

        /// <summary>
        /// GetThousandSeparator
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<ThousandSeparatorModel>> GetThousandSeparator()
        {
            var result = await _thousandSeparatorRepository.GetAllActiveAsync("Name");

            return result.List.Select(x => _mapper.Map<ThousandSeparatorModel>(x)).ToList();
        }

        /// <summary>
        /// Adds the AddOrganizations.
        /// </summary>
        private void AddContacts(int OrganizationId, List<int> ContactIds)
        {
            // Delete existing Organizations
            _contactOrganizationRepository.Delete(x => x.OrganizationId == OrganizationId);

            // Add Organizations
            if (ContactIds.Count > 0)
            {
                foreach (var item in ContactIds)
                {
                    _contactOrganizationRepository.Insert(new ContactOrganizationEntity
                    {
                        ContactId = item,
                        OrganizationId = OrganizationId
                    });
                }
            }

            // Save changes
            _contactOrganizationRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// GetContacts
        /// </summary>
        /// <param name="organizationId"></param>
        /// <returns></returns>
        public async Task<List<Shared.Models.Models.AllContactsModel>> GetContacts(int organizationId)
        {
            var query = _contactOrganizationRepository.Query(x => x.OrganizationId == organizationId)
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
                var model = _mapper.Map<Shared.Models.Models.AllContactsModel>(x);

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
