using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.Domain.Core.Repository.Impl;
using CF.Shared.Services.Helpers;
using CF.TotalCare.Api.Constants;
using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.AlertCommunication;
using CF.TotalCare.Api.Services.ServicesAndRules;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.WebSockets;
using System.Text.Json;
using System.Threading;

namespace CF.TotalCare.Api.Services.InsertNewMassegeInDatabase.Impl
{
    /// <summary>
    /// The insert new message in database.
    /// </summary>
    public class InsertNewMessageInDB : BaseService, IInsertNewMessageInDB
    {
        private readonly ICustomEntityRepository<GlobalMessageEntity> _globalMessageRepository;
        private readonly IServicesAndRulesService _servicesService;
        private readonly ICustomEntityRepository<MessagesReceivedEntity> _messagesReceivedRepository;
        private readonly ICustomEntityRepository<TotalCareServicePointEntity> _tcServicePointsRepository;
        private readonly ICustomEntityRepository<MessageCatalogueMappingEntity> _messageCatalogueMappingRepository;
        private readonly ICustomEntityRepository<IncommingMessageEntity> _IncommingMessageRepository;
        private readonly ICustomEntityRepository<MessageCloseByEntity> _messageCloseByRepository;
        private readonly ICustomEntityRepository<ServiceDownEntity> _serviceDownRepository;
        private IServiceProvider _provider;
        private const int threshold = 100;
        private IAlertCommunicationService _service;
        private DateTime TimeOccured = new(); 

        /// <summary>
        /// Initializes a new instance of the <see cref="InsertNewMessageInDB"/> class.
        /// </summary>
        /// <param name="accessor">The IHttpContextAccessor.</param>
        /// <param name="provider">The IServiceProvider.</param>

        public InsertNewMessageInDB(IHttpContextAccessor accessor, 
                                    IServiceProvider provider) : base(accessor)
        {
            var scope = provider.CreateScope();
            var context = scope.ServiceProvider.GetService<TotalCareContext>();
            _provider = provider;
             _servicesService = (IServicesAndRulesService)scope.ServiceProvider.GetService(typeof(IServicesAndRulesService));

            _IncommingMessageRepository = new CustomEntityRepository<IncommingMessageEntity>(context);
            _messageCatalogueMappingRepository = new CustomEntityRepository<MessageCatalogueMappingEntity>(context);
            _tcServicePointsRepository = new CustomEntityRepository<TotalCareServicePointEntity>(context);
            _messagesReceivedRepository = new CustomEntityRepository<MessagesReceivedEntity>(context);
            _messageCloseByRepository = new CustomEntityRepository<MessageCloseByEntity>(context);
            _serviceDownRepository = new CustomEntityRepository<ServiceDownEntity>(context);

            _globalMessageRepository = new CustomEntityRepository<GlobalMessageEntity>(context);
            
        }

        public void RefreshScope()
        {
            var scope = _provider.CreateScope();
            _service = (IAlertCommunicationService)scope.ServiceProvider.GetService(typeof(IAlertCommunicationService));
        }

