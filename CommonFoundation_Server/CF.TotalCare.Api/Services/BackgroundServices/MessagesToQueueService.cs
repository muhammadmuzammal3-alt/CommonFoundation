using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models.Models;
using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.AlertCommunication;
using CF.TotalCare.Api.Services.AlertCommunication.Impl;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.BackgroundServices
{
    public class MessagesToQueueService : BackgroundService
    {
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly IAlertCommunicationService _service;
        private readonly IEventSender _sender;
        private TotalCareContext _context;
        private CFDbContext _cfContext;
        private IServiceProvider _provider;
        private readonly int _delayInMilliseconds;

        /// <summary>
        /// Initializes a new instance of the <see cref="OldDataRemovalService"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public MessagesToQueueService(IMapper mapper, 
                                      IEventSender sender,
                                      ILogger<MessagesToQueueService> logger,
                                      IServiceProvider provider)
        {
            var scope = provider.CreateScope();
            _context = scope.ServiceProvider.GetService<TotalCareContext>();
            _cfContext = scope.ServiceProvider.GetService<CFDbContext>();
            var config = scope.ServiceProvider.GetService<IConfiguration>();
            int DelayInSeconds = config.GetValue<int>(nameof(DelayInSeconds));

            _delayInMilliseconds = DelayInSeconds * 1000;
            _service = (IAlertCommunicationService)scope.ServiceProvider.GetService(typeof(IAlertCommunicationService));
            _mapper = mapper;
            _logger = logger;
            _sender = sender;
            _provider = provider;

        }

        public void RefreshScope()
        {
            var scope = _provider.CreateScope();
            _context = scope.ServiceProvider.GetService<TotalCareContext>();
            _cfContext = scope.ServiceProvider.GetService<CFDbContext>();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {

                await Task.Delay(_delayInMilliseconds, stoppingToken);

                await GetMessagesFromNotificationQueueTableAndPassToRabbitMQ();

                await GetMessagesFromReminderQueueTableAndPassToRabbitMQ();

            }
        }

        /// <summary>
        /// Get Notification And Pass To RabbitMQ
        /// </summary>
        /// <returns>A Task.</returns>
        private async Task GetMessagesFromNotificationQueueTableAndPassToRabbitMQ()
        {
            try
            {
                RefreshScope();
                // 1.Get message from PreQueue Tables(Notification ) and pass it to RabbitMQ.
                var notifications = _context.NotificationQueue.Where(x => x.SendNotificationTime <= DateTime.Now || x.SendNotificationTime == null).ToList();

                if (!notifications.Any()) return;

                await _context.Database.BeginTransactionAsync();

                var notificationIds = notifications.Select(x => x.Id).ToList();
                var allMessages = await _context.NotificationMessages.Where(x => notificationIds.Contains(x.NotificationQueueId))
                                                .Include(x => x.AlertMessages).ToListAsync();

                var alertMessages = allMessages.Select(x => x.AlertMessages).Distinct().ToList();

                var servicePointIds = notifications.Select(x => x.ServicePointId).Distinct().ToList();

                var servicePoints = _cfContext.ServicePoints.Where(x => servicePointIds.Contains(x.Id))
                                        .Include(x => x.Location)
                                            .ThenInclude(x => x.Organization)
                                                .ThenInclude(x => x.EmailAlert)
                                                    .ThenInclude(x => x.ConnectionSecurity)
                                        .Include(x => x.Location)
                                            .ThenInclude(x => x.Organization)
                                                .ThenInclude(x => x.SMSAlert)
                                                    .ThenInclude(x => x.Encoding)
                                        .Include(x => x.Location)
                                            .ThenInclude(x => x.Organization)
                                                .ThenInclude(x => x.ViberAlert)
                                        .ToList();

                List<long> alertMessagesIdsToDelete = new();

                notifications.ForEach(x =>
                {
                    if (_service.IsAlertStillTriggered(x.ServicePointId, x.GlobalMessageId))
                    {
                        //get templates 
                        var messages = _mapper.Map<List<ChennelMessagesModel>>(allMessages
                            .Where(y => y.NotificationQueueId == x.Id && !y.AlertMessages.IsResolution).Select(y => y.AlertMessages).ToList());

                        alertMessagesIdsToDelete.AddRange(allMessages.Where(y => y.NotificationQueueId == x.Id && !y.AlertMessages.IsResolution).Select(y => y.AlertMessagesId).ToList());

                        if (messages.Count > 0)
                            SendMessageToRabbitMQ(x, servicePoints, messages);

                    }
                    else
                    {
                        //get resolution templates 
                        var messages = _mapper.Map<List<ChennelMessagesModel>>(allMessages
                            .Where(y => y.NotificationQueueId == x.Id && y.AlertMessages.IsResolution).Select(y => y.AlertMessages).ToList());

                        alertMessagesIdsToDelete.AddRange(allMessages.Where(y => y.NotificationQueueId == x.Id).Select(y => y.AlertMessagesId).ToList());

                        if (messages.Count > 0)
                            SendMessageToRabbitMQ(x, servicePoints, messages);
                    }
                });

                allMessages = allMessages.Where(y => alertMessagesIdsToDelete.Contains(y.AlertMessagesId)).ToList();
                alertMessages = alertMessages.Where(y => alertMessagesIdsToDelete.Contains(y.Id)).ToList();

                //Delete notification from PreQueue table
                _context.NotificationMessages.RemoveRange(allMessages);
                _context.AlertMessages.RemoveRange(alertMessages);

                _context.SaveChanges();

                var notificationQueueIdsNotToDelete = await _context.NotificationMessages.Where(y => notificationIds.Contains(y.NotificationQueueId))
                                                .Select(y => y.NotificationQueueId).Distinct().ToListAsync();

                notifications = notifications.Where(y => !notificationQueueIdsNotToDelete.Contains(y.Id)).ToList();

                _context.NotificationQueue.RemoveRange(notifications);
                
                _context.SaveChanges();

                await _context.Database.CommitTransactionAsync();

            }
            catch (Exception ex)
            {
                await _context.Database.RollbackTransactionAsync();

                //log exception    
                _logger.LogError("Old data has not been remove.{0}", ex.Message);
            }

        }

        /// <summary>
        /// Get Reminder And Pass To RabbitMQ
        /// </summary>
        /// <returns>A Task.</returns>
        private async Task GetMessagesFromReminderQueueTableAndPassToRabbitMQ()
        {
            try
            {
                RefreshScope();
                // 2.Get message from PreQueue Tables(Reminder) and pass it to RabbitMQ.
                var reminders = _context.ReminderQueue.Where(x => x.SendNotificationTime <= DateTime.Now || x.SendNotificationTime == null).ToList();
                
                if (!reminders.Any()) return;

                await _context.Database.BeginTransactionAsync();

                var remindersIds = reminders.Select(x => x.Id).ToList();
                var allMessages = await _context.ReminderMessages.Where(x => remindersIds.Contains(x.ReminderQueueId))
                                               .Include(x => x.AlertMessages).ToListAsync();
                
                var servicePointIds = reminders.Select(x => x.ServicePointId).Distinct().ToList();

                var servicePoints = _cfContext.ServicePoints.Where(x => servicePointIds.Contains(x.Id))
                                        .Include(x => x.Location)
                                            .ThenInclude(x => x.Organization)
                                                .ThenInclude(x => x.EmailAlert)
                                                    .ThenInclude(x => x.ConnectionSecurity)
                                        .Include(x => x.Location)
                                            .ThenInclude(x => x.Organization)
                                                .ThenInclude(x => x.SMSAlert)
                                                    .ThenInclude(x => x.Encoding)
                                        .Include(x => x.Location)
                                            .ThenInclude(x => x.Organization)
                                                .ThenInclude(x => x.ViberAlert)
                                        .ToList();

                reminders.ForEach(x =>
                {
                    if (_service.IsAlertStillTriggered(x.ServicePointId, x.GlobalMessageId))
                    {
                        //get templates 
                        var messages = _mapper.Map<List<ChennelMessagesModel>>(allMessages
                                        .Where(y => y.ReminderQueueId == x.Id).Select(y => y.AlertMessages).ToList());
                        var servicePoint = servicePoints.Where(z => z.Id == x.ServicePointId).FirstOrDefault();

                        var emailAlert = servicePoints.Where(z => z.Id == x.ServicePointId).Select(z => z.Location?.Organization?.EmailAlert).FirstOrDefault();
                        var smsAlert = servicePoints.Where(z => z.Id == x.ServicePointId).Select(z => z.Location?.Organization?.SMSAlert).FirstOrDefault();
                        var viberAlert = servicePoints.Where(z => z.Id == x.ServicePointId).Select(z => z.Location?.Organization?.ViberAlert).FirstOrDefault();

                        messages = messages.Select(y =>
                        {

                            y.EmailSmtp = _mapper.Map<EmailAlertUpdateModel>(emailAlert?.IsEmailAlertActive == true ? emailAlert : null);
                            y.SmsSmtp = _mapper.Map<SMSAlertUpdateModel>(smsAlert?.IsSmsAlertActive == true ? smsAlert : null);
                            y.ViberSmtp = _mapper.Map<ViberAlertUpdateModel>(viberAlert?.IsViberAlertActive == true ? viberAlert : null);

                            if (y.IsSMS && y.SmsSmtp == null || y.IsViber && y.ViberSmtp == null) return null;

                            y.Emails = x.Emails?.Split(";").ToList();
                            y.Numbers = x.Numbers?.Split(";").ToList();

                            var entity = new AlertHistoryEntity
                            {
                                AlertWasSent = DateTime.Now,
                                AlertId = x.AlertId,
                                ServicePoint = servicePoint.Name,
                                AlertWasSentUtc = DateTimeOffset.Now.ToUnixTimeSeconds(),
                                GlobalMessageId = x.GlobalMessageId,
                                CommunicationChannelId = GetCommunicationChennel(y),
                                AlertTypeId = 2,
                                AlertHistoryStatusId = 2
                            };
                            _context.AlertHistory.Add(entity);
                            _context.SaveChanges();
                            y.AlertHistoryId = entity.Id;

                            return y;
                        }).ToList();

                        messages.RemoveAll(x => x == null);

                        //Add SMS & Viber to RabbitMQ HERE
                        _sender.SendEvent(new MQEvent<List<ChennelMessagesModel>>("messages_queue", messages));

                        //3.Update recurrent time of reminder to next time.
                        if (!string.IsNullOrWhiteSpace(x.RecurrentTime))
                            x.SendNotificationTime = x.SendNotificationTime.Value.AddMinutes(double.Parse(x.RecurrentTime));
                    }
                    else
                    {
                        x.RecurrentTime = null;
                    }
                });

                reminders = reminders.Where(x => string.IsNullOrWhiteSpace(x.RecurrentTime)).ToList();
                remindersIds = reminders.Select(x => x.Id).ToList();
                allMessages = await _context.ReminderMessages.Where(x => remindersIds.Contains(x.ReminderQueueId))
                                               .Include(x => x.AlertMessages).ToListAsync();

                var alertMessages = allMessages.Select(x => x.AlertMessages).Distinct().ToList();

                //reset recurrent or Delete reminder from preQueue table
                _context.ReminderMessages.RemoveRange(allMessages);
                _context.AlertMessages.RemoveRange(alertMessages);
                _context.ReminderQueue.RemoveRange(reminders);

                _context.SaveChanges();

                await _context.Database.CommitTransactionAsync();

            }
            catch (Exception ex)
            {
                await _context.Database.RollbackTransactionAsync();

                //log exception    
                _logger.LogError("Old data has not been remove.{0}", ex.Message);
            }
        }

        private void SendMessageToRabbitMQ(NotificationQueueEntity x, List<CF.Domain.Core.Entities.ServicePointEntity> servicePoints, List<ChennelMessagesModel> messages)
        {
            var servicePoint = servicePoints.Where(z => z.Id == x.ServicePointId).FirstOrDefault();

            var emailAlert = servicePoints.Where(z => z.Id == x.ServicePointId).Select(z => z.Location?.Organization?.EmailAlert).FirstOrDefault();
            var smsAlert = servicePoints.Where(z => z.Id == x.ServicePointId).Select(z => z.Location?.Organization?.SMSAlert).FirstOrDefault();
            var viberAlert = servicePoints.Where(z => z.Id == x.ServicePointId).Select(z => z.Location?.Organization?.ViberAlert).FirstOrDefault();

            messages = messages.Select(y =>
            {

                y.EmailSmtp = _mapper.Map<EmailAlertUpdateModel>(emailAlert?.IsEmailAlertActive == true ? emailAlert : null);
                y.SmsSmtp = _mapper.Map<SMSAlertUpdateModel>(smsAlert?.IsSmsAlertActive == true ? smsAlert : null);
                y.ViberSmtp = _mapper.Map<ViberAlertUpdateModel>(viberAlert?.IsViberAlertActive == true ? viberAlert : null);

                if (y.IsSMS && y.SmsSmtp == null || y.IsViber && y.ViberSmtp == null) return null;

                y.Emails = x.Emails?.Split(";").ToList();
                y.Numbers = x.Numbers?.Split(";").ToList();

                var entity = new AlertHistoryEntity
                {
                    AlertWasSent = DateTime.Now,
                    AlertId = x.AlertId,
                    ServicePoint = servicePoint.Name,
                    AlertWasSentUtc = DateTimeOffset.Now.ToUnixTimeSeconds(),
                    GlobalMessageId = x.GlobalMessageId,
                    CommunicationChannelId = GetCommunicationChennel(y),
                    AlertTypeId = 1,
                    AlertHistoryStatusId = 2
                };
                _context.AlertHistory.Add(entity);
                _context.SaveChanges();
                y.AlertHistoryId = entity.Id;

                return y;
            }).ToList();

            messages.RemoveAll(x => x == null);

            //Add msg to RabbitMQ HERE
            _sender.SendEvent(new MQEvent<List<ChennelMessagesModel>>("messages_queue", messages));
        }

        public int GetCommunicationChennel(ChennelMessagesModel model)
        {
            if (model.IsEmail) return 1;
            if (model.IsSMS) return 2;
            else return 3;
        }
    }
}
