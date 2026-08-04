using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.Domain.Core.Repository.Impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.Shared.Services.Constants;
using CF.Shared.Services.Helpers;
using CF.Shared.Services.Localizations;
using CF.TotalCare.Api.Controllers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.AlertHistory.Impl
{
    public class AlertHistory: BaseService, IAlertHistory
    {
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly ICustomEntityRepository<AlertHistoryEntity> _alertHistoryRepository;
        private readonly ICustomRepository<AlertHistoryStatusEntity> _alertHistoryStatusRepository;


        public AlertHistory(IMapper mapper,
                            IEventSender sender,
                            TotalCareContext context,
                            ILogger<AlertHistory> logger,
                            IHttpContextAccessor httpContext) : base(httpContext)
        {
            _alertHistoryRepository = new CustomEntityRepository<AlertHistoryEntity>(context);
            _alertHistoryStatusRepository = new CustomRepository<AlertHistoryStatusEntity>(context);

            ((CustomEntityRepository<AlertHistoryEntity>)_alertHistoryRepository).AfterSave = (logs) =>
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
        public PagedResult<AlertHistoryModel> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get Contacts Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<AlertHistoryModel> result = null;
            try
            {
                QueryResult<AlertHistoryEntity> queryResult = _alertHistoryRepository.Get(queryStringParams.FilterExpression,
                                                    queryStringParams.OrderBy,
                                                    queryStringParams.PageSize,
                                                    queryStringParams.PageNumber,
                                                    x => x.GlobalMessage,
                                                    x => x.Alert,
                                                    x => x.AlertType,
                                                    x => x.CommunicationChannel,
                                                    x => x.AlertHistoryStatus);

                int total = queryResult.Count;
                IEnumerable<AlertHistoryEntity> list = queryResult.List;

                result = new PagedResult<AlertHistoryModel>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x =>
                         {
                             var model = _mapper.Map<AlertHistoryModel>(x);
                             model.GlobalMessage.Description = ILocalizationsService.CreateUniqueKey(x.GlobalMessage.Id.ToString(), ScreenIds.GlobalMessagesScreenId);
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

        public void Update(AlertHistoryacknowledgementModel model)
        {

            using var trans = _alertHistoryRepository.GetTransaction();
            try
            {
                var entity = _alertHistoryRepository.Query(x => x.Id == model.AlertHistoryId).FirstOrDefault();
                if(entity != null)
                {
                    entity.AlertHistoryStatusId = model.Status;
                    _alertHistoryRepository.Update(entity);
                    _alertHistoryRepository.SaveChanges("System");
                }

                // Commit transaction
                trans.Commit();
            }
            catch
            {
                // Rollback transaction
                trans.Rollback();

                // Rethrow exception
                throw;
            }

        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>List of Organization Model</returns>
        public List<IdNameModelBase> GetStatuses()
        {
            var result = _alertHistoryStatusRepository.Get().List;

            var temp = result.Select(x =>
            {
                var model = _mapper.Map<IdNameModelBase>(x);

                return model;
            }).ToList();

            return temp;
        }
    }
}
