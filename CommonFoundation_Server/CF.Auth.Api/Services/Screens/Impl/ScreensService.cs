using AutoMapper;
using CF.Auth.Api.Models;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Entities.AppContainer;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Helpers;
using CF.User.Api.Controllers.v1;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.Screens.Impl
{
    /// <summary>
    /// The Screen service implementation
    /// </summary>
    public class ScreensService : BaseService, IScreensService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRepository<ScreenEntity> _repository;
        private readonly IRepository<ApplicationEntity> _applicationRepository;


        private readonly IRepository<ScreenElementEntity> _repositoryForElements;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScreensService"/> class.
        /// </summary>
        public ScreensService(CFDbContext context, IMapper mapper, ILogger<UsersController> logger,
            IEventSender sender, IHttpContextAccessor httpContext) : base(httpContext)
        {
            _repository = new GenericRepository<ScreenEntity>(context);
            _applicationRepository = new GenericRepository<ApplicationEntity>(context);

            _repositoryForElements = new GenericRepository<ScreenElementEntity>(context);

            ((GenericRepository<ApplicationEntity>)_applicationRepository).AfterSave =
            ((GenericRepository<ScreenEntity>)_repository).AfterSave =
            ((GenericRepository<ScreenElementEntity>)_repositoryForElements).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _logger = logger;
            _mapper = mapper;
        }

        /// <summary>
        /// Get All Screens.
        /// </summary>
        /// <param name="queryStringParams">Optional QueryStringParams (from request query string) for filtering, ordering and paging of data</param>
        /// <returns>A list of screen model.</returns>
        public PagedResult<ScreensModel> GetScreens(QueryStringParams? queryStringParams)
        {
            try
            {
                QueryResult<ScreenEntity> queryResult = _repository.Get(
                        queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber);

                int total = queryResult.Count;
                IEnumerable<ScreenEntity> list = queryResult.List;

                return new PagedResult<ScreensModel>(
                            total,
                            queryStringParams.PageNumber,
                            list.Select(x => _mapper.Map<ScreensModel>(x)).ToList(),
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
        /// Get All Screens.
        /// </summary>
        /// <returns>List of screens model.</returns>
        public async Task<IEnumerable<ScreensModel>> GetAllScreens()
        {
            var result = await _repository.GetAllActiveAsync("ScreenName");
            return result.List.Select(x => _mapper.Map<ScreensModel>(x)).ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public  List<AllPrivilegesModel> GetAllPrivileges()
        {
            //Getting all application with allowed screens.
            var result = _applicationRepository.Query()
                                             .Include(x =>x.Screens.Where(x => x.IsActive==true))
                                             .ToList();

            //Return map list
            return _mapper.Map<List<AllPrivilegesModel>>(result);
        }

        /// <summary>
        /// Get specific screen by its Id.
        /// </summary>
        /// <param name="id">Id of the required screen</param>
        /// <returns>Screens model.</returns>
        public async Task<ScreensModel> GetScreen(int id)
        {
            ScreenEntity objFromDB = await _repository.GetById(id);

            if (objFromDB == null)
            {
                return null;
            }

            return _mapper.Map<ScreensModel>(objFromDB);
        }

        /// <summary>
        /// Get List of Screen Elements by its ScreenId.
        /// </summary>
        /// <param name="screenId">Id of the screen.</param>
        /// <returns>List of screen elements.</returns>
        public async Task<IEnumerable<ScreenElementModel>> GetElementsByScreenId(int screenId)
        {
            var list = _repositoryForElements.Query()
                .Where(q => q.ScreenId == screenId)
                .OrderBy(x => x.ScreenElementName)
                .ToList();

            await Task.CompletedTask;
            return list.Select(x => _mapper.Map<ScreenElementModel>(x)).ToList();
        }

        /// <summary>
        /// Creates new screen.
        /// </summary>
        /// <param name="model">The screens model.</param>
        /// <returns>An object of newly created screen model.</returns>
        public ScreensModel PostScreen(ScreensModel model)
        {
            ScreenEntity scr = _mapper.Map<ScreenEntity>(model);

            _repository.Insert(scr);
            _repository.SaveChanges(UserName);

            _logger.LogInformation("Screen inserted with id: {ScreenEntityId}", scr.Id);

            return _mapper.Map<ScreensModel>(scr);
        }

        /// <summary>
        /// Updates the screen.
        /// </summary>
        /// <param name="id">id of screen that is being updated.</param>
        /// <param name="model">The screens model.</param>
        /// <returns>An object of updated screen model.</returns>
        public ScreensModel PutScreen(int id, ScreensModel model)
        {
            var entity = _mapper.Map<ScreenEntity>(model);

            _repository.Update(entity);
            _repository.SaveChanges(UserName);

            _logger.LogInformation("Screen updated with id: {ScreenEntityId}", entity.Id);

            return model;
        }

        /// <summary>
        /// Creates multiple screens.
        /// </summary>
        /// <param name="screenNames">The list of screen names that needs to be created.</param>
        /// <returns>A success or failure message.</returns>
        public string PostAll(List<string> screenNames)
        {
            foreach (var name in screenNames)
            {
                _repository.Insert(new ScreenEntity { ScreenName = name });
            }
            _repository.SaveChanges(UserName);

            return MsgKeys.CreatedSuccessfully;
        }

    }
}
