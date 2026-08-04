using AutoMapper;
using CF.Auth.Api.Models;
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
using CF.User.Api.Controllers.v1;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.ScreenElements.Impl
{
    /// <summary>
    /// The Screen elements service implementation
    /// </summary>
    public class ScreenElementsService : BaseService, IScreenElementsService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRepository<ScreenElementEntity> _repository;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScreenElementsController"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="httpContext"></param>
        public ScreenElementsService(CFDbContext context, IMapper mapper, ILogger<UsersController> logger,
            IEventSender sender, IHttpContextAccessor httpContext) : base(httpContext)
        {
            _repository = new GenericRepository<ScreenElementEntity>(context);

            ((GenericRepository<ScreenElementEntity>)_repository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _logger = logger;
            _mapper = mapper;
        }

        /// <summary>
        /// Gets the screen elements by query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string parameters.</param>
        /// <returns>A list of screen elements.</returns>
        public PagedResult<ScreenElementModel> GetScreenElements(QueryStringParams? queryStringParams)
        {
            PagedResult<ScreenElementModel> result = null;
            try
            {
                var queryResult = _repository.Get(
                        queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber);

                int total = queryResult.Count;
                var list = queryResult.List;

                result = new PagedResult<ScreenElementModel>(
                        total,
                        queryStringParams.PageNumber,
                        list.Select(x => _mapper.Map<ScreenElementModel>(x)).ToList(),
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
        /// Get all active screen elements.
        /// </summary>
        /// <returns>List of active screen elements.</returns>
        public async Task<IEnumerable<ScreenElementModel>> GetAllScreenElements()
        {
            var result = await _repository.GetAllActiveAsync("ScreenElementName");
            return result.List.Select(x => _mapper.Map<ScreenElementModel>(x)).ToList();
        }

        /// <summary>
        /// Gets the specified screen element.
        /// </summary>
        /// <param name="id">The id of the required screen element.</param>
        /// <returns>The required screen element model object.</returns>
        public async Task<ScreenElementModel> GetScreenElement(int id)
        {
            var objFromDB = await _repository.GetById(id);

            if (objFromDB == null)
            {
                return null;
            }

            return _mapper.Map<ScreenElementModel>(objFromDB);
        }

        /// <summary>
        /// Creates new screen element.
        /// </summary>
        /// <param name="model">The screen element model.</param>
        /// <returns>A newly created screen element object.</returns>
        public ScreenElementModel PostScreenElement(ScreenElementModel model)
        {
            var entity = _mapper.Map<ScreenElementEntity>(model);

            _repository.Insert(entity);
            _repository.SaveChanges(UserName);

            _logger.LogInformation("Screen Element inserted with id: {ScreenElementId}", entity.Id);

            return _mapper.Map<ScreenElementModel>(entity);
        }

        /// <summary>
        /// Updates the screen element.
        /// </summary>
        /// <param name="id">The id of the screen element to be updated.</param>
        /// <param name="model">The screen element model.</param>
        /// <returns>The object of updated screen element model.</returns>
        public ScreenElementModel PutScreenElement(int id, ScreenElementModel model)
        {
            var entity = _mapper.Map<ScreenElementEntity>(model);

            _repository.Update(entity);
            _repository.SaveChanges(UserName);

            _logger.LogInformation("Screen Element updated with id: {ScreenElementId}", entity.Id);

            return model;
        }

        /// <summary>
        /// Creates new screen elements of a particular screen.
        /// </summary>
        /// <param name="screenId">The screen id to which new screen elements will be associated.</param>
        /// <param name="screenElementNames">List of screen element names.</param>
        /// <returns>A success or failure message.</returns>
        public string PostAll(int screenId, List<string> screenElementNames)
        {
            foreach (var name in screenElementNames)
            {
                _repository.Insert(new ScreenElementEntity { ScreenId = screenId, ScreenElementName = name });
            }
            _repository.SaveChanges(UserName);

            return MsgKeys.CreatedSuccessfully;
        }
    }
}