        /// <summary>
        /// Post Method To Insert New Message Into TCMessageReceived Table
        /// </summary>
        /// <param name="model">The KioskIncidentModel To Get Request Body </param>
        /// <returns>TMAResponseBodyModel Response Send To TMA</returns>
        public void PostAsync(WSClientInfo clientInfo, KioskIncidentModel model, CancellationToken token)
        {
            TMAResponseBodyModel tMAResponseBodyModel = new();
            //1.
            //Check MessagesReceivedEntity In Database 
            var messagesReceived = _messagesReceivedRepository.GetFirstOrDefault(x => x.MessageId == model.MessageId);

            //Insert the new message into TCMessagesReceived table
            //If Not Found Create New MessagesReceivedEntity Object 
            if (messagesReceived == null)
                messagesReceived = InsertIntoMessageReceived(model);
            else if(messagesReceived.IsProcessed)
            {
                tMAResponseBodyModel.MsgProcessingStatus = MessageProcessingStatusConstants.PROCESSED;
                GetClientIdAndMessageId(model, tMAResponseBodyModel);
                _ = clientInfo.SendTextAsync(JsonSerializer.Serialize(tMAResponseBodyModel).ToString(), token);
                return;

            }
            else if(messagesReceived.CountReceived > threshold)
            {
                tMAResponseBodyModel.MsgProcessingStatus = MessageProcessingStatusConstants.FATAL;
                GetClientIdAndMessageId(model, tMAResponseBodyModel);
                _ = clientInfo.SendTextAsync(JsonSerializer.Serialize(tMAResponseBodyModel).ToString(), token);
                return;
            }
            else
                UpdateMessageReceived(messagesReceived);

            // 2. Identify service point
            var tcServicePoint = _tcServicePointsRepository.Query(x => x.Code == model.ClientId)
                                                               .Include(x => x.MessageCatalogue)
                                                               .FirstOrDefault();

            //If service point is not found then  
            if (tcServicePoint == null)
            {
                UpdateMessageRecived(messagesReceived, "Matching with a Service Point Failure");
                GetClientIdAndMessageId(model, tMAResponseBodyModel);
                SendMsgToTMA(clientInfo, tMAResponseBodyModel, MessageProcessingStatusConstants.ERROR, token, "Matching with a Service Point Failure");
                return;
            }

            // 3.Identify Message Catalogue
            var messageCatalogue = tcServicePoint.MessageCatalogue;

            if (messageCatalogue == null)
            {
                UpdateMessageRecived(messagesReceived, "Matching with Catalogue Failure");
                GetClientIdAndMessageId(model, tMAResponseBodyModel);
                SendMsgToTMA(clientInfo, tMAResponseBodyModel, MessageProcessingStatusConstants.ERROR, token, "Matching with Catalogue Failure");
                return;
            }

            // 4.Match the Incoming message with a respective Global message 
            var messageCatalogueMapping = _messageCatalogueMappingRepository.Query()
                                                                            .Where(x =>
                                                                            x.OriginalCode == model.MessageCode &&
                                                                            x.MessageCatalogueId == messageCatalogue.Id)
                                                                            .Include(x => x.GlobalMessage)
                                                                                .ThenInclude(x => x.Severity)
                                                                            .Include(x => x.AllowDuplicateMsg)
                                                                            .FirstOrDefault();

            if (messageCatalogueMapping?.GlobalMessage == null)
            {
                UpdateMessageRecived(messagesReceived, "Matching with global message Failure");
                GetClientIdAndMessageId(model, tMAResponseBodyModel);
                SendMsgToTMA(clientInfo, tMAResponseBodyModel, MessageProcessingStatusConstants.ERROR, token, "Matching with global message Failure");
                return;
            }

            //The global message code is not known to the client.
            //Therefore, the server must fill this, since this is
            //part of the KioskIncidentModel.
            model.GlobalMessageCode = messageCatalogueMapping.GlobalMessage.GlobalCode;

            //5.Identify Message Severity 
            var severity = messageCatalogueMapping.GlobalMessage.Severity;

            //6.Insert or update the incoming message to DB:
            long newMessageId = 0;
            if (messageCatalogueMapping.AllowDuplicateMsg.Id == 2)//always
            {
                //Inserting new msg
                newMessageId = InsertNewInCommingMsg(model, messagesReceived, tcServicePoint.ServicePointId, tMAResponseBodyModel, clientInfo,
                                      token, messageCatalogueMapping, severity);
                if (newMessageId.Equals(0)) return;
            }
            else if (messageCatalogueMapping.AllowDuplicateMsg.Id == 1)//only if additional data is different
            {
                var incommingMsg = _IncommingMessageRepository.Query()
                                    .Where(x => x.MessageStatus == true &&
                                    x.ServicePointId == tcServicePoint.ServicePointId &&
                                    x.GlobalMessageCode == messageCatalogueMapping.GlobalMessage.GlobalCode &&
                                    x.AdditionalData == messageCatalogueMapping.Description).FirstOrDefault();

                if (incommingMsg != null)//if inCommingMsg Exist
                {
                    //update incommingmsg
                    UpdateInCommingMsg(messagesReceived, incommingMsg);
                    newMessageId = incommingMsg.Id;
                }
                else
                {
                    //Inserting new msg
                    newMessageId = InsertNewInCommingMsg(model, messagesReceived, tcServicePoint.ServicePointId, tMAResponseBodyModel, clientInfo,
                                      token, messageCatalogueMapping, severity);

                    if (newMessageId.Equals(0)) return;
                }
            }
            else//allowDuplicateMsg is 0 (Never)
            {
                var incommingMsg = _IncommingMessageRepository.Query()
                                    .Where(x => x.MessageStatus == true &&
                                    x.ServicePointId == tcServicePoint.ServicePointId &&
                                    x.GlobalMessageCode == messageCatalogueMapping.GlobalMessage.GlobalCode)
                                    .FirstOrDefault();

                if (incommingMsg != null)//if inCommingMsg Exist
                {
                    //update incommingmsg
                    UpdateInCommingMsg(messagesReceived, incommingMsg);
                    newMessageId = incommingMsg.Id;
                }
                else
                {
                    //Inserting new msg
                    newMessageId = InsertNewInCommingMsg(model, messagesReceived, tcServicePoint.ServicePointId, tMAResponseBodyModel, clientInfo,
                                      token, messageCatalogueMapping, severity);

                    if (newMessageId.Equals(0)) return;
                }

            }

            //7.Close Open Messages
            //message closes existing open messages
            CloseOpenMessages(tcServicePoint, messageCatalogueMapping, newMessageId);

            //8.Set Service Point Status.
            var servicesStatus = CalculateServiceStatus(model, tcServicePoint, messageCatalogueMapping);

            //Calculate SP Status
            //If all one or more services is DOWN then it will then check if That DOWN service is 
            //critical or not (If critical then SP status is out of order else SP Status 
            var downServices = servicesStatus.FindAll(x => x.Status.Equals(ServiceStatusConstants.NotAvailableService));
            
            var oldServicePointStatus = tcServicePoint.Status;

            CalculateSPStatus(model, tcServicePoint, downServices, messageCatalogueMapping);
            
            RefreshScope();
            //Alert will trigger here
            _service.GetAllAlertsThatTriggers(tcServicePoint.ServicePointId, tcServicePoint.Status, messageCatalogueMapping.GlobalMessageId, TimeOccured);
            
            //10.Return a message to client (TMA). 
            GetClientIdAndMessageId(model, tMAResponseBodyModel);
            SendMsgToTMA(clientInfo, tMAResponseBodyModel, MessageProcessingStatusConstants.OK, token, "OK");

            //11.Update the TCMessagesReceived with the response message
            messagesReceived.ResponseBody = JsonSerializer.Serialize(tMAResponseBodyModel).ToString();
            _messagesReceivedRepository.Update(messagesReceived);
            _messagesReceivedRepository.SaveChanges(UserName);
        }

