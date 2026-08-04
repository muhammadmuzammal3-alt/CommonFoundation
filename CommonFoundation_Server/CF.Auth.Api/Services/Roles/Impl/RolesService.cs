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
using CF.Shared.Models.Privileges.AppContainer;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Helpers;
using CF.User.Api.Controllers.v1;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.impl
{
    /// <summary>
    /// The Role Service service implementation
    /// </summary>
    public class RolesService : BaseService, IRolesService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRepository<RoleEntity> _rolesRepository;
        private readonly IRepository<RoleApplicationEntity> _roleApplicationRepository;


        /// <summary>
        /// Initializes a new instance of the <see cref="RolesService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="httpContext"></param>
        /// <param name="sender">The Event Sender.</param>
        public RolesService(CFDbContext context, IMapper mapper,
            ILogger<UsersController> logger, IHttpContextAccessor httpContext,
            IEventSender sender) : base(httpContext)
        {
            _rolesRepository = new GenericRepository<RoleEntity>(context);
            _roleApplicationRepository = new GenericRepository<RoleApplicationEntity>(context);


            ((GenericRepository<RoleEntity>)_rolesRepository).AfterSave = (logs) =>
            {
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
            };

            _logger = logger;
            _mapper = mapper;
        }

        /// <summary>
        /// Gets the list of roles, on the basis of filter expression in query string parameters.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A list of RoleModel.</returns>
        public Shared.Models.PagedResult<RolePaginationModel> GetAll(QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("GetRoles Called with params: {QueryStringParams}", queryStringParams);
            Shared.Models.PagedResult<RolePaginationModel> result = null;
            try
            {
                QueryResult<RoleEntity> queryResult = _rolesRepository.Get(
                        queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber,
                        x => x.DefaultApplication);

                int total = queryResult.Count;
                IEnumerable<RoleEntity> roleList = queryResult.List;

                //All role application ids.
                var roleApplicationList = _roleApplicationRepository.Query().Include(x => x.Application).ToList();

                result = new Shared.Models.PagedResult<RolePaginationModel>(
                        total,
                        queryStringParams.PageNumber,
                        roleList.Select(x =>
                        {
                            var model = _mapper.Map<RolePaginationModel>(x);

                           //Assigning application allowed ids to roles. 
                            model.AllowedApplicationIds = roleApplicationList.Where(y => y.RoleId == x.Id).Select(y => y.ApplicationId).ToList();

                            //Allowed Application list added.
                            model.AllowedApplications = _mapper.Map<List<ApplicationModel>>(roleApplicationList.Where(y => y.RoleId == x.Id).Select(y => y.Application).ToList());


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
        /// Get all active roles.
        /// </summary>
        /// <returns>A list of roles model.</returns>
        public async Task<IEnumerable<RoleModel>> GetActive()
        {
            var result = await _rolesRepository.GetAllActiveAsync("RoleDescription");
            return result.List.Select(x => _mapper.Map<RoleModel>(x)).ToList();
        }

        /// <summary>
        /// Gets the role by its id.
        /// </summary>
        /// <param name="id">The id of the required role.</param>
        /// <returns>A role model.</returns>
        public async Task<RoleBaseModel> GetRole(int id)
        {
            var role = await _rolesRepository.GetById(id);
            return _mapper.Map<RoleBaseModel>(role);
        }

        /// <summary>
        /// Updates the role.
        /// </summary>
        /// <param name="id">The id of the role that needs to be updated.</param>
        /// <param name="roleModel">The role Model.</param>
        /// <returns>An object of role model.</returns>
        public RoleModel PutRole(int id, RoleModel roleModel)
        {
            // Checking if the passed Model is valid
            var role = _mapper.Map<RoleEntity>(roleModel);

            //Insert allowed Application Ids.
            AddAllowedApplicationIds(id, roleModel.AllowedApplicationIds);

            _rolesRepository.Update(role);
            _rolesRepository.SaveChanges(UserName);

            return _mapper.Map<RoleModel>(role);
        }

        /// <summary>
        /// Creates the role.
        /// </summary>
        /// <param name="roleModel">The roleModel object.</param>
        /// <returns>An object of role model with newly created id.</returns>
        public RoleModel PostRole(RoleBaseModel roleModel)
        {
            var role = new RoleEntity
            {
                RoleDescription = roleModel.RoleDescription,
                DefaultApplicationId = roleModel.DefaultApplicationId
            };

            _rolesRepository.Insert(role);
            _rolesRepository.SaveChanges(UserName);

            //Insert allowed Application Ids.
            AddAllowedApplicationIds(role.Id, roleModel.AllowedApplicationIds);

            return _mapper.Map<RoleModel>(role);
        }

        /// <summary>
        /// Deletes the role.
        /// </summary>
        /// <param name="id">The id of the role that needs to be deleted.</param>
        /// <returns>A success or failure message.</returns>
        public async Task<String> DeleteRole(int id)
        {
            var query = _rolesRepository.Query(x => x.Id == id)
                .Include(x => x.UserRoles);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null) return MsgKeys.ObjectNotExists;

            if (entity.UserRoles.Count == 0)
            {
                entity.IsActive = false;
                _rolesRepository.SaveChanges(UserName);

                return MsgKeys.DeletedSuccessfully;
            }

            return MsgKeys.ChildEntityExists;
        }

        /// <summary>
        /// Delete multiple roles by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the roles.</param>
        /// <returns>Success or failure code with respective message.</returns>
        public async Task<DeleteResponse> BulkDelete(BulkDeleteModel model)
        {
            var query = _rolesRepository.Query(x => model.Ids.Contains(x.Id))
                .Include(x => x.UserRoles);

            var list = (await query.ToListAsync()).FindAll(x => x.UserRoles.Count == 0);
            if (list.Count <= 0)
                return null;
            return MultiDelete(model.Ids.Count(), list);
        }

        /// <summary>
        /// Delete all roles with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params containing filter expression.</param>
        /// <returns>A delete response containing list of ids of roles deleted.</returns>
        public async Task<DeleteResponse> DeleteAll(QueryStringParams? queryStringParams)
        {
            var result = _rolesRepository.Get(_rolesRepository.Query(),
                queryStringParams.FilterExpression,
                x => x.UserRoles);
            var total = result.Count;
            await Task.CompletedTask;

            var list = result.List.FindAll(x => x.UserRoles.Count == 0);
            if (list.Count <= 0)
                return null;
            return MultiDelete(total, list);
        }

        /// <summary>
        /// Gets the delete response.
        /// </summary>
        /// <param name="total">The total items required to be deleted.</param>
        /// <param name="list">The list of items to be deleted.</param>
        /// <returns>A success or failure message.</returns>
        private DeleteResponse MultiDelete(int total, List<RoleEntity> list)
        {
            list.ForEach(x => x.IsActive = false);
            _rolesRepository.SaveChanges(UserName);

            return new DeleteResponse
            {
                Deleted = list.Count,
                Total = total,
                Ids = list.Select(x => x.Id).ToArray()
            };
        }

        /// <summary>
        /// Add Application ids in mapping table
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="applicationIds"></param>
        public void AddAllowedApplicationIds(int roleId, List<int> applicationIds)
        {
            if (_roleApplicationRepository?.GetFirstOrDefault(x => x.RoleId == roleId) != null)
                _roleApplicationRepository.Delete(x => x.RoleId == roleId);

            if (applicationIds != null)
            {
                foreach (var item in applicationIds.Distinct().OrderBy(x => x))
                {
                    _roleApplicationRepository.Insert(new RoleApplicationEntity
                    {
                        RoleId = roleId,
                        ApplicationId = item
                    });
                }
            }

            _roleApplicationRepository.SaveChanges(UserName);
        }
    }
}
