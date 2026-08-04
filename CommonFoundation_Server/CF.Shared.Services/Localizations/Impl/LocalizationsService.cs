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
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.Shared.Services.Localizations.Impl
{
    public class LocalizationsService : BaseService, ILocalizationsService
    {
        private readonly ILogger _logger;

        protected readonly IMapper _mapper;
        private readonly IRepository<LocalizationEntity> _repository;

        /// <summary>
        /// LocalizationsService
        /// </summary>
        /// <param name="mapper"></param>
        /// <param name="context"></param>
        /// <param name="sender"></param>
        /// <param name="logger"></param>
        /// <param name="httpContext"></param>
        public LocalizationsService(IMapper mapper,
            CFDbContext context,
            IEventSender sender,
            ILogger<LocalizationsService> logger,
            IHttpContextAccessor httpContext) : base(httpContext)
        {
            _mapper = mapper;
            _logger = logger;
            _repository = new GenericRepository<LocalizationEntity>(context);

            ((GenericRepository<LocalizationEntity>)_repository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
        }

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>PagedResult of Localization Model</returns>
        public PagedResult<LocalizationModel> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get all holiday profiles Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<LocalizationModel> result = null;
            try
            {
                QueryResult<LocalizationEntity> queryResult = _repository.Get(
                                                                queryStringParams.FilterExpression,
                                                                queryStringParams.OrderBy,
                                                                queryStringParams.PageSize,
                                                                queryStringParams.PageNumber,
                                                                x => x.Screen);

                int total = queryResult.Count;
                IEnumerable<LocalizationEntity> list = queryResult.List;

                result = new PagedResult<LocalizationModel>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x => 
                         {
                             var model = _mapper.Map<LocalizationModel>(x);
                             if (model.Screen == null)
                                 model.Screen = new();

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
        /// <returns>An list of all active Localization models.</returns>
        public async Task<List<LocalizationModel>> GetActive()
        {
            var model = new LocalizationModel();
            var result = await _repository.GetAllActiveAsync(nameof(model.English));
            return result.List.Select(x => _mapper.Map<LocalizationModel>(x)).ToList();
        }

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        /// <returns>Null, if not found.</returns>
        public async Task<LocalizationModel> Get(int id)
        {
            var query = _repository.Query(x => x.Id == id).Include(x => x.Screen);

            var entity = await query.FirstOrDefaultAsync();

            if (entity == null) return null;

            return _mapper.Map<LocalizationModel>(entity);
        }

        /// <summary>
        /// Adds new key in localization data
        /// </summary>
        /// <param name="key">The key required to be added</param>
        /// <param name="value">The value required to be added</param>
        /// <param name="screenId">The screen id</param>
        /// <returns>Task</returns>
        public void UpsertKey(string key, string value, int screenId)
        {
            Post(new LocalizationModel
            {
                ScreenId = screenId,
                Key = ILocalizationsService.CreateUniqueKey(key, screenId),
                English = value,
                IsConfigurationalData = true,
            });
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An LocalizationModel.</returns>
        public LocalizationModel Post(LocalizationModel model)
        {
            // Check if translation exist then no need to add new only update.
            var entity = _repository.GetFirstOrDefault(x => x.ScreenId == model.ScreenId && x.Key.Equals(model.Key));

            // If Record exists update only
            if (entity != null) 
            {
                entity.English = model.English;
            }
            else // Record does not exists insert new record
            {
                entity = _mapper.Map<LocalizationEntity>(model);
                _repository.Insert(entity);
            }

            // Save changes
            _repository.SaveChanges(UserName);

            // return model
            return _mapper.Map<LocalizationModel>(entity);
        }

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>String reponse.</returns>
        public LocalizationModel Put(LocalizationModel model)
        {
            var entity = _mapper.Map<LocalizationEntity>(model);

            _repository.Update(entity);
            _repository.SaveChanges(UserName);

            return _mapper.Map<LocalizationModel>(entity);
        }

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        public string Delete(int id)
        {
            var query = _repository.Query(x => x.Id == id);

            var entity = query.FirstOrDefault();

            if (entity == null) return MsgKeys.ObjectNotExists;

            entity.IsActive = false;
            _repository.SaveChanges(UserName);

            return MsgKeys.DeletedSuccessfully;
        }

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        public DeleteResponse DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Delete all holiday profiles called with params: {QueryStringParams}", queryStringParams);

            var result = _repository.Get(_repository.Query(),
                                                    queryStringParams.FilterExpression);

            var total = result.Count;

            return MultiDelete(total, result.List);
        }

        /// <summary>
        /// Gets the delete response.
        /// </summary>
        /// <param name="total">The total items required to be deleted.</param>
        /// <param name="list">The list of items to be deleted.</param>
        /// <returns>An DeleteResponse.</returns>
        /// <returns>Null, if the list is empty.</returns>
        private DeleteResponse MultiDelete(int total, List<LocalizationEntity> list)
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
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Success or failure code with respective message.</returns>
        /// <returns>Null if the model state is invalid</returns>
        public async Task<DeleteResponse> BulkDelete(BulkDeleteModel model)
        {
            var query = _repository.Query(x => model.Ids.Contains(x.Id));

            var list = await query.ToListAsync();

            return MultiDelete(model.Ids.Count(), list);
        }
    }
}