        private void CloseOpenMessages(TotalCareServicePointEntity tcServicePoint, MessageCatalogueMappingEntity messageCatalogueMapping, long newMessageId)
        {
            var messageCatalogueMappingIdList = _messageCloseByRepository.Query()
                                       .Where(x => x.OriginalCodeId == messageCatalogueMapping.Id)
                                       .Select(x => x.CloseOriginalCodeId)
                                       .ToList(); 

            var globalMessagesIdList = _messageCatalogueMappingRepository.Query(x => messageCatalogueMappingIdList.Contains(x.Id)).Select(x => x.GlobalMessageId).ToList();

            if (globalMessagesIdList.Count > 0)
            {
                //a.Get all TCIncommingMessages.MessageStatus to ‘close’ having the specific ServicePointId and
                //GlobalMessageId = TCMessageCloseBy.CloseOriginalCodeId
                var incommingMsgs = _IncommingMessageRepository.Query()
                                    .Where(x => x.MessageStatus == true &&
                                    x.ServicePointId == tcServicePoint.ServicePointId &&
                                    globalMessagesIdList.Contains(x.GlobalMessageId)).ToList();

                //b.update CloseByMessageId with the Id of the new incoming message that closes the old ones
                incommingMsgs.ForEach(x =>
                {
                    x.MessageStatus = false;
                    x.CloseByMessageId = newMessageId;

                    x.EventStopped = ((DateTimeOffset)Convert.ToDateTime(DateTime.Now)).ToUnixTimeSeconds();
                    _IncommingMessageRepository.Update(x);
                });

                _IncommingMessageRepository.SaveChanges(UserName);

            }
        }

