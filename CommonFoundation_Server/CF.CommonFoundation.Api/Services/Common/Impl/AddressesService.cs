using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services.Common.Impl
{
    /// <summary>
    /// The Addresss service implementation
    /// </summary>
    public class AddressesService : BaseService, IAddressesService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRepository<AddressEntity> _repository;
        
        /// <summary>
        /// Initializes a new instance of the <see cref="AddressesService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="httpContext"></param>
        /// <param name="sender">The sender.</param>
        public AddressesService(CFDbContext context,
            IMapper mapper,
            ILogger<AddressesService> logger,
            IHttpContextAccessor httpContext,
            IEventSender sender) : base(httpContext)
        {
            _repository = new GenericRepository<AddressEntity>(context);

            ((GenericRepository<AddressEntity>)_repository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _logger = logger;
            _mapper = mapper;
        }

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        public async Task<PagedResult<AddressModel>> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get all addresses Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<AddressModel> result = null;
            try
            {
                QueryResult<AddressEntity> queryResult = _repository.Get(
                        queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber,
                        x => x.City,
                        x => x.City.Country);

                int total = queryResult.Count;
                IEnumerable<AddressEntity> list = queryResult.List;

                result = new PagedResult<AddressModel>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x => _mapper.Map<AddressModel>(x)).ToList(),
                         queryStringParams.PageSize
                     );
            }
            catch (ArgumentException e)
            {
                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
            await Task.CompletedTask;
            return result;
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An list of all active addresses.</returns>
        public async Task<IEnumerable<AddressModel>> GetActive()
        {
            var result = await _repository.GetAllActiveAsync("Id desc", x => x.City);
            return result.List.Select(x => _mapper.Map<AddressModel>(x)).ToList();
        }

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A address Model.</returns>
        public async Task<AddressModel> Get(int id)
        {
            AddressEntity entity = await _repository.GetById(id);
            if (entity is null)
            {
                return null;
            }
            return _mapper.Map<AddressModel>(entity);
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult.</returns>
        /// <returns>An null if input parameters are not valid.</returns>
        public AddressModel Post(AddressModel model)
        {
            var entity = _mapper.Map<AddressEntity>(model);

            _repository.Insert(entity);
            _repository.SaveChanges(UserName);

            _logger.LogInformation("{AddressEntity} inserted with id: {AddressEntityId}", nameof(AddressEntity), entity.Id);

            return _mapper.Map<AddressModel>(entity);
        }

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        /// <returns>Null if input parameters are invalid.</returns>
        public async Task<AddressModel> Put(int id, AddressModel model)
        {
            var entity = _mapper.Map<AddressEntity>(model);
            if (id != entity.Id)
            {
                return null;
            }
            _repository.Update(entity);
            _repository.SaveChanges(UserName);

            _logger.LogInformation("{AddressEntity} updated with id: {AddressEntityId}", nameof(AddressEntity), entity.Id);

            return (_mapper.Map<AddressModel>(await _repository.GetById(id)));
        }

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        public async Task<string> Delete(int id)
        {
            var entity = await _repository.GetById(id);
            if (entity == null) return MsgKeys.ObjectNotExists;

            _repository.Delete(id);
            _repository.SaveChanges(UserName);

            _logger.LogInformation("{AddressEntity} deleted with id: {AddressEntityId}", nameof(AddressEntity), entity.Id);

            return MsgKeys.DeletedSuccessfully;
        }

        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Success or failure code with respective message.</returns>
        public string BulkDelete(BulkDeleteModel model)
        {
            _repository.Delete(model.Ids);
            _repository.SaveChanges(UserName);

            return MsgKeys.DeletedSuccessfully;
        }

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        public string DeleteAll(QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Delete all addresses called with params: {QueryStringParams}", queryStringParams);

            _repository.Delete(queryStringParams.FilterExpression);
            _repository.SaveChanges(UserName);

            return MsgKeys.DeletedSuccessfully;
        }
    }
}
