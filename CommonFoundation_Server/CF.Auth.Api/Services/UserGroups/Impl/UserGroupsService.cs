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

namespace CF.Auth.Api.Services.impl
{
    /// <summary>
    /// The User Group service implementation
    /// </summary>
    public class UserGroupsService : BaseService, IUserGroupsService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRepository<UserGroupEntity> _repository;
        private readonly IRepository<UserGroupUserEntity> _userGroupUserRepository;
        private readonly IRepository<UserGroupServicePointGroupEntity> _userGroupServicePointGroupRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserGroupsService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="httpContext"></param>
        /// <param name="sender">The sender.</param>
        public UserGroupsService(CFDbContext context, IMapper mapper,
            ILogger<UserGroupsService> logger, IHttpContextAccessor httpContext,
            IEventSender sender) : base(httpContext)
        {
            _repository = new GenericRepository<UserGroupEntity>(context);
            _userGroupUserRepository = new GenericRepository<UserGroupUserEntity>(context);
            _userGroupServicePointGroupRepository = new GenericRepository<UserGroupServicePointGroupEntity>(context);

            ((GenericRepository<UserGroupServicePointGroupEntity>)_userGroupServicePointGroupRepository).AfterSave =
            ((GenericRepository<UserGroupUserEntity>)_userGroupUserRepository).AfterSave =
            ((GenericRepository<UserGroupEntity>)_repository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _logger = logger;
            _mapper = mapper;
        }
        /// <summary>
        /// Gets all user groups w.r.t to criteria provided in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string parameters object.</param>
        /// <returns>The result containing list of user groups.</returns>
        public PagedResult<UserGroupModel> GetAll([FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get User Groups Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<UserGroupModel> result = null;
            try
            {
                QueryResult<UserGroupEntity> queryResult = _repository.Get(
                        queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber);

                int total = queryResult.Count;
                IEnumerable<UserGroupEntity> list = queryResult.List;

                result = new PagedResult<UserGroupModel>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x => _mapper.Map<UserGroupModel>(x)).ToList(),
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
        /// Get all active user groups.
        /// </summary>
        /// <returns>The list of acitve user groups.</returns>
        public async Task<IEnumerable<UserGroupModel>> GetActive()
        {
            var result = await _repository.GetAllActiveAsync("Name");
            return result.List.Select(x => _mapper.Map<UserGroupModel>(x)).ToList();
        }

        /// <summary>
        /// Gets the specific user group by its id.
        /// </summary>
        /// <param name="id">The id of the required user group.</param>
        /// <returns>The User group model.</returns>
        public async Task<UserGroupModel> Get(int id)
        {
            var entity = await _repository.GetById(id);
            if (entity == null) return null;

            return _mapper.Map<UserGroupModel>(entity);
        }

        /// <summary>
        /// Creates new user group.
        /// </summary>
        /// <param name="model">The user group model.</param>
        /// <returns>The user group model containing id of the newly created user group.</returns>
        public async Task<UserGroupModel> Post(UserGroupModel model)
        {
            var entity = _mapper.Map<UserGroupEntity>(model);

            using var trans = _repository.GetTransaction();
            try
            {
                _repository.Insert(entity);
                _repository.SaveChanges(UserName);

                // Add Users
                AddUsers(entity.Id, model.UserIds);

                // Add Service Point Groups
                AddServicePointGroups(entity.Id, model.ServicePointGroupIds);

                // Commit transaction
                await trans.CommitAsync();

                _logger.LogInformation("User Group inserted with id: {UserGroupEntityId}", entity.Id);
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                // Show Error message
                throw;
            }

            return _mapper.Map<UserGroupModel>(entity);
        }

        /// <summary>
        /// Add users to the specific user group.
        /// </summary>
        /// <param name="userGroupId">The user group id in which users are required to be added.</param>
        /// <param name="userIds">The list of user ids required to be added in user group.</param>
        private void AddUsers(int userGroupId, int[] userIds)
        {
            if (userIds == null) userIds = Array.Empty<int>();

            foreach (var item in userIds)
                _userGroupUserRepository.Insert(new UserGroupUserEntity { UserId = item, UserGroupId = userGroupId });

            _userGroupUserRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// Update users of the specified user group.
        /// </summary>
        /// <param name="userGroupId">The user group id.</param>
        /// <param name="userIds">The list of user ids.</param>
        private void UpdateUsers(int userGroupId, int[] userIds)
        {
            _userGroupUserRepository.Delete(x => x.UserGroupId == userGroupId);
            AddUsers(userGroupId, userIds);
        }

        /// <summary>
        /// Add service point groups to specified user group.
        /// </summary>
        /// <param name="userGroupId">The user group id.</param>
        /// <param name="servicePointGroupIds">The list of service point group ids.</param>
        private void AddServicePointGroups(int userGroupId, int[] servicePointGroupIds)
        {
            if (servicePointGroupIds == null) servicePointGroupIds = Array.Empty<int>();

            foreach (var item in servicePointGroupIds)
                _userGroupServicePointGroupRepository.Insert(new UserGroupServicePointGroupEntity
                {
                    UserGroupId = userGroupId,
                    ServicePointGroupId = item
                });

            _userGroupServicePointGroupRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// Updates service point groups of specified user group.
        /// </summary>
        /// <param name="userGroupId">The user group id.</param>
        /// <param name="servicePointGroupIds">The list of service point group ids.</param>
        private void UpdateServicePointGroups(int userGroupId, int[] servicePointGroupIds)
        {
            _userGroupServicePointGroupRepository.Delete(x => x.UserGroupId == userGroupId);
            AddServicePointGroups(userGroupId, servicePointGroupIds);
        }

        /// <summary>
        /// Updates the user group.
        /// </summary>
        /// <param name="id">The id of the user group that needs to be updated.</param>
        /// <param name="model">The user group model object that contains properties of user group required to be updated.</param>
        /// <returns>Updated user group model.</returns>
        public async Task<UserGroupModel> Put(int id, UserGroupModel model)
        {
            var entity = _mapper.Map<UserGroupEntity>(model);

            using var trans = _repository.GetTransaction();
            try
            {
                _repository.Update(entity);
                _repository.SaveChanges(UserName);

                // Update Users
                UpdateUsers(entity.Id, model.UserIds);

                // Update service point groups
                UpdateServicePointGroups(entity.Id, model.ServicePointGroupIds);

                // Commit transaction
                await trans.CommitAsync();

                _logger.LogInformation("User Group updated with id: {UserGroupEntityId}", entity.Id);
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }

            return _mapper.Map<UserGroupModel>(entity);
        }

        /// <summary>
        /// Deletes the specified user group.
        /// </summary>
        /// <param name="id">The id of the user group that needs to be deleted.</param>
        /// <returns>A success or failure.</returns>
        public async Task<String> Delete(int id)
        {
            var query = _repository.Query(x => x.Id == id)
                .Include(x => x.UserGroupUsers)
                .Include(x => x.UserGroupServicePointGroups);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null) return MsgKeys.ObjectNotExists;

            if (entity.UserGroupUsers.Count == 0 && entity.UserGroupServicePointGroups.Count == 0)
            {
                entity.IsActive = false;
                _repository.SaveChanges(UserName);

                return MsgKeys.DeletedSuccessfully;
            }

            return MsgKeys.ChildEntityExists;
        }

        /// <summary>
        /// Delete multiple user groups by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the user groups.</param>
        /// <returns>Success or failure code with respective message.</returns>
        public async Task<DeleteResponse> BulkDelete(BulkDeleteModel model)
        {
            var query = _repository.Query(x => model.Ids.Contains(x.Id))
                .Include(x => x.UserGroupUsers)
                .Include(x => x.UserGroupServicePointGroups);

            var list = (await query.ToListAsync()).FindAll(x => x.UserGroupUsers.Count == 0 && x.UserGroupServicePointGroups.Count == 0);
            if (list.Count <= 0)
                return null;
            return MultiDelete(model.Ids.Length, list);
        }

        /// <summary>
        /// Delete all user groups with respect to filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params object.</param>
        /// <returns>Delete response.</returns>
        public async Task<DeleteResponse> DeleteAll([FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Delete all user groups called with params: {QueryStringParams}", queryStringParams);

            var result = _repository.Get(_repository.Query(),
                queryStringParams.FilterExpression,
                x => x.UserGroupUsers,
                x => x.UserGroupServicePointGroups);

            var total = result.Count;
            await Task.CompletedTask;

            var list = result.List.FindAll(x => x.UserGroupUsers.Count == 0 && x.UserGroupServicePointGroups.Count == 0);
            if (list.Count <= 0)
                return null;
            return MultiDelete(total, list);
        }

        /// <summary>
        /// Gets the delete response.
        /// </summary>
        /// <param name="total">The total items initially required to be deleted.</param>
        /// <param name="list">The list of items to be deleted.</param>
        /// <returns>Success or failure message.</returns>
        private DeleteResponse MultiDelete(int total, List<UserGroupEntity> list)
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

        /// <summary>
        /// Gets all users by user group id.
        /// </summary>
        /// <param name="userGroupId">The user group id.</param>
        /// <returns>List of users.</returns>
        public async Task<IEnumerable<UserReadModel>> GetUsers(int userGroupId)
        {
            var query = _userGroupUserRepository.Query(x => x.UserGroupId == userGroupId)
                .Include(x => x.User)
                .ThenInclude(x => x.UserType)
                .Include(x => x.User)
                .ThenInclude(x => x.Organization);

            var list = await query.ToListAsync();

            return list.Select(x => _mapper.Map<UserReadModel>(x.User)).ToList();
        }

        /// <summary>
        /// Gets the service point groups associated with specified user group.
        /// </summary>
        /// <param name="userGroupId">The user group id.</param>
        /// <returns>List of service point groups.</returns>
        public async Task<IEnumerable<ServicePointGroupModel>> GetServicePointGroups(int userGroupId)
        {
            var query = _userGroupServicePointGroupRepository.Query(x => x.UserGroupId == userGroupId)
                .Include(x => x.ServicePointGroup);

            var list = await query.ToListAsync();

            return list.Select(x => _mapper.Map<ServicePointGroupModel>(x.ServicePointGroup)).ToList();
        }
    }
}