        private List<ServicesModelBase> CalculateServiceStatus(KioskIncidentModel model, TotalCareServicePointEntity tcServicePoint, MessageCatalogueMappingEntity messageCatalogueMapping)
        {
            var services = _servicesService.GetServicsBySPId(tcServicePoint.ServicePointId);
            List<ServicesModelBase> servicesAndRulesPer = new();

            //order by isCritical
            services = services.OrderByDescending(x => x.IsCritical).ToList();

            //Get Services with Rules and Global messages code 
            services.ForEach(x =>
            {
                ServicesModelBase servicesAndRulesTemp = new();
                servicesAndRulesTemp.Service = x;
                servicesAndRulesTemp.Rules = _servicesService.GetMessageCodesOfRulesByServiceId(x.Id);

                servicesAndRulesPer.Add(servicesAndRulesTemp);
            });

            //get message code of open message of this perticular service point 
            var openMessage = _IncommingMessageRepository.Query()
                                    .Where(x => x.MessageStatus == true &&
                                     x.ServicePointId == tcServicePoint.ServicePointId).ToList();

            var openMessageIds = openMessage.Select(x => x.GlobalMessageId).Distinct().ToList();
            var openMessageCodes = openMessage.Select(x => x.GlobalMessageCode).ToList();

            var latestGlobalMessageCode = openMessage.LastOrDefault();

            //Add TMA message code to open message code
            //openMessageCodes.Add(messageCatalogueMapping.GlobalMessage.GlobalCode);

            //Distinct
            openMessageCodes = openMessageCodes.Distinct().ToList();

            //order list of open message codes
            openMessageCodes = openMessageCodes.OrderBy(x => x).ToList();

            bool isCriticalServiceDown = false;
            DateTime dateTime = DateTime.Now;
            //Find which services is Available and which is NOT
            foreach (var service in servicesAndRulesPer)
            {
                service.Status = ServiceStatusConstants.AvailableService;
                foreach (var rule in service.Rules)
                {
                    //If critical service is down then all service is down for that service point
                    if (isCriticalServiceDown)
                    {
                        service.Status = ServiceStatusConstants.NotAvailableService;
                        var exist = _serviceDownRepository.Query(x => x.ServicePointId == tcServicePoint.ServicePointId
                                                              && x.ServicesId == service.Service.Id
                                                              && x.GlobalMessageId == latestGlobalMessageCode.GlobalMessageId
                                                              && x.ServiceRestored == null).FirstOrDefault();
                        if (exist == null)
                        {
                            var serviceDown = new ServiceDownEntity
                            {
                                ServicePointId = tcServicePoint.ServicePointId,
                                ServicesId = service.Service.Id,
                                GlobalMessageId = latestGlobalMessageCode.GlobalMessageId,
                                ServiceWentDown = dateTime
                            };
                            _serviceDownRepository.Insert(serviceDown);
                            _serviceDownRepository.SaveChanges(UserName);
                        }
                        break;
                    }

                    //If rules Message relation is '0' (Meaning IN COMBINATION not individual)
                    //then get all open messages with this service point and compare them colectively 
                    //with rules message codes
                    if (rule.MessageRelation is 0)
                    {
                        //order list of open message codes
                        rule.MessageCodes = rule.MessageCodes.OrderBy(x => x).ToList();

                        if (rule.MessageCodes.SequenceEqual(openMessageCodes))
                        {
                            service.Status = ServiceStatusConstants.NotAvailableService;
                            var exist = _serviceDownRepository.Query(x => x.ServicePointId == tcServicePoint.ServicePointId
                                                              && x.ServicesId == service.Service.Id
                                                              && x.ServiceRestored == null).FirstOrDefault();
                            if (exist == null)
                            {
                                var serviceDown = new ServiceDownEntity
                                {
                                    ServicePointId = tcServicePoint.ServicePointId,
                                    ServicesId = service.Service.Id,
                                    GlobalMessageId = latestGlobalMessageCode.GlobalMessageId,
                                    ServiceWentDown = dateTime
                                };
                                _serviceDownRepository.Insert(serviceDown);
                                _serviceDownRepository.SaveChanges(UserName);
                            }

                            break;
                        }
                    }
                    else
                    {
                        //Message relation is 1 (INDIVIDUAL)
                        if (rule.MessageCodes.Any(x => openMessageCodes.Any(y => y == x)))
                        {
                            service.Status = ServiceStatusConstants.NotAvailableService;
                            var exist = _serviceDownRepository.Query(x => x.ServicePointId == tcServicePoint.ServicePointId
                                                              && x.ServicesId == service.Service.Id
                                                              && x.ServiceRestored == null).FirstOrDefault();
                            if(exist == null)
                            {
                                var serviceDown = new ServiceDownEntity
                                {
                                    ServicePointId = tcServicePoint.ServicePointId,
                                    ServicesId = service.Service.Id,
                                    GlobalMessageId = latestGlobalMessageCode.GlobalMessageId,
                                    ServiceWentDown = dateTime
                                };
                                _serviceDownRepository.Insert(serviceDown);
                                _serviceDownRepository.SaveChanges(UserName);
                            }
                            
                            break;
                        }
                    }

                }

                if (service.Status.Equals(ServiceStatusConstants.NotAvailableService) && service.Service.IsCritical == 1)
                    isCriticalServiceDown = true;

                //service restored if it is down
               
                var downServices = _serviceDownRepository.Query(x => x.ServicesId == service.Service.Id 
                                                                && x.ServicePointId == tcServicePoint.ServicePointId
                                                                && !openMessageIds.Contains(x.GlobalMessageId)
                                                                && x.ServiceRestored == null).ToList();

                if (downServices.Any())
                {
                    downServices.ForEach(x => x.ServiceRestored = DateTime.Now);
                    _serviceDownRepository.SaveChanges(UserName);
                }

                //•	New Table ServiceDown::Fields : ServicePointId, ServiceId, ServiceWentDownTime, ServiceWentUpTime(nullable), GlobalMessageCode that
                //was applied on Service’s rules global message code(Indivitual or Combination),
                //Downtime category of that global message, service isCritical.
                //•	The above table is filled in during recieving a new message flow.
            }

            return servicesAndRulesPer;
        }

