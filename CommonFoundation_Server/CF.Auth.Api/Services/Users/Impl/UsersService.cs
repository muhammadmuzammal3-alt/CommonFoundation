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

namespace CF.Auth.Api.Services.Users.Impl
{
    /// <summary>
    /// The users service.
    /// </summary>
    public class UsersService : BaseService, IUsersService
    {
        /// <summary>
        /// The fixed user id.
        /// </summary>
        const int FixedId = 1;

        /// <summary>
        /// Is this entity fixed, user cannot delete a fixed entity.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>A bool.</returns>
        public static bool IsFixed(int id)
        {
            return id == FixedId;
        }

        private readonly CFDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRepository<UserEntity> _userRepository;
        private readonly IRepository<UserTypeEntity> _userTypeRepository;
        private readonly IRepository<UserRoleEntity> _userRoleRepository;
        private readonly IRepository<UserGroupUserEntity> _userGroupUserRepository;

        private readonly IAuthService _authService;

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersService"/> class.
        /// </summary>
        /// <param name="context">The db context.</param>
        /// <param name="mapper">The Model mapper.</param>
        /// <param name="logger">The ILogger logger.</param>
        /// <param name="sender">The IEventSender event publisher.</param>
        /// <param name="authService">The auth service.</param>
        /// <param name="accessor">The http context accessor.</param>
        public UsersService(CFDbContext context,
            IMapper mapper,
            ILogger<UsersService> logger,
            IEventSender sender,
            IAuthService authService,
            IHttpContextAccessor accessor) : base(accessor)
        {
            _context = context;

            _userRepository = new GenericRepository<UserEntity>(context);
            _userTypeRepository = new GenericRepository<UserTypeEntity>(context);
            _userRoleRepository = new GenericRepository<UserRoleEntity>(context);
            _userGroupUserRepository = new GenericRepository<UserGroupUserEntity>(context);

            ((GenericRepository<UserGroupUserEntity>)_userGroupUserRepository).AfterSave =
            ((GenericRepository<UserEntity>)_userRepository).AfterSave =
            ((GenericRepository<UserTypeEntity>)_userTypeRepository).AfterSave =
            ((GenericRepository<UserRoleEntity>)_userRoleRepository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _logger = logger;
            _mapper = mapper;
            _authService = authService;
        }

        /// <summary>
        /// Gets the users with specified pagination and filteration request.
        /// </summary>
        /// <param name="queryStringParams">The pagination and filteration query string params.</param>
        /// <returns>A list of users Model.</returns>
        public PagedResult<UserReadModel> GetUser(QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get User Called with params: {QueryStringParams}", queryStringParams);
            try
            {
                QueryResult<UserEntity> queryResult = _userRepository.Get(
                        queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber,
                        x => x.UserType,
                        x => x.UserRoles,
                        x => x.Organization);

                int total = queryResult.Count;
                IEnumerable<UserEntity> userList = queryResult.List;

                return new PagedResult<UserReadModel>(
                            total,
                            queryStringParams.PageNumber,
                            userList.Select(x => _mapper.Map<UserReadModel>(x)).ToList(),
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
        /// Get all active users (IsActive property equals to true).
        /// </summary>
        /// <returns>An ActionResult.</returns>
        public async Task<List<UserReadModel>> GetActive()
        {
            var result = await _userRepository.GetAllActiveAsync("UserName", x => x.UserType, x => x.Organization);
            return result.List.Select(x => _mapper.Map<UserReadModel>(x)).ToList();
        }

        /// <summary>
        /// Gets the user with user id.
        /// </summary>
        /// <param name="id">The id of the User.</param>
        /// <returns>The user model.</returns>
        public async Task<UserReadModel> GetUser(int id)
        {
            var q = _userRepository.Query(r => r.Id == id).Include(x => x.UserRoles).ThenInclude(x => x.Role);
            var user = await q.FirstOrDefaultAsync();

            if (user == null) return null;

            var model = _mapper.Map<UserReadModel>(user);
            model.Roles = user.UserRoles.Select(x => _mapper.Map<RoleBaseModel>(x.Role));

            return model;
        }

        /// <summary>
        /// Gets the user types.
        /// </summary>
        /// <returns>The list of user types.</returns>
        public List<UserTypeEntity> GetTypes()
        {
            return _userTypeRepository.Get().List;
        }

        /// <summary>
        /// Gets the specific user's roles.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>List of user roles.</returns>
        public async Task<List<RoleBaseModel>> GetRoles(int userId)
        {
            IQueryable<UserRoleEntity> q = _userRoleRepository
                .Query(r => r.UserId == userId)
                .Include(x => x.Role);
            var list = await q.ToListAsync();

            return list.Select(x => _mapper.Map<RoleBaseModel>(x.Role)).ToList();
        }

        /// <summary>
        /// Gets the specific user's groups.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>List of user groups.</returns>
        public async Task<List<UserGroupModel>> GetGroups(int userId)
        {
            var query = _userGroupUserRepository.Query(r => r.UserId == userId).Include(x => x.UserGroup);
            var list = await query.ToListAsync();

            return list.Select(x => _mapper.Map<UserGroupModel>(x.UserGroup)).ToList();
        }

        /// <summary>
        /// Update user preferences.
        /// </summary>
        /// <returns>A Success Message</returns>
        public async Task<UserPreferencesEntity> PutPreferences(int userId, UserPreferencesModel preferencesModel)
        {
            // Delete Existing Preferences required to use automapper
            UserPreferencesEntity up = await _context.UserPreferences.Where(up => up.UserId == userId).AsNoTracking().FirstOrDefaultAsync();
            if (up != null)
            {
                if(preferencesModel.Locale != null) up.Locale = preferencesModel.Locale;
                if (preferencesModel.PageSize != null) up.PageSize = preferencesModel.PageSize;
                if (preferencesModel.LanguageOrientation != null) up.LanguageOrientation = preferencesModel.LanguageOrientation;
                _context.Update(up);
                await _context.SaveChangesAsync();
                return up;
            }

            up = _mapper.Map<UserPreferencesEntity>(preferencesModel);
            up.UserId = userId;

            _context.Add(up);
            await _context.SaveChangesAsync();

            return up;
        }

        /// <summary>
        /// Adds new user including insertion of user in Microsoft Identity framework.
        /// </summary>
        /// <param name="model">The model containing UserName, Email and Password.</param>
        /// <returns>The newly created user.</returns>
        public async Task<UserRegistrationResultModel> Post(UserReadModel model)
        {
            // Registering the user
            return await _authService.RegisterUser(model);
        }

        /// <summary>
        /// Converts the entity to model.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <returns>An UserReadModel.</returns>
        public UserReadModel ConvertEntityToModel(UserEntity user)
        {
            return _mapper.Map<UserReadModel>(user);
        }

        /// <summary>
        /// Gets the error message dictionary.
        /// </summary>
        /// <param name="error">The error message.</param>
        /// <returns>A Dictionary object.</returns>
        public Dictionary<string, string> GetErrorMessageDictionary(string error)
        {
            return new Dictionary<string, string>
            {
                [error] = error
            };
        }

        /// <summary>
        /// Updates user data.
        /// </summary>
        /// <param name="id">The id of the user to be updated.</param>
        /// <param name="userModel">The UserReadModel containing the values to be updated.</param>
        /// <returns>The updated user model.</returns>
        public async Task<UserRegistrationResultModel> Put(int id, UserReadModel userModel)
        {
            return await _authService.UpdateUser(userModel);
        }

        /// <summary>
        /// Deletes a specific user.
        /// </summary>
        /// <param name="id">The id of the user to delete.</param>
        /// <returns>Success or failure message.</returns>
        public async Task<string> Delete(int id)
        {
            if (IsFixed(id)) return MsgKeys.NotAllowed;

            var query = _userRepository.Query(x => x.Id == id).Include(x => x.UserGroupUsers);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null) return string.Empty;

            if (entity.UserGroupUsers.Count > 0) return MsgKeys.ChildEntityExists;

            entity.IsActive = false;
            _userRepository.SaveChanges(UserName);

            return MsgKeys.DeletedSuccessfully;
        }

        /// <summary>
        /// Updates user type and/or organization and/or user group, of multiple users.
        /// </summary>
        /// <param name="model">User bulk update model object containing information to be updated.</param>
        /// <returns>Success or failure message.</returns>
        public async Task<bool> BulkUpdate(UserBulkUpdateModel model)
        {
            using var trans = _userRepository.GetTransaction();
            try
            {
                var query = _userRepository.Query(x => model.UserIds.Contains(x.Id)).Include(x => x.UserGroupUsers);
                var list = await query.ToListAsync();

                // Bulk update function
                BulkUpdate(model, list);

                // Commit transaction
                await trans.CommitAsync();

                return true;
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// Updates user type and/or organization and/or user group, of multiple users.
        /// </summary>
        /// <param name="model">The user bulk update model.</param>
        /// <param name="list">The list of users to be updated.</param>
        private void BulkUpdate(UserBulkUpdateModelBase model, List<UserEntity> list)
        {
            list.ForEach(x =>
            {
                if (model.UserTypeId != null) x.UserTypeId = model.UserTypeId;
                if (model.OrganizationId != null) x.OrganizationId = model.OrganizationId;

                if (model.UserGroupId != null &&
                    x.UserGroupUsers.FirstOrDefault(y => y.UserGroupId == model.UserGroupId.Value) == null)
                {
                    _userGroupUserRepository.Insert(new UserGroupUserEntity
                    {
                        UserId = x.Id,
                        UserGroupId = model.UserGroupId.Value
                    });
                }
            });

            // Save changes
            _userRepository.SaveChanges(UserName);
            _userGroupUserRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// Updates user type and/or organization and/or user group, of multiple users on the basis of filter expression provided in query string parameters.
        /// </summary>
        /// <param name="filterExpression">The filter expression.</param>
        /// <param name="model">Bulk update model object containing information to be updated.</param>
        /// <returns>A success or failure message.</returns>
        public async Task<string> BulkUpdate(UserBulkUpdateModelBase model, string filterExpression)
        {
            using var trans = _userRepository.GetTransaction();
            try
            {
                var query = _userRepository.Query().Include(x => x.UserGroupUsers);
                var result = _userRepository.Get(query, filterExpression);

                if (result.List.Count > 0)
                {
                    // Bulk update function
                    BulkUpdate(model, result.List);

                    // Commit transaction
                    await trans.CommitAsync();
                }

                return MsgKeys.UpdatedSuccessfully;
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// Updates the user password.
        /// User password's hash is stored in identity user table.
        /// </summary>
        /// <param name="model">The model containing username and password. (Current implementation does not updates username) </param>
        /// <returns>A success or failure message.</returns>
        public async Task<UserRegistrationResultModel> PutUserCredentials(UserCredentialsModel model)
        {
            return await _authService.UpdateUserCredentials(model);
        }

        /// <summary>
        /// Delete multiple users by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the users.</param>
        /// <returns>Success or failure code with respective message.</returns>
        public async Task<DeleteResponse> BulkDelete(BulkDeleteModel model)
        {
            var query = _userRepository.Query(x => model.Ids.Contains(x.Id)).Include(x => x.UserGroupUsers);

            var list = (await query.ToListAsync()).FindAll(x => !IsFixed(x.Id) && x.UserGroupUsers.Count == 0);

            return MultiDelete(model.Ids.Length, list);
        }

        /// <summary>
        /// Deletes all users with respect to filter expression in query string parameters.
        /// </summary>
        /// <param name="filterExpression">The filter expression.</param>
        /// <returns>An ActionResult.</returns>
        public DeleteResponse DeleteAll(string filterExpression)
        {
            _logger.LogInformation("Delete all users called with params: {FilterExpression}", filterExpression);

            var result = _userRepository.Get(_userRepository.Query(), filterExpression, x => x.UserGroupUsers);

            return MultiDelete(result.Count, result.List.FindAll(x => !IsFixed(x.Id) && x.UserGroupUsers.Count == 0));
        }

        /// <summary>
        /// To return delete response containing list of ids of users deleted successfully.
        /// </summary>
        /// <param name="total">The total rows required to be deleted.</param>
        /// <param name="list">The list of users to be deleted.</param>
        /// <returns>An action result of delete response object containing list of ids of users deleted successfully.</returns>
        private DeleteResponse MultiDelete(int total, List<UserEntity> list)
        {
            if (list.Count == 0) return null;

            list.ForEach(x => x.IsActive = false);
            _userRepository.SaveChanges(UserName);

            return new DeleteResponse
            {
                Deleted = list.Count,
                Ids = list.Select(x => x.Id).ToArray(),
                Total = total
            };
        }
    }
}
