using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.Domain.Core.Repository.Impl;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Services.Helpers;
using CF.Shared.Services.Location;
using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CF.TotalCare.Api.Services.AlertCommunication.Impl
{
    public class AlertCommunicationService: BaseService, IAlertCommunicationService
    {
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly ICustomEntityRepository<AlertEntity> _alertRepository;
        private readonly ICustomEntityRepository<AlertServicePointGroupEntity> _alertServicePointGroupRepository;
        private readonly ICustomEntityRepository<AlertServicePointEntity> _alertServicePointRepository;
        private readonly ICustomEntityRepository<AlertGlobalCategoryEntity> _alertGlobalCategoryRepository;
        private readonly ICustomEntityRepository<AlertGlobalMessageEntity> _alertGlobalMessageRepository;
        protected readonly IRepository<ServicePointGroupSPEntity> _cfServicePointGroupSPRepository;
        protected readonly IRepository<ServicePointEntity> _servicePointrepository;
        private readonly ICustomEntityRepository<AlertOperationalStatusEntity> _alertOperationalStatusRepository;
        private readonly ICustomEntityRepository<GlobalMessageEntity> _globalMessageRepository;
        private readonly ICustomEntityRepository<NotificationQueueEntity> _notificationQueueRepository;
        private readonly ICustomEntityRepository<AlertMessagesEntity> _alertMessagesRepository;
        private readonly ICustomEntityRepository<NotificationMessagesEntity> _notificationMessagesRepository;
        private readonly IRepository<ContactContactTypeEntity> _contactContactTypeRepository;
        private readonly IRepository<UserEntity> _userRepository;
        private readonly IRepository<UserRoleEntity> _userRoleRepository;
        private readonly IRepository<UserGroupUserEntity> _userGroupUserRepository;
        private readonly ICustomEntityRepository<ReminderQueueEntity> _reminderQueueRepository;
        private readonly ICustomEntityRepository<ReminderMessagesEntity> _reminderMessagesRepository;
        private readonly ICustomEntityRepository<TotalCareServicePointEntity> _tcServicePointsRepository;
        private readonly ICustomRepository<OperationalStatusEntity> _operationalStatusRepository;
        protected readonly ISharedLocationsService _locations;
        private readonly ICustomEntityRepository<IncommingMessageEntity> _IncommingMessageRepository;

        public AlertCommunicationService(IMapper mapper,
                                      IEventSender sender,
                                      CFDbContext cfContext,
                                      TotalCareContext context,
                                     ISharedLocationsService locations,
                                      ILogger<AlertCommunicationService> logger,
                                      IHttpContextAccessor httpContext) : base(httpContext)
        {
            _alertRepository = new CustomEntityRepository<AlertEntity>(context);
            _alertServicePointGroupRepository = new CustomEntityRepository<AlertServicePointGroupEntity>(context);
            _alertServicePointRepository = new CustomEntityRepository<AlertServicePointEntity>(context);
            _alertGlobalCategoryRepository = new CustomEntityRepository<AlertGlobalCategoryEntity>(context);
            _alertGlobalMessageRepository = new CustomEntityRepository<AlertGlobalMessageEntity>(context);
            _cfServicePointGroupSPRepository = new GenericRepository<ServicePointGroupSPEntity>(cfContext);
            _alertOperationalStatusRepository = new CustomEntityRepository<AlertOperationalStatusEntity>(context);
            _globalMessageRepository = new CustomEntityRepository<GlobalMessageEntity>(context);
            _notificationQueueRepository = new CustomEntityRepository<NotificationQueueEntity>(context);
            _servicePointrepository = new GenericRepository<ServicePointEntity>(cfContext);
            _alertMessagesRepository = new CustomEntityRepository<AlertMessagesEntity>(context);
            _notificationMessagesRepository = new CustomEntityRepository<NotificationMessagesEntity>(context);
            _contactContactTypeRepository = new GenericRepository<ContactContactTypeEntity>(cfContext);
            _userRepository = new GenericRepository<UserEntity>(cfContext);
            _userRoleRepository = new GenericRepository<UserRoleEntity>(cfContext);
            _userGroupUserRepository = new GenericRepository<UserGroupUserEntity>(cfContext);
            _reminderQueueRepository = new CustomEntityRepository<ReminderQueueEntity>(context);
            _reminderMessagesRepository = new CustomEntityRepository<ReminderMessagesEntity>(context);
            _tcServicePointsRepository = new CustomEntityRepository<TotalCareServicePointEntity>(context);
            _operationalStatusRepository = new CustomRepository<OperationalStatusEntity>(context);
            _IncommingMessageRepository = new CustomEntityRepository<IncommingMessageEntity>(context);

            _locations = locations;
            _mapper = mapper;
            _logger = logger;
        }

        //Function 1: Get all alerts that triggers()
        public void GetAllAlertsThatTriggers(long servicePointId,
                                            short servicePointNewStatus,
                                            long globalMessageId,
                                            DateTime timeOccured)
        {

            //SOURCE TAB
            //Get Alerts related to service Point
            var SourceAlertIds = _alertServicePointRepository.Query(x => x.ServicePointId == servicePointId)
                                                                .Select(x => x.AlertId).ToList();

            //Get Service Point Groups related to service Point
            var servicePointGroupIds = _cfServicePointGroupSPRepository.Query(x => x.ServicePointId == servicePointId)
                                                                        .Select(x => x.ServicePointGroupId).Distinct().ToList();

            //Get Alerts related to service Point Groups
            SourceAlertIds.AddRange(_alertServicePointGroupRepository.Query(x => servicePointGroupIds.Contains((int)x.ServicePointGroupId))
                                                .Select(x => x.AlertId).ToList());

            SourceAlertIds = SourceAlertIds.Distinct().ToList();

            if (!SourceAlertIds.Any()) return;

            //TRIGGER TAB
            var globalMessage = _globalMessageRepository.Query(x => x.Id == globalMessageId).FirstOrDefault();

            var sourceAlerts = _alertRepository.Query(x => SourceAlertIds.Contains(x.Id) && x.IsActive == true && x.IsAlertActive).AsSplitQuery()
                                                  .Include(x => x.AlertOperationalStatus)
                                                  .Include(x => x.AlertMessageSeverity)
                                                  .Include(x => x.AlertGlobalCategory)
                                                    .ThenInclude(x => x.GlobalCategory)
                                                  .Include(x => x.AlertGlobalMessage)
                                                    .ThenInclude(x => x.GlobalMessage).ToList();

            var triggered = sourceAlerts.Select(x =>
            {
                bool firstCondition = true;
                bool secondCondition = true;
                bool thirdCondition = true;

                //Check if any the new status is equal to the selected status.
                if (x.AlertOperationalStatus.Any())
                {
                    firstCondition = x.AlertOperationalStatus.Where(y => y.OperationalStatusId == servicePointNewStatus).Any();
                    if (!firstCondition) return null;
                }
                //Check the severity of global message is equal to the selected seveity under global categories.
                if (x.AlertMessageSeverity.Any() || x.AlertGlobalCategory.Any())
                {
                    
                    secondCondition = x.AlertGlobalCategory.Where(y => y.GlobalCategoryId == globalMessage.GlobalCategoryId).Any();
                    
                    if (!secondCondition && x.AlertMessageSeverity.Any())
                    {
                        secondCondition = x.AlertMessageSeverity.Where(y => y.SeverityId == globalMessage.SeverityId).Any();
                    }

                    if (!secondCondition) return null;
                }
                //Check the global message is selected.
                if (x.AlertGlobalMessage.Any())
                {
                    thirdCondition = x.AlertGlobalMessage.Where(y => y.GlobalMessageId == globalMessage.Id).Any();
                    if (!thirdCondition) return null;
                }

                return x;
            }).ToList();

            triggered.RemoveAll(x => x == null);

            if (!triggered.Any() || triggered == null) return;

            var triggeredAlertIds = triggered.Select(x => x.Id).Distinct().ToList();

            var triggeredAlerts = _alertRepository.Query(x => triggeredAlertIds.Contains(x.Id) && x.IsActive == true && x.IsAlertActive)
                                                  .AsSplitQuery()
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
                                                  .Include(x => x.AlertContactTypes)
                                                  .Include(x => x.AlertUser)
                                                  .Include(x => x.AlertUserRole)
                                                  .Include(x => x.AlertUserGroup)
                                                  .Include(x => x.ReminderAlert)
                                                    .ThenInclude(x => x.AlertReminder)
                                                        .ThenInclude(x => x.ReminderContactTypes)
                                                .Include(x => x.ReminderAlert)
                                                    .ThenInclude(x => x.AlertReminder)
                                                        .ThenInclude(x => x.ReminderUser)
                                                .Include(x => x.ReminderAlert)
                                                    .ThenInclude(x => x.AlertReminder)
                                                        .ThenInclude(x => x.ReminderUserRole)
                                                .Include(x => x.ReminderAlert)
                                                    .ThenInclude(x => x.AlertReminder)
                                                        .ThenInclude(x => x.ReminderUserGroup)
                                                .Include(x => x.ReminderAlert)
                                                    .ThenInclude(x => x.AlertReminder)
                                                        .ThenInclude(x => x.ReminderAlertTemplate)
                                                            .ThenInclude(x => x.AlertTemplate)
                                                                .ThenInclude(x => x.CommunicationChannelEmail)
                                                .Include(x => x.ReminderAlert)
                                                    .ThenInclude(x => x.AlertReminder)
                                                        .ThenInclude(x => x.ReminderAlertTemplate)
                                                            .ThenInclude(x => x.AlertTemplate)
                                                                .ThenInclude(x => x.CommunicationChannelSMS)
                                                .Include(x => x.ReminderAlert)
                                                    .ThenInclude(x => x.AlertReminder)
                                                        .ThenInclude(x => x.ReminderAlertTemplate)
                                                            .ThenInclude(x => x.AlertTemplate)
                                                                .ThenInclude(x => x.CommunicationChannelVIBER)
                                                .ToList();

            if (!triggeredAlerts.Any()) return;

            var servicePoint = _servicePointrepository.Query(x => x.Id == servicePointId)
                               .Include(x => x.WorkingSchedule)
                                    .ThenInclude(x => x.Detail)
                               .Include(x => x.Location)
                                    .ThenInclude(x => x.WorkingSchedule)
                                        .ThenInclude(x => x.Detail)
                              .Include(x => x.HolidayProfile)
                                        .ThenInclude(x => x.Detail)
                               .Include(x => x.Location)
                                    .ThenInclude(x => x.Address)
                                        .ThenInclude(x => x.City)
                                            .ThenInclude(x => x.Country)
                               .Include(x => x.Location)
                                       .ThenInclude(x => x.HolidayProfile)
                                            .ThenInclude(x => x.Detail)
                               .FirstOrDefault();

            var status = GetOpperationalStatus(servicePointNewStatus);

            triggeredAlerts.ForEach(x =>
            {
                var notificationQueueRecord = _notificationQueueRepository.Query(y => y.ServicePointId == servicePointId
                                             && y.AlertId == x.Id).FirstOrDefault();

                if (notificationQueueRecord != null)
                {
                    notificationQueueRecord.LastAlertTrigger = DateTime.Now;
                    _notificationQueueRepository.Update(notificationQueueRecord);
                    _notificationQueueRepository.SaveChanges(UserName);
                        
                        if (x.AlertNotification.IgnoreAlert
                            && notificationQueueRecord.LastAlertTrigger <
                            notificationQueueRecord.FirstAlertTrigger.AddMinutes(double.Parse(x.AlertNotification.IgnoreAlertTime)))
                            return;
                        else
                        {
                            //This allert is trigger. Insert data into table.
                            notificationQueueRecord = new NotificationQueueEntity
                            {
                                ServicePointId = servicePointId,
                                GlobalMessageId = globalMessageId,
                                AlertId = x.Id,
                                FirstAlertTrigger = DateTime.Now,
                                LastAlertTrigger = DateTime.Now
                            };
                            _notificationQueueRepository.Insert(notificationQueueRecord);
                            _notificationQueueRepository.SaveChanges(UserName);
                        }
                   
                }
                else 
                {
                    //This allert is trigger. Insert data into table.
                    notificationQueueRecord = new NotificationQueueEntity
                    {
                        ServicePointId = servicePointId,
                        GlobalMessageId = globalMessageId,
                        AlertId = x.Id,
                        FirstAlertTrigger = DateTime.Now,
                        LastAlertTrigger = DateTime.Now
                    };
                    _notificationQueueRepository.Insert(notificationQueueRecord);
                    _notificationQueueRepository.SaveChanges(UserName);
                }
                if (x.AlertNotification.SendNotification)
                {
                    //when to send notification
                    WhenToSendNotification(x.AlertNotification, servicePoint, notificationQueueRecord);

                    //Get Messages(Email/ s and / or Message / s) for Notification
                    SaveNotificationMessageBody(x, notificationQueueRecord, servicePoint, globalMessage, timeOccured, status);

                    //Function 4: Get Recipients Email/s and/or Number/s()
                    List<string> emails = new();
                    List<string> numbers = new();

                    //from Contact types
                    var contactTypesIds = x.AlertContactTypes.Select(x => x.ContactTypesId).ToList();
                    var contacts = _contactContactTypeRepository.Query(x => contactTypesIds.Contains(x.ContactTypeId))
                                                .Include(x => x.Contact).Select(x => x.Contact).ToList();
                    emails.AddRange(contacts.Select(x => x.Email).ToList());
                    numbers.AddRange(contacts.Select(x => x.Telephone).ToList());
                    numbers.AddRange(contacts.Select(x => x.Mobile).ToList());

                    //from users
                    var userIds = x.AlertUser.Select(x => x.UserId).ToList();
                    var users = _userRepository.Query(x => userIds.Contains(x.Id)).ToList();

                    //from user roles
                    var roleIds = x.AlertUserRole.Select(x => x.UserRoleId).ToList();
                    users.AddRange(_userRoleRepository.Query(x => roleIds.Contains(x.RoleId))
                                       .Include(x => x.User).Select(x => x.User).ToList());

                    //from user groups
                    var userGroupIds = x.AlertUserGroup.Select(x => x.UserGroupId).ToList();
                    users.AddRange(_userGroupUserRepository.Query(x => userGroupIds.Contains(x.UserGroupId))
                                       .Include(x => x.User).Select(x => x.User).ToList());

                    emails.AddRange(users.Select(x => x.Email).ToList());
                    numbers.AddRange(users.Select(x => x.Telephone).ToList());

                    //from specific emails
                    if (x.Emails != null) emails.Add(x.Emails);

                    //Add emails and number in db.
                    emails = emails.Distinct().ToList();
                    emails.RemoveAll(y => y == null || string.IsNullOrWhiteSpace(y));
                    var email = string.Join(";", emails);

                    numbers = numbers.Distinct().ToList();
                    numbers.RemoveAll(y => y == null || string.IsNullOrWhiteSpace(y));
                    var number = string.Join(";", numbers);

                    notificationQueueRecord.Emails = email;
                    notificationQueueRecord.Numbers = number;
                    _notificationQueueRepository.Update(notificationQueueRecord);
                    _notificationQueueRepository.SaveChanges(UserName);
                }
                //save Reminder info
                var reminders = x.ReminderAlert.Where(x => x.AlertReminder.IsActive == true && x.AlertReminder.EnableReminder == true).Select(x => x.AlertReminder).ToList();

                if (reminders.Count > 0)
                    WhenToSendReminder(x, servicePoint, globalMessage, timeOccured, status, notificationQueueRecord.LastAlertTrigger, reminders);

            });


        }

        //Function 5: When to send Reminder()
        public void WhenToSendReminder(AlertEntity alert, ServicePointEntity servicePoint, GlobalMessageEntity globalMessage,
                                                DateTime timeOccurred, string status, DateTime alertTrigger, List<AlertReminderEntity> reminders)
        {
            reminders.ForEach(x =>
            {
                var sendReminderTime = TimeToSendReminder(x.AlertWorkingScheduleId, servicePoint, alertTrigger);
                sendReminderTime = sendReminderTime.Value.AddMinutes(double.Parse(x.ReminderAfterTrigger));

                var entity = new ReminderQueueEntity
                {
                    AlertReminderId = x.Id,
                    ServicePointId = servicePoint.Id,
                    AlertId = alert.Id,
                    GlobalMessageId = globalMessage.Id,
                    SendNotificationTime = sendReminderTime,
                    RecurrentTime = x.EnableRecurrent ? x.RecurrentTime : null

                };
                _reminderQueueRepository.Insert(entity);

                _reminderQueueRepository.SaveChanges(UserName);

                //Save reminder message body
                SaveReminderMessageBody(alert, x.ReminderAlertTemplate.Where(x => x.IsEnable).Select(x => x.AlertTemplate).ToList(),
                                        entity.Id, servicePoint, globalMessage, timeOccurred, status);

                List<string> emails = new();
                List<string> numbers = new();

                //from Contact types
                var contactTypesIds = x.ReminderContactTypes.Select(x => x.ContactTypesId).ToList();
                var contacts = _contactContactTypeRepository.Query(x => contactTypesIds.Contains(x.ContactTypeId))
                                            .Include(x => x.Contact).Select(x => x.Contact).ToList();

                emails.AddRange(contacts.Select(x => x.Email).ToList());
                numbers.AddRange(contacts.Select(x => x.Telephone).ToList());
                numbers.AddRange(contacts.Select(x => x.Mobile).ToList());

                //from users
                var userIds = x.ReminderUser.Select(x => x.UserId).ToList();
                var users = _userRepository.Query(x => userIds.Contains(x.Id)).ToList();

                //from user roles
                var roleIds = x.ReminderUserRole.Select(x => x.UserRoleId).ToList();
                users.AddRange(_userRoleRepository.Query(x => roleIds.Contains(x.RoleId))
                                   .Include(x => x.User).Select(x => x.User).ToList());

                //from user groups
                var userGroupIds = x.ReminderUserGroup.Select(x => x.UserGroupId).ToList();
                users.AddRange(_userGroupUserRepository.Query(x => userGroupIds.Contains(x.UserGroupId))
                                   .Include(x => x.User).Select(x => x.User).ToList());

                emails.AddRange(users.Select(x => x.Email).ToList());
                numbers.AddRange(users.Select(x => x.Telephone).ToList());

                //from specific emails
                if (x.Emails != null) emails.Add(x.Emails);

                //Add emails and number in db.
                emails = emails.Distinct().ToList();
                emails.RemoveAll(y => y == null || string.IsNullOrWhiteSpace(y));
                entity.Emails = string.Join(";", emails.Distinct().ToList());

                numbers = numbers.Distinct().ToList();
                numbers.RemoveAll(y => y == null || string.IsNullOrWhiteSpace(y));
                entity.Numbers = string.Join(";", numbers.Distinct().ToList());

                _reminderQueueRepository.Update(entity);
                _reminderQueueRepository.SaveChanges(UserName);

            });
        }

        //Function: When to send Reminder()
        public DateTime? TimeToSendReminder(long AlertWorkingScheduleId, ServicePointEntity servicePoint, DateTime alertTrigger)
        {
            
            if (AlertWorkingScheduleId == 1) //Location working schedule
                return GetSendNotificationTime(servicePoint.Location.WorkingSchedule.Detail.ToList(),
                                               servicePoint.Location.HolidayProfile.Detail.ToList());

            if (AlertWorkingScheduleId == 2) //SP working schedule
                return GetSendNotificationTime(servicePoint.WorkingSchedule.Detail.ToList(),
                                               servicePoint.HolidayProfile.Detail.ToList());

            else// 24/7
                return alertTrigger;
                

        }

        //Function 2: When to send notification()
        public void WhenToSendNotification(AlertNotificationEntity notification, ServicePointEntity servicePoint,
                                            NotificationQueueEntity notificationQueueRecord)
        {
            if (notification.SendNotification)
            {
                if(notification.UponTriggered == 1)
                {
                    if(notification.AlertWorkingScheduleId == 1) //Location working schedule
                        notificationQueueRecord.SendNotificationTime = GetSendNotificationTime(servicePoint.Location.WorkingSchedule.Detail.ToList(),
                                                                                                servicePoint.Location.HolidayProfile.Detail.ToList());
                    
                    if (notification.AlertWorkingScheduleId == 2) //SP working schedule
                        notificationQueueRecord.SendNotificationTime = GetSendNotificationTime(servicePoint.WorkingSchedule.Detail.ToList(), 
                                                                                             servicePoint.HolidayProfile.Detail.ToList());
                   
                    if (notification.AlertWorkingScheduleId == 3)// 24/7
                        notificationQueueRecord.SendNotificationTime = DateTime.Now;
                }
                else
                {
                    if (notification.AlertWorkingScheduleId == 1) //Location working schedule
                        notificationQueueRecord.SendNotificationTime = GetSendNotificationTime(servicePoint.Location.WorkingSchedule.Detail.ToList(),
                                                                                                servicePoint.Location.HolidayProfile.Detail.ToList())
                                                                                                .Value.AddMinutes(double.Parse(notification.TriggerAfter));
                    
                    if (notification.AlertWorkingScheduleId == 2)//SP working schedule 
                        notificationQueueRecord.SendNotificationTime = GetSendNotificationTime(servicePoint.WorkingSchedule.Detail.ToList(),
                                                                                                servicePoint.HolidayProfile.Detail.ToList())
                                                                                                .Value.AddMinutes(double.Parse(notification.TriggerAfter));
                   
                    if (notification.AlertWorkingScheduleId == 3)// 24/7
                        notificationQueueRecord.SendNotificationTime = DateTime.Now.AddMinutes(double.Parse(notification.TriggerAfter));
                }

            }
            _notificationQueueRepository.Update(notificationQueueRecord);
            _notificationQueueRepository.SaveChanges(UserName);

        }

        //Fuction 3: Get Messages (Email/s and/or Message/s) for Notification()
        public void SaveNotificationMessageBody(AlertEntity alert, NotificationQueueEntity notificationQueueRecord, 
                                                ServicePointEntity servicePoint, GlobalMessageEntity globalMessage,
                                                DateTime timeOccurred, string status)
        {
            List<long> messagesIds = new();

            var location = _locations.ToAllModel(servicePoint.Location);

            var allnotificationTemplates = alert.AlertNotification.NotificationAlertTemplate.Where(x => x.IsEnable).ToList();

            var alertTemplates = alert.AlertNotification.NotificationAlertTemplate
                                        .Where(x => x.IsEnable && !x.IsResolution)
                                        .Select(x => x.AlertTemplate).ToList();

            List<AlertTemplateEntity> resolutionTemplates = new();
            if(alert.AlertNotification.SendNotificationInActive)
                resolutionTemplates = alert.AlertNotification.NotificationAlertTemplate
                                        .Where(x =>  x.IsEnable && x.IsResolution)
                                        .Select(x => x.AlertTemplate).ToList();

            var emails = _mapper.Map<List<CommunicationChannelEmailModel>>(alertTemplates
                                .Where(x => x.CommunicationChannelId == 1)
                                .Select(x => x.CommunicationChannelEmail).ToList());

            var resolutionEmail = _mapper.Map<CommunicationChannelEmailModel>(resolutionTemplates
                                .Where(x => x.CommunicationChannelId == 1)
                                .Select(x => x.CommunicationChannelEmail).FirstOrDefault());

            if(resolutionEmail != null)
            {
                resolutionEmail.Subject = ReplacesDynamicFields(resolutionEmail.Subject, servicePoint, globalMessage,
                                                     timeOccurred, status, location.Name);

                resolutionEmail.HtmlBody = ReplacesDynamicFields(resolutionEmail.HtmlBody, servicePoint, globalMessage,
                                                 timeOccurred, status, location.Name);

                var entity = new AlertMessagesEntity
                {
                    MessageBody = JsonConvert.SerializeObject(resolutionEmail),
                    IsEmail = true,
                    IsResolution = true
                };
                _alertMessagesRepository.Insert(entity);
                _alertMessagesRepository.SaveChanges(UserName);
                messagesIds.Add(entity.Id);
            }

            foreach (var email in emails)
            {
                email.Subject = ReplacesDynamicFields(email.Subject, servicePoint, globalMessage,
                                                 timeOccurred, status, location.Name);

                email.HtmlBody = ReplacesDynamicFields(email.HtmlBody, servicePoint, globalMessage,
                                                 timeOccurred, status, location.Name);

                var entity = new AlertMessagesEntity
                {
                    MessageBody = JsonConvert.SerializeObject(email),
                    IsEmail = true
                };
                _alertMessagesRepository.Insert(entity);
                _alertMessagesRepository.SaveChanges(UserName);
                messagesIds.Add(entity.Id);
            }

            var smses = _mapper.Map<List<CommunicationChannelSMSModel>>(alertTemplates
                                .Where(x => x.CommunicationChannelId == 2)
                                .Select(x => x.CommunicationChannelSMS).ToList());

            var resolutionSms = _mapper.Map<CommunicationChannelSMSModel>(resolutionTemplates
                                .Where(x => x.CommunicationChannelId == 2)
                                .Select(x => x.CommunicationChannelSMS).FirstOrDefault());
            if (resolutionSms != null)
            {
                resolutionSms.HtmlBody = ReplacesDynamicFields(resolutionSms.HtmlBody, servicePoint, globalMessage,
                                                 timeOccurred, status, location.Name);

                var entity = new AlertMessagesEntity
                {
                    MessageBody = JsonConvert.SerializeObject(resolutionSms),
                    IsSMS = true,
                    IsResolution = true
                };
                _alertMessagesRepository.Insert(entity);
                _alertMessagesRepository.SaveChanges(UserName);
                messagesIds.Add(entity.Id);
            }
            foreach (var sms in smses)
            {
                sms.HtmlBody = ReplacesDynamicFields(sms.HtmlBody, servicePoint, globalMessage,
                                                 timeOccurred, status, location.Name);

                var entity = new AlertMessagesEntity
                {
                    MessageBody = JsonConvert.SerializeObject(sms),
                    IsSMS = true
                };
                _alertMessagesRepository.Insert(entity);
                _alertMessagesRepository.SaveChanges(UserName);
                messagesIds.Add(entity.Id);
            }

            var viberes = _mapper.Map<List<CommunicationChannelVIBERModel>>(alertTemplates
                            .Where(x => x.CommunicationChannelId == 3)
                            .Select(x => x.CommunicationChannelVIBER).ToList());

            var resolutionViber = _mapper.Map<CommunicationChannelVIBERModel>(resolutionTemplates
                            .Where(x => x.CommunicationChannelId == 3)
                            .Select(x => x.CommunicationChannelVIBER).FirstOrDefault());

            if (resolutionViber != null)
            {
                resolutionViber.HtmlBody = ReplacesDynamicFields(resolutionViber.HtmlBody, servicePoint, globalMessage,
                                                 timeOccurred, status, location.Name);

                var entity = new AlertMessagesEntity
                {
                    MessageBody = JsonConvert.SerializeObject(resolutionViber),
                    IsViber = true,
                    IsResolution = true
                };
                _alertMessagesRepository.Insert(entity);
                _alertMessagesRepository.SaveChanges(UserName);
                messagesIds.Add(entity.Id);
            }
            foreach (var viber in viberes)
            {
                viber.HtmlBody = ReplacesDynamicFields(viber.HtmlBody, servicePoint, globalMessage,
                                                 timeOccurred, status, location.Name);

                var entity = new AlertMessagesEntity
                {
                    MessageBody = JsonConvert.SerializeObject(viber),
                    IsViber = true
                };
                _alertMessagesRepository.Insert(entity);
                _alertMessagesRepository.SaveChanges(UserName);
                messagesIds.Add(entity.Id);
            }

            foreach (var messageId in messagesIds)
            {
                _notificationMessagesRepository.Insert(new NotificationMessagesEntity
                {
                    AlertMessagesId = messageId,
                    NotificationQueueId = notificationQueueRecord.Id
                });
            }
            _notificationMessagesRepository.SaveChanges(UserName);
        }

        //Function 6: Get Messages (Email/s and/or Message/s) for Rminder()
        public void SaveReminderMessageBody(AlertEntity alert,List<AlertTemplateEntity> templates, long reminderQueueRecordId,
                                                ServicePointEntity servicePoint, GlobalMessageEntity globalMessage,
                                                DateTime timeOccurred, string status)
        {
            List<long> messagesIds = new();

            var emails = _mapper.Map<List<CommunicationChannelEmailModel>>(templates.Where(x => x.CommunicationChannelId == 1).Select(x => x.CommunicationChannelEmail).ToList());
            
            var location = _locations.ToAllModel(servicePoint.Location);

            foreach (var email in emails)
            {
                email.Subject = ReplacesDynamicFields(email.Subject, servicePoint, globalMessage,
                                                 timeOccurred, status, location.Name);

                email.HtmlBody = ReplacesDynamicFields(email.HtmlBody, servicePoint, globalMessage,
                                                 timeOccurred, status, location.Name);

                var entity = new AlertMessagesEntity
                {
                    MessageBody = JsonConvert.SerializeObject(email),
                    IsEmail = true
                };
                _alertMessagesRepository.Insert(entity);
                _alertMessagesRepository.SaveChanges(UserName);
                messagesIds.Add(entity.Id);
            }

            var smses = _mapper.Map<List<CommunicationChannelSMSModel>>(templates.Where(x => x.CommunicationChannelId == 2).Select(x => x.CommunicationChannelSMS).ToList());

            foreach (var sms in smses)
            {
                sms.HtmlBody = ReplacesDynamicFields(sms.HtmlBody, servicePoint, globalMessage,
                                                    timeOccurred, status, location.Name);
                var entity = new AlertMessagesEntity
                {
                    MessageBody = JsonConvert.SerializeObject(sms),
                    IsSMS = true
                };
                _alertMessagesRepository.Insert(entity);
                _alertMessagesRepository.SaveChanges(UserName);
                messagesIds.Add(entity.Id);

            }

            var viberes = _mapper.Map<List<CommunicationChannelVIBERModel>>(templates.Where(x => x.CommunicationChannelId == 3).Select(x => x.CommunicationChannelVIBER).ToList());

            foreach (var viber in viberes)
            {
                viber.HtmlBody = ReplacesDynamicFields(viber.HtmlBody, servicePoint, globalMessage,
                                                    timeOccurred, status, location.Name);

                var entity = new AlertMessagesEntity
                {
                    MessageBody = JsonConvert.SerializeObject(viber),
                    IsViber = true
                };
                _alertMessagesRepository.Insert(entity);
                _alertMessagesRepository.SaveChanges(UserName);
                messagesIds.Add(entity.Id);
            }
            
            foreach (var messageId in messagesIds)
            {
                _reminderMessagesRepository.Insert(new ReminderMessagesEntity
                {
                    AlertMessagesId = messageId,
                    ReminderQueueId = reminderQueueRecordId
                });
            }
            _reminderMessagesRepository.SaveChanges(UserName);
        }

        private DateTime? GetSendNotificationTime(List<WorkingScheduleDetailEntity> workingSchedule, List<HolidayProfileDetailEntity> holidays)
        {
            var dayOfWeek = (int)DateTime.Today.DayOfWeek;
            int dayIncrementer = 0;
            var todayTime = DateTime.Now.TimeOfDay;
            var holidayProfiles = holidays.Select(y => DateTimeHelper.UnixTimeStampToDateTime(y.Date)).ToList();
            for (int i = 0; i <= 14; i++)
            {
                if (workingSchedule.Exists(x => x.DayInWeek == dayOfWeek) && !DateTimeHelper.IsHolidayToday(holidayProfiles, DateTime.Today.AddDays(dayIncrementer)))
                {
                    var todaySechedule = workingSchedule.Where(x => x.DayInWeek == dayOfWeek).FirstOrDefault();
                    var startTime = DateTimeHelper.StringToTimeSpan(todaySechedule.StartTime);
                    var endTime = DateTimeHelper.StringToTimeSpan(todaySechedule.EndTime);
                    if (!(todayTime > startTime && todayTime > endTime)) 
                        return GetDateAndTime(todaySechedule, dayIncrementer);
                }
                todayTime = new();
                if (dayOfWeek == 6) dayOfWeek = 0;
                else dayOfWeek++;

                dayIncrementer++;
            }
            return DateTime.Now;
        }

        private DateTime? GetDateAndTime(WorkingScheduleDetailEntity todaySechedule, int dayIncrementer)
        {
            var startTime = DateTimeHelper.StringToTimeSpan(todaySechedule.StartTime);
            var endTime = DateTimeHelper.StringToTimeSpan(todaySechedule.EndTime);
            if (todaySechedule.DayInWeek == (int)DateTime.Today.DayOfWeek)
            {
                var currentTime = DateTime.Now.TimeOfDay;
                if (currentTime < startTime
                    && currentTime < endTime)
                {
                    return DateTime.Today + startTime;
                }
                else if (currentTime >= startTime
                    && currentTime <= endTime)
                {
                    return DateTime.Now;
                }
            }
            
            return DateTime.Today.AddDays(dayIncrementer) + startTime;
        }

        public bool IsAlertStillTriggered(long servicePointId, long globalMessageId)
        {
            var openMessage = _IncommingMessageRepository.Query(x => x.ServicePointId == servicePointId && x.GlobalMessageId == globalMessageId)
                                       .Where(x => x.MessageStatus == true).FirstOrDefault();

            if (openMessage == null) return false;
            else return true;
        }

        public string GetOpperationalStatus(short status)
        {
            return _operationalStatusRepository.Query(x => x.Id == status).Select(x => x.Name).FirstOrDefault();
        }

        public string ReplacesDynamicFields(string body, ServicePointEntity servicePoint, GlobalMessageEntity globalMessage,
                                                DateTime timeOccurred, string status, string location)
        {
            return body.Replace("{MessageCode}", globalMessage.GlobalCode).Replace("{MessageDescription}", globalMessage.Description)
                             .Replace("{MessageDetails}", "Message_Dettails").Replace("{SPCode}", servicePoint.Code).Replace("{SPDescription}", servicePoint.Name)
                             .Replace("{MessageOccurred}", timeOccurred.ToString()).Replace("{SPStatus}", status).Replace("{SPGeneralDetails}", "SP General Details")
                             .Replace("{SPLocation}", location);
        }
    }
}