        private void CalculateSPStatus(KioskIncidentModel model, TotalCareServicePointEntity tcServicePoint, List<ServicesModelBase> downServices, MessageCatalogueMappingEntity messageCatalogueMapping)
        {
            if (downServices.Any())
            {
                if (downServices.Where(x => x.Service.IsCritical == 1).Any())
                {
                    //SP Status 2 = 'Out of Order'
                    tcServicePoint.Status = 2;
                }
                else
                {
                    //SP Status 5 = 'Degrade Availability'
                    tcServicePoint.Status = 5;
                }
            }
            else
            {
                var message = _globalMessageRepository.Query(x => x.GlobalCode == messageCatalogueMapping.GlobalMessage.GlobalCode).Include(x => x.Severity).FirstOrDefault();
                if (message.Severity.Name.Equals("Info"))
                {
                    //SP Status 1 = 'All Fine'
                    tcServicePoint.Status = 1;
                }
                else if (message.Severity.Name.Equals("Warning"))
                {
                    //SP Status 4 = 'Needs Attention'
                    tcServicePoint.Status = 4;
                }
                else
                {
                    //SP Status 3 = 'Working with errors'
                    tcServicePoint.Status = 3;
                }
            }

            tcServicePoint.TimeStatusChanged = DateTime.Now;
            _tcServicePointsRepository.Update(tcServicePoint);
            _tcServicePointsRepository.SaveChanges(UserName);
        }

        private static void SendMsgToTMA(WSClientInfo clientInfo, TMAResponseBodyModel tMAResponseBodyModel, string MasgStatus, CancellationToken token,string Masg)
        {
            tMAResponseBodyModel.MsgProcessingStatus = MasgStatus;
            tMAResponseBodyModel.MsgProcessingDescription = Masg;
            _ = clientInfo.SendTextAsync(JsonSerializer.Serialize(tMAResponseBodyModel).ToString(), token);
        }

        private void UpdateMessageRecived(MessagesReceivedEntity messagesReceivedEntity, string errorDescription)
        {
            messagesReceivedEntity.ErrorDescription = errorDescription;
            _messagesReceivedRepository.Update(messagesReceivedEntity);
            _messagesReceivedRepository.SaveChanges(UserName);
        }

        private static void GetClientIdAndMessageId(KioskIncidentModel model, TMAResponseBodyModel tMAResponseBodyModel)
        {
            tMAResponseBodyModel.MessageId = model.MessageId;
            tMAResponseBodyModel.ClientId = model.ClientId;
        }

