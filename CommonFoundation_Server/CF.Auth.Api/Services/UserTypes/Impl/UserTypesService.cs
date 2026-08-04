using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Models.Privileges;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.UserTypes.Impl
{
    /// <summary>
    /// The user types service.
    /// </summary>
    public class UserTypesService : IUserTypesService
    {
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly IRepository<UserTypeEntity> _repository;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserTypesService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="logger">The logger.</param>
        public UserTypesService(CFDbContext context,
            IMapper mapper,
            IEventSender sender,
            ILogger<UserTypesService> logger)
        {
            _repository = new GenericRepository<UserTypeEntity>(context);

            ((GenericRepository<UserTypeEntity>)_repository).AfterSave = (logs) =>
            {
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
            };

            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// Get all user types with pagination.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        public PagedResult<UserTypeModel> GetAll(QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get User Types Called with params: {QueryStringParams}", queryStringParams);
            try
            {
                QueryResult<UserTypeEntity> queryResult = _repository.Get(
                        queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber);

                int total = queryResult.Count;
                IEnumerable<UserTypeEntity> list = queryResult.List;

                return new PagedResult<UserTypeModel>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x => _mapper.Map<UserTypeModel>(x)).ToList(),
                         queryStringParams.PageSize
                     );
            }
            catch (ArgumentException e)
            {
                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// Get all active user types.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        public async Task<List<UserTypeModel>> GetActive()
        {
            var result = await _repository.GetAllActiveAsync("Name");
            return result.List.Select(x => _mapper.Map<UserTypeModel>(x)).ToList();
        }

        /// <summary>
        /// Gets the user type.
        /// </summary>
        /// <param name="id">The id of the required user type.</param>
        /// <returns>The user type model.</returns>
        public async Task<UserTypeModel> Get(int id)
        {
            var entity = await _repository.GetById(id);

            if (entity == null) return null;

            return _mapper.Map<UserTypeModel>(entity);
        }
    }
}
