using AutoMapper;
using CF.Auth.Api.Services.impl;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Models.Privileges;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.RoleScreens.Impl
{
    /// <summary>
    /// The Role Screen service implementation
    /// </summary>
    public class RoleScreensService : BaseService, IRoleScreensService
    {
        private readonly IMapper _mapper;
        private readonly ILogger<RoleScreensService> _logger;
        private readonly IRepository<RoleScreenEntity> _roleScreensRepository;
        private readonly IRepository<ScreenEntity> _screensRepository;

        private readonly IRepository<RoleScreenElementEntity> _roleElementsRepository;
        private readonly IRepository<ScreenElementEntity> _screenElementsRepository;
        private readonly PrivilegesModelFactory _factory;

        /// <summary>
        /// Initializes a new instance of the <see cref="RoleScreensService"/> class.
        /// </summary>
        /// <param name="context">Instance of <see cref="CFDbContext"/> will be injected</param>
        /// <param name="mapper">Instance of <see cref="IMapper"/> will be injected</param>
        /// <param name="sender">Instance of <see cref="IEventSender"/> will be injected</param>
        /// <param name="httpContext"></param>
        /// <param name="logger"></param>
        public RoleScreensService(CFDbContext context,
            IMapper mapper,
            IEventSender sender,
            IHttpContextAccessor httpContext,
            ILogger<RoleScreensService> logger) : base(httpContext)
        {
            _roleScreensRepository = new GenericRepository<RoleScreenEntity>(context);
            _screensRepository = new GenericRepository<ScreenEntity>(context);

            _roleElementsRepository = new GenericRepository<RoleScreenElementEntity>(context);
            _screenElementsRepository = new GenericRepository<ScreenElementEntity>(context);

            ((GenericRepository<ScreenElementEntity>)_screenElementsRepository).AfterSave =
            ((GenericRepository<RoleScreenEntity>)_roleScreensRepository).AfterSave =
            ((GenericRepository<RoleScreenElementEntity>)_roleElementsRepository).AfterSave = (logs) =>
            {
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
            };

            _mapper = mapper;
            _logger = logger;
            _factory = new PrivilegesModelFactory(mapper);
        }

        /// <summary>
        /// Gets list of role screens in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string parameters.</param>
        /// <returns>List of role screen Models.</returns>
        public PagedResult<RoleScreenModel> GetAll(QueryStringParams? queryStringParams)
        {
            try
            {
                var queryResult = _roleScreensRepository.Get(
                        queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber);

                int total = queryResult.Count;
                var list = queryResult.List;

                return new PagedResult<RoleScreenModel>(
                        total,
                        queryStringParams.PageNumber,
                        list.Select(x => _mapper.Map<RoleScreenModel>(x)).ToList(),
                        queryStringParams.PageSize
                    );
            }
            catch (ArgumentException e)
            {
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// All active role screens.
        /// </summary>
        /// <returns>A list of role screens.</returns>
        public async Task<IEnumerable<RoleScreenModel>> GetActive()
        {
            var result = await _roleScreensRepository.GetAllActiveAsync("Id desc");
            return result.List.Select(x => _mapper.Map<RoleScreenModel>(x)).ToList();
        }

        /// <summary>
        /// Get List of RoleScreenModel by specific role id.
        /// </summary>
        /// <param name="roleId">User's Role Id on the basis of which RoleScreenModels are required.</param>
        /// <returns>A list of RoleScreenModel by specific role id.</returns>
        public async Task<IEnumerable<RoleScreenModel>> GetScreensByRoleId(int roleId)
        {
            var query = _roleScreensRepository
                .Query(r => r.RoleId == roleId)
                .Include(x => x.Screen)
                    .ThenInclude(x => x.Application);

            var list = await query.ToListAsync();

            return list.Select(x => _factory.Build(x)).ToList();
        }

        /// <summary>
        /// Get List of RoleScreenElementModel by specific role id.
        /// </summary>
        /// <param name="roleId">User's Role Id on the basis of which RoleScreenElementModels are required.</param>
        /// <returns>List of role screen elements.</returns>
        public async Task<IEnumerable<RoleScreenElementModel>> GetElementsByRoleId(int roleId)
        {
            IQueryable<RoleScreenElementEntity> q = _roleElementsRepository
                .Query(r => r.RoleId == roleId)
                .Include(x => x.ScreenElement);

            IEnumerable<RoleScreenElementEntity> list = await q.ToListAsync();

            return list.Select(x => _factory.Build(x)).ToList();
        }

        /// <summary>
        /// Get List of RoleScreenElementModel by specific role id and screen id.
        /// </summary>
        /// <param name="roleId">User's Role Id on the basis of which RoleScreenElementModels are required.</param>
        /// <param name="screenId">Screen Id on the basis of which RoleScreenElementModels are required.</param>
        /// <returns>List of role screen element Models.</returns>
        public async Task<IEnumerable<RoleScreenElementModel>> GetElementsByRoleAndScreenId(int roleId, int screenId)
        {
            IQueryable<RoleScreenElementEntity> q = _roleElementsRepository
                .Query(r => r.RoleId == roleId && r.ScreenElement.ScreenId == screenId)
                .Include(x => x.ScreenElement);

            IEnumerable<RoleScreenElementEntity> list = await q.ToListAsync();

            return list.Select(x => _factory.Build(x)).ToList();
        }

        /// <summary>
        /// Adds New RoleScreen.
        /// </summary>
        /// <param name="model">Role screen model.</param>
        /// <returns>If Successfull returns the RoleScreenModel object.</returns>
        public async Task<object> PostRoleScreen(RoleScreenModel model)
        {
            // Checking if the passed Model is valid
            RoleScreenEntity roleScreen = _mapper.Map<RoleScreenEntity>(model);
            roleScreen.IsActive = true;

            _roleScreensRepository.Insert(roleScreen);
            _roleScreensRepository.SaveChanges(UserName);

            IQueryable<RoleScreenEntity> q = _roleScreensRepository
                .Query(r => r.Id == roleScreen.Id)
                .Include(x => x.Screen);

            RoleScreenEntity objFromDB = await q.FirstOrDefaultAsync();

            return _factory.Build(objFromDB);
        }

        /// <summary>
        /// Adds New RoleScreen privileges information for the role after deleting old ones.
        /// </summary>
        /// <param name="roleId">role id of the role for which privileges are being updated.</param>
        /// <param name="models">Fields wrapped in RoleScreenModel List which are to be inserted.</param>
        /// <param name="allowedApplicationIds"></param>
        /// <returns>If Successfull returns success message.</returns>
        public async Task<string> BulkInsert(int roleId, List<PrivilegesModel> models, List<int> allowedApplicationIds)
        {
            await using var trans = _roleScreensRepository.GetTransaction();
            try
            {
                _roleScreensRepository.Delete(x => x.RoleId == roleId);

                //Getting all screens from screens table.
                var screens = _screensRepository.Query().ToList();

                foreach (PrivilegesModel model in models)
                {

                    //Checking if allowed application ids contain application id of that screen.
                    if(allowedApplicationIds.Contains(screens.FirstOrDefault(x => x.Id == model.ScreenId).ApplicationId))
                        _roleScreensRepository.Insert(new RoleScreenEntity
                        {
                            RoleId = roleId,
                            Privilege = model.ScreenPriviliges,
                            ScreenId = model.ScreenId
                        });
                }
                _roleScreensRepository.SaveChanges(UserName);

                // Commit transaction
                await trans.CommitAsync();

                return MsgKeys.UpdatedSuccessfully;
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Show Error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// Adds New RoleScreenElement
        /// </summary>
        /// <param name="model">Fields wrapped in RoleScreenElementModel which are to be inserted.</param>
        /// <returns>If Successful returns the RoleScreenElementModel object</returns>
        public async Task<string> PostRoleScreenElement(RoleScreenElementModel model)
        {
            var entity = await _roleElementsRepository
                .Query(x => x.RoleId == model.RoleId && x.ScreenElementId == model.ScreenElementId)
                .FirstOrDefaultAsync();

            if (entity != null)
            {
                entity.Privilege = model.Priviliges;
                entity.IsActive = true;
                _roleElementsRepository.Update(entity);
            }
            else
            {
                var element = _mapper.Map<RoleScreenElementEntity>(model);
                element.IsActive = true;
                _roleElementsRepository.Insert(element);
            }

            _roleElementsRepository.SaveChanges(UserName);

            return MsgKeys.UpdatedSuccessfully;
        }

        /// <summary>
        /// Adds New RoleScreenElement privileges information for the role after deleting old ones.
        /// </summary>
        /// <param name="roleId">Role id of the role for which privileges are being updated.</param>
        /// <param name="screenId">Screen id of the elements for which privileges are being updated.</param>
        /// <param name="models">Fields wrapped in RoleScreenElementModel List which are to be inserted.</param>
        /// <returns>If Successfull returns success message.</returns>
        public async Task<string> BulkInsertElements(int roleId, int screenId, List<RoleScreenElementModel> models)
        {
            // Check if elements in posted model belongs to selected screen
            var list = await _screenElementsRepository.Query(x => x.ScreenId == screenId).ToListAsync();

            using (var trans = _roleElementsRepository.GetTransaction())
            {
                try
                {
                    _roleElementsRepository.Delete(x => x.RoleId == roleId && x.ScreenElement.ScreenId == screenId);
                    foreach (RoleScreenElementModel model in models)
                    {
                        // Check if elements in posted model belongs to selected screen
                        if (list.Exists(x => x.Id == model.ScreenElementId))
                        {
                            _roleElementsRepository.Insert(_mapper.Map<RoleScreenElementEntity>(model));
                        }
                        else
                        {
                            throw new Exception(MsgKeys.InvalidInputParameters);
                        }
                    }
                    _roleElementsRepository.SaveChanges(UserName);

                    // Commit transaction
                    await trans.CommitAsync();

                    return MsgKeys.UpdatedSuccessfully;
                }
                catch (Exception e)
                {
                    // Rollback transaction
                    await trans.RollbackAsync();

                   _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                    throw;
                }
            }
        }

     
    }
}