        private bool UpdateMessageReceived(MessagesReceivedEntity messagesReceivedEntity)
        {
            
            //If CountReceived Not above the threshold value
            //And If MessagesReceivedEntity Found In Database
            //Increment CountReceived of MessagesReceivedEntity and update into Database
            messagesReceivedEntity.CountReceived += 1;

            _messagesReceivedRepository.Update(messagesReceivedEntity);
            _messagesReceivedRepository.SaveChanges(UserName);

            return false;
        }

        private MessagesReceivedEntity InsertIntoMessageReceived(KioskIncidentModel model)
        {
            MessagesReceivedEntity messagesReceivedEntity = new()
            {
                CountReceived = 1,
                IsProcessed = false,
                MessageId = model.MessageId,
                RequestBody = JsonSerializer.Serialize(model).ToString(),
                TimeReceived = DateTime.Now
            };

            //Save Into Database
            _messagesReceivedRepository.Insert(messagesReceivedEntity);
            _messagesReceivedRepository.SaveChanges(UserName);
            return messagesReceivedEntity;
        }

        private void UpdateInCommingMsg(MessagesReceivedEntity messagesReceivedEntity, IncommingMessageEntity incommingMsg)
        {
            incommingMsg.LastReceivedUpdate = DateTime.Now;

            TimeOccured = incommingMsg.TimeOccured;

            _IncommingMessageRepository.Update(incommingMsg);
            _IncommingMessageRepository.SaveChanges(UserName);

            //update is processed to true
            messagesReceivedEntity.IsProcessed = true;

            _messagesReceivedRepository.Update(messagesReceivedEntity);
            _messagesReceivedRepository.SaveChanges(UserName);

        }

        private long InsertNewInCommingMsg(KioskIncidentModel model, MessagesReceivedEntity messagesReceivedEntity,
                                                             long servicePointId,
                                                             TMAResponseBodyModel tMAResponseBodyModel,
                                                             WSClientInfo clientInfo, CancellationToken token,
                                                             MessageCatalogueMappingEntity messageCatalogueMapping, SeverityEntity severity)
        {
            var messageStatus = true;
            long newIncommingMessageId = 0;

            //if severity is info then message status will be 'false'
            //else if severity is 'error' or 'warrning' then true
            if (severity.Name.Equals("Info")) messageStatus = false;
            try
            {
                var inCommingMessages = new IncommingMessageEntity
                {
                    ServicePointId = servicePointId,
                    MessageCatalogeMappingId = messageCatalogueMapping.Id,
                    TimeOccured = DateTime.Parse(model.DateTimeOccured),
                    //Event start is equal time occured
                    EventStarted = DateTimeHelper.ToUnixTimestamp(DateTime.Parse(model.DateTimeOccured)),
                    TimeReceived = DateTime.Now,
                    LastReceivedUpdate = DateTime.Now,
                    AdditionalData = model.Description,
                    SeverityId = severity.Id,
                    GlobalMessageId = messageCatalogueMapping.GlobalMessage.Id,
                    GlobalMessageCode = messageCatalogueMapping.GlobalMessage.GlobalCode,
                    ColourId = (long)messageCatalogueMapping.GlobalMessage.ColourId,
                    MessageReceivedId = messagesReceivedEntity.Id,
                    MessageStatus = messageStatus
                };
                TimeOccured = inCommingMessages.TimeOccured;
                //message status false means it is closed on checking severity 'info'
                //then event started is equal to event stopped
                if (!inCommingMessages.MessageStatus)
                    inCommingMessages.EventStopped = inCommingMessages.EventStarted;

                _IncommingMessageRepository.Insert(inCommingMessages);
                _IncommingMessageRepository.SaveChanges(UserName);

                //update is processed to true
                messagesReceivedEntity.IsProcessed = true;

                newIncommingMessageId = inCommingMessages.Id;

                _messagesReceivedRepository.Update(messagesReceivedEntity);
                _messagesReceivedRepository.SaveChanges(UserName);

                
            }
            catch (Exception ex)
            {
                UpdateMessageRecived(messagesReceivedEntity, ex.ToString());
                GetClientIdAndMessageId(model, tMAResponseBodyModel);
                SendMsgToTMA(clientInfo, tMAResponseBodyModel, MessageProcessingStatusConstants.ERROR, token, ex.ToString());
                return newIncommingMessageId;
            }
            return newIncommingMessageId;
        }

    }
}
