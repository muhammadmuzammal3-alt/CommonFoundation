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
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Helpers;
using CF.TotalCare.Api.Controllers;
using CF.TotalCare.Api.Models;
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

namespace CF.TotalCare.Api.Services.AlertsTemplate.Impl
{
    public class AlertTemplateService: BaseService, IAlertTemplateService
    {
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly ICustomEntityRepository<AlertTemplateEntity> _alertTemplateRepository;
        private readonly ICustomEntityRepository<CommunicationChannelEmailEntity> _communicationChannelEmailRepository;
        private readonly ICustomEntityRepository<CommunicationChannelSMSEntity> _communicationChannelSMSRepository;
        private readonly ICustomEntityRepository<CommunicationChannelVIBEREntity> _communicationChannelVIBERRepository;
        private readonly ICustomRepository<CommunicationChannelEntity> _communicationChannelRepository;
        private readonly IRepository<OrganizationEntity> _organizationrepository;
        private readonly ICustomRepository<CommunicationChannelDynamicFieldEntity> _communicationChannelDynamicFieldRepository;

        public AlertTemplateService(IMapper mapper,
                                      IEventSender sender,
                                      CFDbContext cfContext,
                                      TotalCareContext context,
                                      ILogger<AlertTemplateController> logger,
                                      IHttpContextAccessor httpContext) : base(httpContext)
        {

            _alertTemplateRepository = new CustomEntityRepository<AlertTemplateEntity>(context);
            _communicationChannelEmailRepository = new CustomEntityRepository<CommunicationChannelEmailEntity>(context);
            _communicationChannelSMSRepository = new CustomEntityRepository<CommunicationChannelSMSEntity>(context);
            _communicationChannelVIBERRepository = new CustomEntityRepository<CommunicationChannelVIBEREntity>(context);
            _communicationChannelRepository = new CustomRepository<CommunicationChannelEntity>(context);
            _communicationChannelDynamicFieldRepository = new CustomRepository<CommunicationChannelDynamicFieldEntity>(context);

            _organizationrepository = new GenericRepository<OrganizationEntity>(cfContext);

            ((CustomEntityRepository<AlertTemplateEntity>)_alertTemplateRepository).AfterSave = (logs) =>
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
        public PagedResult<AlertTemplateModel> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get Contacts Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<AlertTemplateModel> result = null;
            try
            {
                QueryResult<AlertTemplateEntity> queryResult = _alertTemplateRepository.Get(queryStringParams.FilterExpression,
                                                    queryStringParams.OrderBy,
                                                    queryStringParams.PageSize,
                                                    queryStringParams.PageNumber,
                                                    x => x.CommunicationChannelEmail,
                                                    x => x.CommunicationChannelSMS,
                                                    x => x.CommunicationChannelVIBER,
                                                    x => x.CommunicationChannel);



                int total = queryResult.Count;
                IEnumerable<AlertTemplateEntity> list = queryResult.List;

                var ogranizationIds = list.Select(x => x.OrganizationId).ToList();
                var organizations = _organizationrepository.Query(x => ogranizationIds.Contains(x.Id)).ToList();

                result = new PagedResult<AlertTemplateModel>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x =>
                         {
                             var model = _mapper.Map<AlertTemplateModel>(x);

                             model.Organization = _mapper.Map<IdNameModelBase>(organizations
                                                                            .Where(y => y.Id == x.OrganizationId)
                                                                            .FirstOrDefault());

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
        public List<AlertTemplateModel> GetActive()
        {
            var result = _alertTemplateRepository.Query(x => x.IsActive == true)
                                                 .Include(x => x.CommunicationChannelEmail)
                                                 .Include(x => x.CommunicationChannelSMS)
                                                 .Include(x => x.CommunicationChannelVIBER).ToList();

            var ogranizationIds = result.Select(x => x.OrganizationId).ToList();
            var organizations = _organizationrepository.Query(x => ogranizationIds.Contains(x.Id)).ToList();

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
        /// Create Contact
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<AlertTemplateAddModel> Create(AlertTemplateAddModel model)
        {
            var entity = _mapper.Map<AlertTemplateEntity>(model);

            //SP Code must be unique
            var duplicateCodeExist = _alertTemplateRepository.Query(x => x.Code.Equals(model.Code)).FirstOrDefault();

            if (duplicateCodeExist != null) return null;

            using (var trans = _alertTemplateRepository.GetTransaction())
            {
                try
                {
                    //Check if template is default
                    if (model.CommunicationChannelId == 1 && _communicationChannelEmailRepository.Query().FirstOrDefault() == null)
                        entity.IsDefaultTemplate = true;
                    else if (model.CommunicationChannelId == 2 && _communicationChannelSMSRepository.Query().FirstOrDefault() == null)
                        entity.IsDefaultTemplate = true;
                    else if (model.CommunicationChannelId == 3 && _communicationChannelVIBERRepository.Query().FirstOrDefault() == null)
                        entity.IsDefaultTemplate = true;
                    else
                        entity.IsDefaultTemplate = false;

                    _alertTemplateRepository.Insert(entity);
                    _alertTemplateRepository.SaveChanges(UserName);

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

            return model;
        }

        /// <summary>
        /// Update Contact
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<AlertTemplateUpdateModel> Update(AlertTemplateUpdateModel model)
        {
            var entity = _mapper.Map<AlertTemplateEntity>(model);

            //SP Should be unique
            var duplicateCodeExist = _alertTemplateRepository.GetFirstOrDefault(x => x.Code.Equals(model.Code) && x.Id != model.Id);

            if (duplicateCodeExist != null) return null;


            using (var trans = _alertTemplateRepository.GetTransaction())
            {
                try
                {
                    var alertTemplate = _alertTemplateRepository.Query(x => x.Id == model.Id).AsNoTracking().FirstOrDefault();


                    _alertTemplateRepository.UpdateRelatedEntity(entity);

                    _alertTemplateRepository.SaveChanges(UserName);

                    //delete other entity
                    if (alertTemplate.CommunicationChannelSMSId.HasValue && alertTemplate.CommunicationChannelSMSId != entity.CommunicationChannelSMSId)
                        DeleteSMS((long)alertTemplate.CommunicationChannelSMSId);

                    if (alertTemplate.CommunicationChannelEmailId.HasValue && alertTemplate.CommunicationChannelEmailId != entity.CommunicationChannelEmailId)
                        DeleteEmail((long)alertTemplate.CommunicationChannelEmailId);

                    if (alertTemplate.CommunicationChannelVIBERId.HasValue && alertTemplate.CommunicationChannelVIBERId != entity.CommunicationChannelVIBERId) 
                        DeleteVIBER((long)alertTemplate.CommunicationChannelVIBERId);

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

        /// <summary>
        /// GetAllContactTypes
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommunicationChannelModel>> GetCommunicationChannels()
        {
            var result = await _communicationChannelRepository.Query().ToListAsync();
            return result.Select(x => _mapper.Map<CommunicationChannelModel>(x)).ToList();
        }

        /// <summary>
        /// GetAllContactTypes
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommunicationChannelDynamicFieldModel>> GetCommunicationChannelDynamicFields()
        {
            var result = await _communicationChannelDynamicFieldRepository.Query().ToListAsync();
            return result.Select(x => _mapper.Map<CommunicationChannelDynamicFieldModel>(x)).ToList();
        }

        /// <summary>
        /// DeleteById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string DeleteById(long id)
        {
            var entity = _alertTemplateRepository.Query(x => x.Id == id)
                                                .Include(x => x.NotificationAlertTemplate)
                                                .Include(x => x.ReminderAlertTemplate).FirstOrDefault();

            if(entity.IsDefaultTemplate || entity.NotificationAlertTemplate.Count > 0 || entity.ReminderAlertTemplate.Count > 0)
                return MsgKeys.DefaultOrAssociatedTemplateNotDeleted;

            if (entity == null) return MsgKeys.ObjectNotExists;

            entity.IsActive = false;
            _alertTemplateRepository.SaveChanges(UserName);

            return MsgKeys.DeletedSuccessfully;
        }


        /// <summary>
        /// Endpoint to delete bulk of Global messages records. 
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Success message or Invalid inputs</returns>
        public async Task<CustomDeleteResponse> BulkDelete(CustomBulkDeleteModel model)
        {
            var query = _alertTemplateRepository.Query(x => model.Ids.Contains(x.Id))
                                                .Include(x => x.NotificationAlertTemplate)
                                                .Include(x => x.ReminderAlertTemplate);

            var list = (await query.ToListAsync()).FindAll(x => !x.IsDefaultTemplate && x.NotificationAlertTemplate.Count == 0 && x.ReminderAlertTemplate.Count == 0);

            return MultiDelete(model.Ids.Length, list);
        }

        /// <summary>
        /// Delete multiple records given in the list.
        /// </summary>
        /// <param name="total"></param>
        /// <param name="list"></param>
        /// <returns>Number of records deleted and Ids of that record in Response body.</returns>
        private CustomDeleteResponse MultiDelete(int total, List<AlertTemplateEntity> list)
        {
            if (list.Count > 0)
            {
                list.ForEach(x => x.IsActive = false);

                _alertTemplateRepository.SaveChanges(UserName);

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
            var result = _alertTemplateRepository.Get(_alertTemplateRepository.Query(),
                                                        filterExpression,
                                                        x => x.NotificationAlertTemplate,
                                                        x => x.ReminderAlertTemplate);

            return MultiDelete(result.Count, result.List.FindAll(x => !x.IsDefaultTemplate && x.NotificationAlertTemplate.Count == 0 && x.ReminderAlertTemplate.Count == 0));
        }

        /// <summary>
        /// Adds the ContactTypes
        /// </summary>
        private void DeleteEmail(long id)
        {
            _communicationChannelEmailRepository.Delete(id, false);
            // Save changes
            _communicationChannelEmailRepository.SaveChanges(UserName);

        }

        /// <summary>
        /// Adds the ContactTypes
        /// </summary>
        private void DeleteSMS(long id)
        {
            _communicationChannelSMSRepository.Delete(id, false);
            // Save changes
            _communicationChannelSMSRepository.SaveChanges(UserName);

        }
        /// <summary>
        /// Adds the ContactTypes
        /// </summary>
        private void DeleteVIBER(long id)
        {
            _communicationChannelVIBERRepository.Delete(id, false);
            // Save changes
            _communicationChannelVIBERRepository.SaveChanges(UserName);

        }
    }
}
