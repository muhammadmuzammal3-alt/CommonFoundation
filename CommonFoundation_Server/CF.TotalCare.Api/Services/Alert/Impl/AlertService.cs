using AutoMapper;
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
using CF.Shared.Models.Privileges;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Helpers;
using CF.TotalCare.Api.Controllers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.BackgroundServices;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.Alert.Impl
{
    public class AlertService: BaseService, IAlertService
    {
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly ICustomEntityRepository<AlertEntity> _alertRepository;
        private readonly ICustomEntityRepository<AlertOrganizationEntity> _alertOrganizationRepository;
        private readonly ICustomEntityRepository<AlertOperationalStatusEntity> _alertOperationalStatusRepository;
        private readonly ICustomEntityRepository<AlertGlobalCategoryEntity> _alertGlobalCategoryRepository;
        private readonly ICustomEntityRepository<AlertGlobalMessageEntity> _alertGlobalMessageRepository;
        private readonly ICustomEntityRepository<AlertServicePointGroupEntity> _alertServicePointGroupRepository;
        private readonly ICustomEntityRepository<AlertServicePointEntity> _alertServicePointRepository;
        private readonly ICustomEntityRepository<AlertContactTypesEntity> _alertContactTypesRepository;
        private readonly ICustomEntityRepository<AlertUserEntity> _alertUserRepository;
        private readonly ICustomEntityRepository<AlertUserRoleEntity> _alertUserRoleRepository;
        private readonly ICustomEntityRepository<AlertUserGroupEntity> _alertUserGroupRepository;
        private readonly ICustomEntityRepository<AlertMessageSeverityEntity> _alertMessageSeverityRepository;
        private readonly ICustomEntityRepository<AlertNotificationEntity> _alertNotificationRepository;
        private readonly ICustomEntityRepository<NotificationAlertTemplateEntity> _notificationAlertTemplateRepository;

        private readonly ICustomEntityRepository<AlertReminderEntity> _alertReminderRepository;
        private readonly ICustomEntityRepository<ReminderContactTypesEntity> _alertReminderContactTypesRepository;
        private readonly ICustomEntityRepository<ReminderUserEntity> _alertReminderUserRepository;
        private readonly ICustomEntityRepository<ReminderUserGroupEntity> _alertReminderUserGroupRepository;
        private readonly ICustomEntityRepository<ReminderUserRoleEntity> _alertReminderUserRoleRepository;
        private readonly ICustomEntityRepository<ReminderAlertTemplateEntity> _alertReminderTemplateRepository;
        private readonly ICustomEntityRepository<ReminderAlertEntity> _reminderAlertRepository;
        private readonly ICustomEntityRepository<ReminderQueueEntity> _reminderQueueRepository;

        private readonly ICustomEntityRepository<AlertTemplateEntity> _alertTemplateRepository;
        private readonly IRepository<OrganizationEntity> _organizationRepository;
        private readonly IRepository<ServicePointGroupEntity> _servicePointGroupRepository;
        private readonly IRepository<ServicePointEntity> _servicePointRepository;
        private readonly IRepository<ContactTypeEntity> _contactTypeRepository;
        private readonly IRepository<UserEntity> _userRepository;
        private readonly IRepository<RoleEntity> _roleRepository;
        private readonly IRepository<UserGroupEntity> _userGroupRepository;

        private readonly ICustomRepository<AlertsView> _alertsViewRepository;

        public AlertService(IMapper mapper,
                                      IEventSender sender,
                                      CFDbContext cfContext,
                                      TotalCareContext context,
                                      ILogger<AlertController> logger,
                                      IHttpContextAccessor httpContext) : base(httpContext)
        {
            _alertRepository = new CustomEntityRepository<AlertEntity>(context);
            _alertOrganizationRepository = new CustomEntityRepository<AlertOrganizationEntity>(context);
            _alertOperationalStatusRepository = new CustomEntityRepository<AlertOperationalStatusEntity>(context);
            _alertGlobalCategoryRepository = new CustomEntityRepository<AlertGlobalCategoryEntity>(context);
            _alertGlobalMessageRepository = new CustomEntityRepository<AlertGlobalMessageEntity>(context);
            _alertServicePointGroupRepository = new CustomEntityRepository<AlertServicePointGroupEntity>(context);
            _alertServicePointRepository = new CustomEntityRepository<AlertServicePointEntity>(context);
            _alertContactTypesRepository = new CustomEntityRepository<AlertContactTypesEntity>(context);
            _alertUserRepository = new CustomEntityRepository<AlertUserEntity>(context);
            _alertUserRoleRepository = new CustomEntityRepository<AlertUserRoleEntity>(context);
            _alertUserGroupRepository = new CustomEntityRepository<AlertUserGroupEntity>(context);
            _alertMessageSeverityRepository = new CustomEntityRepository<AlertMessageSeverityEntity>(context);
            _alertNotificationRepository = new CustomEntityRepository<AlertNotificationEntity>(context);
            _notificationAlertTemplateRepository = new CustomEntityRepository<NotificationAlertTemplateEntity>(context);
            
            _alertReminderRepository = new CustomEntityRepository<AlertReminderEntity>(context);
            _alertReminderContactTypesRepository = new CustomEntityRepository<ReminderContactTypesEntity>(context);
            _alertReminderUserRepository = new CustomEntityRepository<ReminderUserEntity>(context);
            _alertReminderUserRoleRepository = new CustomEntityRepository<ReminderUserRoleEntity>(context);
            _alertReminderUserGroupRepository = new CustomEntityRepository<ReminderUserGroupEntity>(context);
            _alertReminderTemplateRepository = new CustomEntityRepository<ReminderAlertTemplateEntity>(context);
            _reminderAlertRepository = new CustomEntityRepository<ReminderAlertEntity>(context);
            _reminderQueueRepository = new CustomEntityRepository<ReminderQueueEntity>(context);

            _alertTemplateRepository = new CustomEntityRepository<AlertTemplateEntity>(context);
            _organizationRepository = new GenericRepository<OrganizationEntity>(cfContext);
            _servicePointGroupRepository = new GenericRepository<ServicePointGroupEntity>(cfContext);
            _servicePointRepository = new GenericRepository<ServicePointEntity>(cfContext);
            _contactTypeRepository = new GenericRepository<ContactTypeEntity>(cfContext);
            _userRepository = new GenericRepository<UserEntity>(cfContext);
            _roleRepository = new GenericRepository<RoleEntity>(cfContext);
            _userGroupRepository = new GenericRepository<UserGroupEntity>(cfContext);

            _alertsViewRepository = new CustomRepository<AlertsView>(context);


            ((CustomEntityRepository<AlertEntity>)_alertRepository).AfterSave = (logs) =>
            {
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
            };

            _mapper = mapper;
            _logger = logger;
        }


        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>Paged Result of Organization Model</returns>
        public PagedResult<AlertBaseModel> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get Contacts Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<AlertBaseModel> result = null;
            try
            {

                var model = FilterDataExist.FilterDataExistOrNot(queryStringParams.FilterData);
                List<long> alertIds = new();
                QueryResult<AlertsView> queryResult = new();
                if (model != null)
                {
                    alertIds = _alertOrganizationRepository.Query(x => model.Ids.Contains(x.OrganizationId))
                                                                 .Select(x => x.AlertId).ToList();


                    alertIds = alertIds.Distinct().ToList();

                    queryResult = _alertsViewRepository.GetPaginatedByQuery(_alertsViewRepository.Query(x => alertIds.Contains(x.Id)),
                                                    queryStringParams.FilterExpression,
                                                    queryStringParams.OrderBy,
                                                    queryStringParams.PageSize,
                                                    queryStringParams.PageNumber);
                }
                else
                {
                    queryResult = _alertsViewRepository.Get(queryStringParams.FilterExpression,
                                                            queryStringParams.OrderBy,
                                                            queryStringParams.PageSize,
                                                            queryStringParams.PageNumber);

                    alertIds = queryResult.List.Select(x => x.Id).ToList();
                }

                int total = queryResult.Count;
                IEnumerable<AlertsView> list = queryResult.List;



                //Organizations
                var alerts = _alertRepository.Query(x => alertIds.Contains(x.Id)).Include(x => x.AlertOrganizations).ToList();
                var ogranizationIds = alerts.Select(x => x.AlertOrganizations.Select(y => y.OrganizationId).ToList()).SelectMany(x => x).Distinct().ToList();
                var organizations = _organizationRepository.Query(x => ogranizationIds.Contains(x.Id)).ToList();

                result = new PagedResult<AlertBaseModel>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x =>
                         {
                             var model = _mapper.Map<AlertBaseModel>(x);

                             var orgIds = alerts.Where(y => y.Id == x.Id).Select(z => z.AlertOrganizations.Select(y => y.OrganizationId).ToList()).SelectMany(x => x).Distinct().ToList();
                             model.Organizations = _mapper.Map<List<IdNameModelBase>>(organizations
                                                                            .Where(y => orgIds.Contains(y.Id))
                                                                            .ToList());

                             model.SendNotification = x.SendNotification;

                             var reminderActive = x.EnableReminder;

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

        public AlertModel GetById(int id)
        {
            AlertModel result = null;
            try
            {
                var queryResult = _alertRepository.Query(x => x.Id == id).AsSplitQuery()
                                                  .Include(x => x.AlertNotification)
                                                    .ThenInclude(x => x.NotificationAlertTemplate)
                                                        .ThenInclude(x => x.AlertTemplate)
                                                            .ThenInclude(x => x.CommunicationChannelEmail)
                                                  .Include(x => x.AlertNotification)
                                                    .ThenInclude(x => x.NotificationAlertTemplate)
                                                        .ThenInclude(x => x.AlertTemplate)
                                                            .ThenInclude(x => x.CommunicationChannelSMS)
                                                  .Include(x => x.AlertNotification)
                                                    .ThenInclude(x => x.NotificationAlertTemplate)
                                                        .ThenInclude(x => x.AlertTemplate)
                                                            .ThenInclude(x => x.CommunicationChannelVIBER)
                                                  .Include(x => x.AlertOrganizations)
                                                  .Include(x => x.AlertOperationalStatus)
                                                  .Include(x => x.AlertMessageSeverity)
                                                  .Include(x => x.AlertGlobalCategory)
                                                    .ThenInclude(x => x.GlobalCategory)
                                                  .Include(x => x.AlertGlobalMessage)
                                                    .ThenInclude(x => x.GlobalMessage)
                                                  .Include(x => x.AlertServicePointGroup)
                                                  .Include(x => x.AlertServicePoint)
                                                  .Include(x => x.AlertContactTypes)
                                                  .Include(x => x.AlertUser)
                                                  .Include(x => x.AlertUserRole)
                                                  .Include(x => x.AlertUserGroup)
                                                  .Include(x => x.ReminderAlert)
                                                    .ThenInclude(x => x.AlertReminder)
                                                  .FirstOrDefault();

                if (queryResult == null) return null;

                //Organizations
                var ogranizationIds = queryResult.AlertOrganizations.Select(y => y.OrganizationId).Distinct().ToList();
                var organizations = _organizationRepository.Query(x => ogranizationIds.Contains(x.Id)).ToList();

                //Service Point Groups
                var servicePointGroupIds = queryResult.AlertServicePointGroup.Select(y => y.ServicePointGroupId).Distinct().ToList();
                var servicePointGroups = _servicePointGroupRepository.Query(x => servicePointGroupIds.Contains(x.Id)).ToList();

                //Service Points
                var servicePointIds = queryResult.AlertServicePoint.Select(y => y.ServicePointId).Distinct().ToList();
                var servicePoints = _servicePointRepository.Query(x => servicePointIds.Contains(x.Id)).ToList();

                //ContactTypes
                var ContactTypesIds = queryResult.AlertContactTypes.Select(y => y.ContactTypesId).Distinct().ToList();
                var ContactTypes = _contactTypeRepository.Query(x => ContactTypesIds.Contains(x.Id)).ToList();

                //Users
                var UserIds = queryResult.AlertUser.Select(y => y.UserId).ToList().Distinct().ToList();
                var Users = _userRepository.Query(x => UserIds.Contains(x.Id)).ToList();

                //UserRoles
                var UserRoleIds = queryResult.AlertUserRole.Select(y => y.UserRoleId).Distinct().ToList();
                var UserRoles = _roleRepository.Query(x => UserRoleIds.Contains(x.Id)).ToList();

                //UserGroups
                var UserGroupIds = queryResult.AlertUserGroup.Select(y => y.UserGroupId).Distinct().ToList();
                var UserGroups = _userGroupRepository.Query(x => UserGroupIds.Contains(x.Id)).ToList();

                result  = _mapper.Map<AlertModel>(queryResult);

                result.Organizations = _mapper.Map<List<IdNameModelBase>>(organizations);

                //Opperational Status
                result.OpperationalStatusIds = queryResult.AlertOperationalStatus.Select(y => y.OperationalStatusId).ToList();

                //Severity
                result.SeverityIds = queryResult.AlertMessageSeverity.Select(y => y.SeverityId).ToList();

                //Global Categories
                result.GlobalCategories = _mapper.Map<List<GlobalCategoryModel>>(queryResult.AlertGlobalCategory.Select(y => y.GlobalCategory).ToList());

                //Global Messages
                result.GlobalMessages = _mapper.Map<List<GlobalMessagesModel>>(queryResult.AlertGlobalMessage.Select(y => y.GlobalMessage).ToList());

                //Service Point Groups
                result.ServicePointGroups = _mapper.Map<List<ServicePointGroupModel>>(servicePointGroups);

                //Service Points
                result.ServicePoints = _mapper.Map<List<ServicePointModel>>(servicePoints);
                //Contact Types
                result.ContactTypesIds = queryResult.AlertContactTypes.Select(z => z.ContactTypesId).ToList();

                //Users
                result.Users = _mapper.Map<List<UserReadModel>>(Users);

                //User Roles
                result.UserRoles = _mapper.Map<List<RoleModel>>(UserRoles);

                //User Groups
                result.UserGroups = _mapper.Map<List<IdNameModelBase>>(UserGroups);

                //Notification
                result.Notification = _mapper.Map<AlertNotificationModel>(queryResult.AlertNotification);

                //add organization to notification templates
                var templateOrganizationIds = queryResult.AlertNotification.NotificationAlertTemplate.Select(y => y.AlertTemplate.OrganizationId).ToList();
                var templateOrganizations = _organizationRepository.Query(x => templateOrganizationIds.Contains(x.Id)).ToList();

                result.Notification.NotificationAlertTemplate.ForEach(x => 
                {
                    x.AlertTemplate.Organization = _mapper.Map<IdNameModelBase>(templateOrganizations.Where(y => y.Id == x.AlertTemplate.OrganizationId).FirstOrDefault());
                });

                //Reminder
                result.Reminders = _mapper.Map<List<AlertReminderUpdateModel>>(queryResult.ReminderAlert.Select(y => y.AlertReminder).Where(z => z.IsActive == true));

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
        /// Create Contact
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<AlertUpdateModel> Create(AlertAddModel model)
        {
            var entity = _mapper.Map<AlertEntity>(model);
            var returnModel = _mapper.Map<AlertUpdateModel>(model);
            //Code must be unique
            var duplicateCodeExist = _alertRepository.Query(x => x.Code.Equals(model.Code)).FirstOrDefault();

            if (duplicateCodeExist != null) return null;

            using (var trans = _alertRepository.GetTransaction())
            {
                try
                {
                    _alertRepository.Insert(entity);
                    _alertRepository.SaveChanges(UserName);

                    returnModel.Id = entity.Id;

                    //Add Organizations
                    AddOrganizations(entity.Id, model.OrganizationIds);

                    //Add OpperationalStatuses
                    AddOpperationalStatuses(entity.Id, model.OpperationalStatusIds);

                    //Add Severity
                    AddSeverities(entity.Id, model.SeverityIds);

                    //Add Global Categories
                    AddGlobalCategories(entity.Id, model.GlobalCategoryIds);

                    //Add Global Messages
                    AddGlobalMessages(entity.Id, model.GlobalMessageIds);

                    //Add ServicePointGroups
                    AddServicePointGroups(entity.Id, model.ServicePointGroupIds);

                    //Add ServicePoints
                    AddServicePoints(entity.Id, model.ServicePointIds);

                    //Add ContactTypes
                    AddContactTypes(entity.Id, model.ContactTypesIds);

                    //Add Users
                    AddUsers(entity.Id, model.UserIds);

                    //Add UserRoles
                    AddUserRoles(entity.Id, model.UserRolesIds);

                    //Add UserGroups
                    AddUserGroups(entity.Id, model.UserGroupIds);

                    //Add Notification
                    var notificationEntity = _mapper.Map<AlertNotificationEntity>(model.Notification);

                    _alertNotificationRepository.Insert(notificationEntity);
                    _alertNotificationRepository.SaveChanges(UserName);

                    entity.AlertNotificationId = notificationEntity.Id;

                    _alertRepository.Update(entity);
                    _alertRepository.SaveChanges(UserName);

                    //Add Alert template of Notification
                    AddNotificationAlertTemplate(notificationEntity.Id, model.Notification.NotificationAlertTemplate);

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

        public async Task<AlertUpdateModel> Update(AlertUpdateModel model)
        {
            var entity = _mapper.Map<AlertEntity>(model);

            //SP Should be unique
            var duplicateCodeExist = _alertRepository.GetFirstOrDefault(x => x.Code.Equals(model.Code) && x.Id != model.Id);

            if (duplicateCodeExist != null) return null;


            using (var trans = _alertRepository.GetTransaction())
            {
                try
                {
                    //Add Organizations
                    AddOrganizations(entity.Id, model.OrganizationIds);

                    //Add OpperationalStatuses
                    AddOpperationalStatuses(entity.Id, model.OpperationalStatusIds);

                    //Add Severity
                    AddSeverities(entity.Id, model.SeverityIds);

                    //Add Global Categories
                    AddGlobalCategories(entity.Id, model.GlobalCategoryIds);

                    //Add Global Messages
                    AddGlobalMessages(entity.Id, model.GlobalMessageIds);

                    //Add ServicePointGroups
                    AddServicePointGroups(entity.Id, model.ServicePointGroupIds);

                    //Add ServicePoints
                    AddServicePoints(entity.Id, model.ServicePointIds);

                    //Add ContactTypes
                    AddContactTypes(entity.Id, model.ContactTypesIds);

                    //Add Users
                    AddUsers(entity.Id, model.UserIds);

                    //Add UserRoles
                    AddUserRoles(entity.Id, model.UserRolesIds);

                    //Add UserGroups
                    AddUserGroups(entity.Id, model.UserGroupIds);

                    //Add Notification
                    var notificationEntity = _mapper.Map<AlertNotificationEntity>(model.Notification);

                    _alertNotificationRepository.Update(notificationEntity);
                    _alertNotificationRepository.SaveChanges(UserName);

                    entity.AlertNotificationId = notificationEntity.Id;

                    _alertRepository.Update(entity);
                    _alertRepository.SaveChanges(UserName);

                    //Add Alert template of Notification
                    AddNotificationAlertTemplate(notificationEntity.Id, model.Notification.NotificationAlertTemplate);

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
            return model;
        }

        public AlertReminderModel GetReminderById(int id)
        {
            AlertReminderModel result = null;
            try
            {
                var queryResult = _alertReminderRepository.Query(x => x.Id == id).AsSplitQuery()
                                                           .Include(x => x.ReminderContactTypes)
                                                           .Include(x => x.ReminderUser)
                                                           .Include(x => x.ReminderUserRole)
                                                           .Include(x => x.ReminderUserGroup)
                                                           .Include(x => x.ReminderAlertTemplate)
                                                                .ThenInclude(x => x.AlertTemplate)
                                                                    .ThenInclude(x => x.CommunicationChannelEmail)
                                                           .Include(x => x.ReminderAlertTemplate)
                                                                .ThenInclude(x => x.AlertTemplate)
                                                                    .ThenInclude(x => x.CommunicationChannelSMS)
                                                           .Include(x => x.ReminderAlertTemplate)
                                                                .ThenInclude(x => x.AlertTemplate)
                                                                    .ThenInclude(x => x.CommunicationChannelVIBER)
                                                           .FirstOrDefault();
                if (queryResult == null) return null;

                //Users
                var UserIds = queryResult.ReminderUser.Select(y => y.UserId).ToList().Distinct().ToList();
                var Users = _userRepository.Query(x => UserIds.Contains(x.Id)).ToList();

                //UserRoles
                var UserRoleIds = queryResult.ReminderUserRole.Select(y => y.UserRoleId).Distinct().ToList();
                var UserRoles = _roleRepository.Query(x => UserRoleIds.Contains(x.Id)).ToList();

                //UserGroups
                var UserGroupIds = queryResult.ReminderUserGroup.Select(y => y.UserGroupId).Distinct().ToList();
                var UserGroups = _userGroupRepository.Query(x => UserGroupIds.Contains(x.Id)).ToList();


                result = _mapper.Map<AlertReminderModel>(queryResult);

                //Contact Types
                result.ContactTypesIds = queryResult.ReminderContactTypes.Select(y => y.ContactTypesId).Distinct().ToList();

                //Users
                result.Users = _mapper.Map<List<UserReadModel>>(Users);

                //User Roles
                result.UserRoles = _mapper.Map<List<RoleModel>>(UserRoles);

                //User Groups
                result.UserGroups = _mapper.Map<List<IdNameModelBase>>(UserGroups);

                //Templates
                result.ReminderAlertTemplate = _mapper.Map<List<AlertTemplateRelationalBaseModel>>(queryResult.ReminderAlertTemplate);

                //add organization to notification templates
                var templateOrganizationIds = queryResult.ReminderAlertTemplate.Select(y => y.AlertTemplate.OrganizationId).ToList();
                var templateOrganizations = _organizationRepository.Query(x => templateOrganizationIds.Contains(x.Id)).ToList();

                result.ReminderAlertTemplate.ForEach(x =>
                {
                    x.AlertTemplate.Organization = _mapper.Map<IdNameModelBase>(templateOrganizations.Where(y => y.Id == x.AlertTemplate.OrganizationId).FirstOrDefault());
                });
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
        /// Create Contact
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<AlertReminderUpdateModel> CreateReminder(AlertReminderAddModel model)
        {
            var entity = _mapper.Map<AlertReminderEntity>(model);
            var returnModel = _mapper.Map<AlertReminderUpdateModel>(model);
            using (var trans = _alertReminderRepository.GetTransaction())
            {
                try
                {
                    _alertReminderRepository.Insert(entity);
                    _alertReminderRepository.SaveChanges(UserName);

                    returnModel.Id = entity.Id;

                    //Associate Reminder with Alert
                    _reminderAlertRepository.Insert(new ReminderAlertEntity
                    {
                         AlertId = model.AlertId,
                        AlertReminderId = entity.Id
                    });
                    _reminderAlertRepository.SaveChanges(UserName);

                    //Add ContactTypes
                    AddReminderContactTypes(entity.Id, model.ContactTypesIds);

                    //Add Users
                    AddReminderUsers(entity.Id, model.UserIds);

                    //Add UserRoles
                    AddReminderUserRoles(entity.Id, model.UserRolesIds);

                    //Add UserGroups
                    AddReminderUserGroups(entity.Id, model.UserGroupIds);

                    //Add Alert template of Reminder
                    AddReminderAlertTemplate(entity.Id, model.ReminderAlertTemplate);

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
        /// Create Contact
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<AlertReminderUpdateModel> UpdateReminder(AlertReminderUpdateModel model)
        {
            var entity = _mapper.Map<AlertReminderEntity>(model);
            var beforeUpdate = _alertReminderRepository.Query(x => x.Id == model.Id).AsNoTracking().FirstOrDefault();

            using (var trans = _alertReminderRepository.GetTransaction())
            {
                try
                {
                    _alertReminderRepository.Update(entity);
                    _alertReminderRepository.SaveChanges(UserName);

                    //Add ContactTypes
                    AddReminderContactTypes(entity.Id, model.ContactTypesIds);

                    //Add Users
                    AddReminderUsers(entity.Id, model.UserIds);

                    //Add UserRoles
                    AddReminderUserRoles(entity.Id, model.UserRolesIds);

                    //Add UserGroups
                    AddReminderUserGroups(entity.Id, model.UserGroupIds);

                    //Add Alert template of Reminder
                    AddReminderAlertTemplate(entity.Id, model.ReminderAlertTemplate);

                    // Commit transaction
                    await trans.CommitAsync();

                    //If Reminder's recurrent is disable then stop sending reminder recurrently.
                    if(!entity.EnableRecurrent)
                        RemoveNonRecurrentReminder(entity.Id);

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

            return model;
        }

        private void RemoveNonRecurrentReminder(long id)
        {
            var reminderQueue = _reminderQueueRepository.Query(x => x.AlertReminderId == id).ToList();
            if(reminderQueue.Count > 0 )
            {
                reminderQueue.ForEach(x =>
                {
                    x.RecurrentTime = null;
                    _reminderQueueRepository.Update(x);
                });
                _reminderQueueRepository.SaveChanges(UserName);
            }
        }

        /// <summary>
        /// DeleteById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string DeleteById(long id)
        {
            var entity = _alertRepository.Query(x => x.Id == id).FirstOrDefault();

            if (entity == null) return MsgKeys.ObjectNotExists;

            entity.IsActive = false;
            _alertRepository.SaveChanges(UserName);

            return MsgKeys.DeletedSuccessfully;
        }


        /// <summary>
        /// Endpoint to delete bulk of Global messages records. 
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Success message or Invalid inputs</returns>
        public async Task<CustomDeleteResponse> BulkDelete(CustomBulkDeleteModel model)
        {
            var query = _alertRepository.Query(x => model.Ids.Contains(x.Id));

            var list = (await query.ToListAsync());

            return MultiDelete(model.Ids.Length, list);
        }

        /// <summary>
        /// Delete multiple records given in the list.
        /// </summary>
        /// <param name="total"></param>
        /// <param name="list"></param>
        /// <returns>Number of records deleted and Ids of that record in Response body.</returns>
        private CustomDeleteResponse MultiDelete(int total, List<AlertEntity> list)
        {
            if (list.Count > 0)
            {
                list.ForEach(x => x.IsActive = false);

                _alertRepository.SaveChanges(UserName);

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
        public async Task<CustomDeleteResponse> DeleteAllAsync(QueryStringParams? queryStringParams)
        {
            var model = FilterDataExist.FilterDataExistOrNot(queryStringParams.FilterData);
            List<long> alertIds = new();
            QueryResult<AlertsView> queryResult = new();
            if (model != null)
            {
                alertIds = _alertOrganizationRepository.Query(x => model.Ids.Contains(x.OrganizationId))
                                                             .Select(x => x.AlertId).ToList();


                alertIds = alertIds.Distinct().ToList();

                queryResult = _alertsViewRepository.GetPaginatedByQuery(_alertsViewRepository.Query(x => alertIds.Contains(x.Id)),
                                                    queryStringParams.FilterExpression);
            }
            else
            {
                queryResult = _alertsViewRepository.Get(queryStringParams.FilterExpression,
                                                           queryStringParams.OrderBy,
                                                           queryStringParams.PageSize,
                                                           queryStringParams.PageNumber);

                alertIds = queryResult.List.Select(x => x.Id).ToList();
            }

            var query = _alertRepository.Query(x => alertIds.Contains(x.Id));

            var list = (await query.ToListAsync());

            return MultiDelete(list.Count, list);
        }

        /// <summary>
        /// DeleteById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string DeleteReminderById(long id)
        {
            var entity = _alertReminderRepository.Query(x => x.Id == id).FirstOrDefault();

            if (entity == null) return MsgKeys.ObjectNotExists;

            entity.IsActive = false;
            _alertReminderRepository.SaveChanges(UserName);

            return MsgKeys.DeletedSuccessfully;
        }

        /// <summary>
        /// Endpoint to delete bulk of Global messages records. 
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Success message or Invalid inputs</returns>
        public async Task<CustomDeleteResponse> BulkDeleteReminder(CustomBulkDeleteModel model)
        {
            var query = _alertReminderRepository.Query(x => model.Ids.Contains(x.Id));

            var list = (await query.ToListAsync());

            return MultiDeleteReminder(model.Ids.Length, list);
        }

        /// <summary>
        /// Delete multiple records given in the list.
        /// </summary>
        /// <param name="total"></param>
        /// <param name="list"></param>
        /// <returns>Number of records deleted and Ids of that record in Response body.</returns>
        private CustomDeleteResponse MultiDeleteReminder(int total, List<AlertReminderEntity> list)
        {
            if (list.Count > 0)
            {
                list.ForEach(x => x.IsActive = false);

                _alertReminderRepository.SaveChanges(UserName);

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
        public CustomDeleteResponse DeleteAllReminder(string filterExpression)
        {
            var result = _alertReminderRepository.Get(_alertReminderRepository.Query(),
                                                        filterExpression);

            return MultiDeleteReminder(result.Count, result.List);
        }

        /// <summary>
        /// GetAllEmailTemplateByOrganizationIds
        /// </summary>
        /// <returns></returns>
        public List<AlertTemplateModel> GetAllEmailTemplateByOrganizationIds(CustomBulkDeleteModel organizationIds)
        {
            var result = _alertTemplateRepository.Query(x => x.IsActive == true 
                                                        && x.CommunicationChannelId == 1 
                                                        && organizationIds.Ids.Contains((int)x.OrganizationId))
                                                  .Include(x => x.CommunicationChannelEmail).ToList();


            result.Add(_alertTemplateRepository.Query(x => x.IsActive == true
                                                        && x.CommunicationChannelId == 1 && x.IsDefaultTemplate)
                                                  .Include(x => x.CommunicationChannelEmail).FirstOrDefault());

            result = result.Distinct().ToList();

            var ogranizationIds = result.Select(x => x.OrganizationId).ToList();
            var organizations = _organizationRepository.Query(x => ogranizationIds.Contains(x.Id)).ToList();

            var temp = result.Select(x =>
            {
                var model = _mapper.Map<AlertTemplateModel>(x);

                model.Organization = _mapper.Map<IdNameModelBase>(organizations
                                                               .Where(y => y.Id == x.OrganizationId)
                                                               .FirstOrDefault());
                return model;
            }).ToList();

            return temp;
        }

        /// <summary>
        /// GetAllEmailTemplateByOrganizationIds
        /// </summary>
        /// <returns></returns>
        public List<AlertTemplateModel> GetAllSMSTemplateByOrganizationIds(CustomBulkDeleteModel organizationIds)
        {
            var result = _alertTemplateRepository.Query(x => x.IsActive == true 
                                                        && x.CommunicationChannelId == 2 
                                                        && organizationIds.Ids.Contains((int)x.OrganizationId))
                                                  .Include(x => x.CommunicationChannelSMS).ToList();


            result.Add(_alertTemplateRepository.Query(x => x.IsActive == true
                                                        && x.CommunicationChannelId == 2 && x.IsDefaultTemplate)
                                                  .Include(x => x.CommunicationChannelSMS).FirstOrDefault());

            result = result.Distinct().ToList();


            var ogranizationIds = result.Select(x => x.OrganizationId).ToList();
            var organizations = _organizationRepository.Query(x => ogranizationIds.Contains(x.Id)).ToList();


            var temp = result.Select(x =>
            {
                var model = _mapper.Map<AlertTemplateModel>(x);

                model.Organization = _mapper.Map<IdNameModelBase>(organizations
                                                               .Where(y => y.Id == x.OrganizationId)
                                                               .FirstOrDefault());
                return model;
            }).ToList();

            return temp;
        }

        /// <summary>
        /// GetAllEmailTemplateByOrganizationIds
        /// </summary>
        /// <returns></returns>
        public List<AlertTemplateModel> GetAllViberTemplateByOrganizationIds(CustomBulkDeleteModel organizationIds)
        {
            var result = _alertTemplateRepository.Query(x => x.IsActive == true
                                                            && x.CommunicationChannelId == 3 
                                                            && organizationIds.Ids.Contains((int)x.OrganizationId))
                                                  .Include(x => x.CommunicationChannelVIBER).ToList();


            result.Add(_alertTemplateRepository.Query(x => x.IsActive == true
                                                            && x.CommunicationChannelId == 3 && x.IsDefaultTemplate)
                                                  .Include(x => x.CommunicationChannelVIBER).FirstOrDefault());
            result = result.Distinct().ToList();

            var ogranizationIds = result.Select(x => x.OrganizationId).ToList();
            var organizations = _organizationRepository.Query(x => ogranizationIds.Contains(x.Id)).ToList();


            var temp = result.Select(x =>
            {
                var model = _mapper.Map<AlertTemplateModel>(x);

                model.Organization = _mapper.Map<IdNameModelBase>(organizations
                                                               .Where(y => y.Id == x.OrganizationId)
                                                               .FirstOrDefault());
                return model;
            }).ToList();

            return temp;
        }

        /// <summary>
        /// GetAllEmailTemplateByOrganizationIds
        /// </summary>
        /// <returns></returns>
        public List<AlertTemplateModel> GetAllTemplatesByOrganizationIds(CustomBulkDeleteModel organizationIds)
        {
            var result = _alertTemplateRepository.Query(x => x.IsActive == true
                                                            && organizationIds.Ids.Contains((int)x.OrganizationId))
                                                .Include(x => x.CommunicationChannelEmail)
                                                .Include(x => x.CommunicationChannelSMS)
                                                .Include(x => x.CommunicationChannelVIBER).ToList();


            result.AddRange(_alertTemplateRepository.Query(x => x.IsActive == true && x.IsDefaultTemplate)
                                                    .Include(x => x.CommunicationChannelEmail)
                                                    .Include(x => x.CommunicationChannelSMS)
                                                    .Include(x => x.CommunicationChannelVIBER).ToList());
            result = result.Distinct().ToList();

            var ogranizationIds = result.Select(x => x.OrganizationId).ToList();
            var organizations = _organizationRepository.Query(x => ogranizationIds.Contains(x.Id)).ToList();


            var temp = result.Select(x =>
            {
                var model = _mapper.Map<AlertTemplateModel>(x);

                model.Organization = _mapper.Map<IdNameModelBase>(organizations
                                                               .Where(y => y.Id == x.OrganizationId)
                                                               .FirstOrDefault());
                return model;
            }).ToList();

            return temp;
        }

        public void AddOrganizations(long alertId, List<long> OrganizationIds)
        {
            _alertOrganizationRepository.Delete(x => x.AlertId == alertId);

            if (OrganizationIds != null)
            {
                foreach (var item in OrganizationIds.Distinct().OrderBy(x => x))
                {

                    _alertOrganizationRepository.Insert(new AlertOrganizationEntity
                    {
                        AlertId = alertId,
                        OrganizationId = item
                    });
                }
            }

            _alertOrganizationRepository.SaveChanges(UserName);
        }

        public void AddOpperationalStatuses(long alertId, List<long> OpperationalStatusIds)
        {
            _alertOperationalStatusRepository.Delete(x => x.AlertId == alertId);

            if (OpperationalStatusIds != null)
            {
                foreach (var item in OpperationalStatusIds.Distinct().OrderBy(x => x))
                {

                    _alertOperationalStatusRepository.Insert(new AlertOperationalStatusEntity
                    {
                        AlertId = alertId,
                        OperationalStatusId = item
                    });
                }
            }

            _alertOperationalStatusRepository.SaveChanges(UserName);
        }

        public void AddSeverities(long alertId, List<long> SeverityIds)
        {
            _alertMessageSeverityRepository.Delete(x => x.AlertId == alertId);

            if (SeverityIds != null)
            {
                foreach (var item in SeverityIds.Distinct().OrderBy(x => x))
                {

                    _alertMessageSeverityRepository.Insert(new AlertMessageSeverityEntity
                    {
                        AlertId = alertId,
                        SeverityId = item
                    });
                }
            }

            _alertMessageSeverityRepository.SaveChanges(UserName);
        }

        public void AddGlobalCategories(long alertId, List<long> GlobalCategoryIds)
        {
            _alertGlobalCategoryRepository.Delete(x => x.AlertId == alertId);

            if (GlobalCategoryIds != null)
            {
                foreach (var item in GlobalCategoryIds.Distinct().OrderBy(x => x))
                {

                    _alertGlobalCategoryRepository.Insert(new AlertGlobalCategoryEntity
                    {
                        AlertId = alertId,
                        GlobalCategoryId = item
                    });
                }
            }

            _alertGlobalCategoryRepository.SaveChanges(UserName);
        }

        public void AddGlobalMessages(long alertId, List<long> GlobalMessageIds)
        {
            _alertGlobalMessageRepository.Delete(x => x.AlertId == alertId);

            if (GlobalMessageIds != null)
            {
                foreach (var item in GlobalMessageIds.Distinct().OrderBy(x => x))
                {

                    _alertGlobalMessageRepository.Insert(new AlertGlobalMessageEntity
                    {
                        AlertId = alertId,
                        GlobalMessageId = item
                    });
                }
            }

            _alertGlobalMessageRepository.SaveChanges(UserName);
        }

        public void AddServicePointGroups(long alertId, List<long> ServicePointGroupIds)
        {
            _alertServicePointGroupRepository.Delete(x => x.AlertId == alertId);

            if (ServicePointGroupIds != null)
            {
                foreach (var item in ServicePointGroupIds.Distinct().OrderBy(x => x))
                {

                    _alertServicePointGroupRepository.Insert(new AlertServicePointGroupEntity
                    {
                        AlertId = alertId,
                        ServicePointGroupId = item
                    });
                }
            }

            _alertServicePointGroupRepository.SaveChanges(UserName);
        }

        public void AddServicePoints(long alertId, List<long> ServicePointIds)
        {
            _alertServicePointRepository.Delete(x => x.AlertId == alertId);

            if (ServicePointIds != null)
            {
                foreach (var item in ServicePointIds.Distinct().OrderBy(x => x))
                {

                    _alertServicePointRepository.Insert(new AlertServicePointEntity
                    {
                        AlertId = alertId,
                        ServicePointId = item
                    });
                }
            }

            _alertServicePointRepository.SaveChanges(UserName);
        }

        public void AddContactTypes(long alertId, List<long> ContactTypesIds)
        {
            _alertContactTypesRepository.Delete(x => x.AlertId == alertId);

            if (ContactTypesIds != null)
            {
                foreach (var item in ContactTypesIds.Distinct().OrderBy(x => x))
                {

                    _alertContactTypesRepository.Insert(new AlertContactTypesEntity
                    {
                        AlertId = alertId,
                        ContactTypesId = item
                    });
                }
            }

            _alertContactTypesRepository.SaveChanges(UserName);
        }

        public void AddUsers(long alertId, List<long> UserIds)
        {
            _alertUserRepository.Delete(x => x.AlertId == alertId);

            if (UserIds != null)
            {
                foreach (var item in UserIds.Distinct().OrderBy(x => x))
                {

                    _alertUserRepository.Insert(new AlertUserEntity
                    {
                        AlertId = alertId,
                        UserId = item
                    });
                }
            }

            _alertUserRepository.SaveChanges(UserName);
        }

        public void AddUserRoles(long alertId, List<long> UserRoleIds)
        {
            _alertUserRoleRepository.Delete(x => x.AlertId == alertId);

            if (UserRoleIds != null)
            {
                foreach (var item in UserRoleIds.Distinct().OrderBy(x => x))
                {

                    _alertUserRoleRepository.Insert(new AlertUserRoleEntity
                    {
                        AlertId = alertId,
                        UserRoleId = item
                    });
                }
            }

            _alertUserRoleRepository.SaveChanges(UserName);
        }

        public void AddUserGroups(long alertId, List<long> UserGroupIds)
        {
            _alertUserGroupRepository.Delete(x => x.AlertId == alertId);

            if (UserGroupIds != null)
            {
                foreach (var item in UserGroupIds.Distinct().OrderBy(x => x))
                {

                    _alertUserGroupRepository.Insert(new AlertUserGroupEntity
                    {
                        AlertId = alertId,
                        UserGroupId = item
                    });
                }
            }

            _alertUserGroupRepository.SaveChanges(UserName);
        }

        public void AddNotificationAlertTemplate(long alertNotificationId, List<AlertTemplateRelationalModel> NotificationTemplates)
        {
            _notificationAlertTemplateRepository.Delete(x => x.AlertNotificationId == alertNotificationId);

            if (NotificationTemplates != null)
            {
                foreach (var item in NotificationTemplates)
                {
                    var entity = _mapper.Map<NotificationAlertTemplateEntity>(item);
                    entity.AlertNotificationId = alertNotificationId;
                    _notificationAlertTemplateRepository.Insert(entity);
                }
            }

            _notificationAlertTemplateRepository.SaveChanges(UserName);
        }


        public void AddReminderContactTypes(long alertReminderId, List<long> ContactTypesIds)
        {
            _alertReminderContactTypesRepository.Delete(x => x.AlertReminderId == alertReminderId);

            if (ContactTypesIds != null)
            {
                foreach (var item in ContactTypesIds.Distinct().OrderBy(x => x))
                {

                    _alertReminderContactTypesRepository.Insert(new ReminderContactTypesEntity
                    {
                        AlertReminderId = alertReminderId,
                        ContactTypesId = item
                    });
                }
            }

            _alertReminderContactTypesRepository.SaveChanges(UserName);
        }


        public void AddReminderUsers(long alertReminderId, List<long> UserIds)
        {
            _alertReminderUserRepository.Delete(x => x.AlertReminderId == alertReminderId);

            if (UserIds != null)
            {
                foreach (var item in UserIds.Distinct().OrderBy(x => x))
                {

                    _alertReminderUserRepository.Insert(new ReminderUserEntity
                    {
                        AlertReminderId = alertReminderId,
                        UserId = item
                    });
                }
            }

            _alertReminderUserRepository.SaveChanges(UserName);
        }

        public void AddReminderUserRoles(long alertReminderId, List<long> UserRoleIds)
        {
            _alertReminderUserRoleRepository.Delete(x => x.AlertReminderId == alertReminderId);

            if (UserRoleIds != null)
            {
                foreach (var item in UserRoleIds.Distinct().OrderBy(x => x))
                {

                    _alertReminderUserRoleRepository.Insert(new ReminderUserRoleEntity
                    {
                        AlertReminderId = alertReminderId,
                        UserRoleId = item
                    });
                }
            }

            _alertReminderUserRoleRepository.SaveChanges(UserName);
        }

        public void AddReminderUserGroups(long alertReminderId, List<long> UserGroupIds)
        {
            _alertReminderUserGroupRepository.Delete(x => x.AlertReminderId == alertReminderId);

            if (UserGroupIds != null)
            {
                foreach (var item in UserGroupIds.Distinct().OrderBy(x => x))
                {

                    _alertReminderUserGroupRepository.Insert(new ReminderUserGroupEntity
                    {
                        AlertReminderId = alertReminderId,
                        UserGroupId = item
                    });
                }
            }

            _alertReminderUserGroupRepository.SaveChanges(UserName);
        }

        public void AddReminderAlertTemplate(long alertReminderId, List<AlertTemplateRelationalBaseModel> ReminderTemplates)
        {
            _alertReminderTemplateRepository.Delete(x => x.AlertReminderId == alertReminderId);

            if (ReminderTemplates != null)
            {
                foreach (var item in ReminderTemplates)
                {
                    var entity = _mapper.Map<ReminderAlertTemplateEntity>(item);
                    entity.AlertReminderId = alertReminderId;
                    _alertReminderTemplateRepository.Insert(entity);
                }
            }

            _alertReminderTemplateRepository.SaveChanges(UserName);
        }

    }
}
