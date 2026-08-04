using AutoMapper;
using CF.Auth.Api.Models;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Shared.Models.Models;
using CF.Shared.Models.Privileges;
using CF.Shared.Models.Privileges.AppContainer;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.impl
{
    /// <summary>
    /// The privileges service.
    /// </summary>
    public class PrivilegesService : IPrivilegesService
    {
        private readonly CFDbContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="PrivilegesService"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        /// <param name="mapper">The auto mapper.</param>
        public PrivilegesService(CFDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        
        /// <summary>
        /// Gets the user privileges Model asynchronously.
        /// Adds user's screen and screen element privileges in Model.
        /// Adds user's column privileges and preferences in Model.
        /// </summary>
        /// <param name="userId">The user id for privileges are required.</param>
        /// <returns>An UserReadPrivilegesModel object.</returns>
        public async Task<List<AdminReportsModel>> GetUserPrivilegesReports(int userId)
        {
            var user = await _context.Users.AsSplitQuery().Where(u => u.Id == userId)
                    .Include(a => a.UserRoles)
                    .ThenInclude(ar => ar.Role)
                    .ThenInclude(t => t.RolesReport)
                    .ThenInclude(s => s.Report)
                    .ThenInclude(d => d.ApplicationsReport)
                    .ThenInclude(c => c.Application)
                    .FirstOrDefaultAsync();

            var model = new PrivilegesModelFactory(_mapper).GetUserReport(user);

            return model;
        }

        /// <summary>
        /// Gets the user privileges Model asynchronously.
        /// Adds user's screen and screen element privileges in Model.
        /// Adds user's column privileges and preferences in Model.
        /// </summary>
        /// <param name="userId">The user id for privileges are required.</param>
        /// <returns>An UserReadPrivilegesModel object.</returns>
        public async Task<UserReadPrivilegesModel> GetUserPrivilegesAsync(int userId)
        {
            var user = await _context.Users.AsSplitQuery().Where(u => u.Id == userId)
                    .Include(ur => ur.Organization)
                    .Include(ur => ur.UserRoles)
                    .ThenInclude(urr => urr.Role)
                    .ThenInclude(urs => urs.RoleScreens)
                    .ThenInclude(rs => rs.Screen)
                    .Include(ur => ur.UserRoles)
                    .ThenInclude(urr => urr.Role)
                    .ThenInclude(r => r.RoleScreenElements)
                    .ThenInclude(rse => rse.ScreenElement)
                    .Include(ur => ur.Preferences)
                    .Include(ur => ur.UserScreenPreferences)
                    .Include(ur => ur.UserScreenPageSizePreferences)
                    .Include(ur => ur.FilterPreferences)
                    .Include(a=>a.UserRoles)
                    .ThenInclude(ar=>ar.Role)
                    .ThenInclude(t => t.RolesReport)
                    .ThenInclude(s=>s.Report)
                    .ThenInclude(d => d.ApplicationsReport)
                    .ThenInclude(c=>c.Application)
                    .FirstOrDefaultAsync();

        
            var model = new PrivilegesModelFactory(_mapper).Build(user);

            await AddColumnPrivilegesAndPreferencesAsync(model);

            await AddModulesAndApplicationsAsync(model);

            if (user.UserRoles.Select(x => x.Role.Id).FirstOrDefault() > 0)
                await AddAllowedApplicationAndDefaultApplication(model,
                                                                user.UserRoles.Select(x => x.Role.Id).FirstOrDefault(),
                                                                (int)user.UserRoles.Select(x => x.Role.DefaultApplicationId).FirstOrDefault());
           
            return model;
        }

        private async Task AddAllowedApplicationAndDefaultApplication(UserReadPrivilegesModel model, int roleId, int defaultApplicationId)
        {
            //Get all applications equal to that role id.
            var allowedApplications = await _context.RoleApplication.Where(x => x.RoleId == roleId).Select(x => x.Application).ToListAsync();

            //Add default application in first index. 
            var allowedApplicationNameList = allowedApplications.Where(x => x.Id == defaultApplicationId).Select(x => x.Name).ToList();

            //Remove the default application.
            allowedApplications.Remove(allowedApplications.FirstOrDefault(x => x.Id == defaultApplicationId));

            //Add rest of application.
            allowedApplicationNameList.AddRange(allowedApplications.Select(x => x.Name).ToList());

            model.AllowedApplications = allowedApplicationNameList;
        }

        /// <summary>
        /// Adds the modules and applications async.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        private async Task AddModulesAndApplicationsAsync(UserReadPrivilegesModel model )
        {
            var entitiesList = await _context.Screens.Include(x => x.Application).ToListAsync();

            var screensList = entitiesList.Select(x => _mapper.Map<ScreensModel>(x)).ToList();

            model.ScreenPriviliges.ForEach(x =>
            {
                x.Application = screensList.FirstOrDefault(y => y.Id == x.ScreenId).Application;
            });

        }

        /// <summary>
        /// Adds the column privileges and preferences asynchronously in the requested model.
        /// </summary>
        /// <param name="userModel">The UserReadPrivilegesModel object in which column privileges and preferences needs to be added.</param>
        /// <returns>A Task.</returns>
        async Task AddColumnPrivilegesAndPreferencesAsync(UserReadPrivilegesModel userModel)
        {
            // Extract list of screen ids
            var screenIds = userModel.ScreenPriviliges != null ? userModel.ScreenPriviliges.Select(y => y.ScreenId) : Array.Empty<int>();

            // Build queries
            var userRoleQuery = _context.UserRoles.Where(x => x.UserId == userModel.Id && x.Role.IsActive == true)
                                                    .Select(x => x.RoleId);

            var roleScreenQuery = _context.RoleScreen.Where(x => x.Privilege == RoleScreenEntity.ADMIN_PRIVILEGE &&
                                                                                userRoleQuery.Contains(x.RoleId))
                                                        .Select(x => x.ScreenId);

            var roleScreenColumnQuery = _context.RoleScreenColumns.Where(x => userRoleQuery.Contains(x.RoleId))
                                                                    .Select(x => x.ScreenColumnId);

            var screenColQuery = _context.ScreenColumns.Where(x => screenIds.Contains(x.ScreenId) &&
                                                                    (roleScreenQuery.Contains(x.ScreenId) ||
                                                                        roleScreenColumnQuery.Contains(x.Id)));

            var columnPrefQuery = _context.ColumnPreferences.Where(x => x.UserId == userModel.Id &&
                                                                        screenIds.Contains(x.ScreenId));

            // Execute queries
            var allowedColumns = (await screenColQuery.ToListAsync()).GroupBy(x => x.ScreenId);
            var prefColumns = await columnPrefQuery.ToListAsync();

            // Build model list
            var modelList = allowedColumns.Select((x) =>
            {
                var model = new ReadColPrivilegesModel
                {
                    UserId = userModel.Id,
                    ScreenId = x.Key,
                    ScreenName = x.First().Screen.ScreenName,
                    AllowedColumns = x.Select(y => y.ColumnName).Distinct().ToList()
                };
                model.ColumnNames = prefColumns.Where(y => y.ScreenId == model.ScreenId &&
                                                            model.AllowedColumns.Contains(y.ColumnName))
                                                .OrderBy(y => y.Id)
                                                .Select(y => y.ColumnName).Distinct().ToList();
                return model;
            }).ToList();

            // Add remaining screens
            foreach (var item in userModel.ScreenPriviliges?.Where(x => !modelList.Select(y => y.ScreenId).Contains(x.ScreenId)))
            {
                modelList.Add(new ReadColPrivilegesModel
                {
                    UserId = userModel.Id,
                    ScreenId = item.ScreenId,
                    ScreenName = item.ScreenName
                });
            }

            // Set model list
            userModel.ColumnPreferences = modelList;
        }

    }
}
