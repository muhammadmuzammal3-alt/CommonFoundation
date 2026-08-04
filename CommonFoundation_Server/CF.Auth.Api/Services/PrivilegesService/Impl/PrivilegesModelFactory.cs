using AutoMapper;
using CF.Auth.Api.Models;
using CF.Domain.Core.Entities;
using CF.Shared.Models.Models;
using CF.Shared.Models.Privileges;
using CF.Shared.Models.Privileges.AppContainer;
using CF.Shared.Services.Constants;
using CF.Shared.Services.Localizations;
using System.Collections.Generic;
using System.Linq;

namespace CF.Auth.Api.Services.impl
{
    /// <summary>
    /// Factory class to build respective Model counterparts.
    /// Required due to some special cases.
    /// </summary>
    public class PrivilegesModelFactory
    {
        private readonly IMapper _mapper;

        /// <summary>
        /// Constructor for PrivilegesModelFactory.
        /// </summary>
        /// <param name="mapper">IMapper interface to convert passed object using AutoMaper, if required.</param>
        public PrivilegesModelFactory(IMapper mapper)
        {
            _mapper = mapper;
        }

        /// <summary>
        /// Builds default UserReadPrivilegesModel w/out Domain.Core.Entities.User.
        /// </summary>
        /// <returns>Created UserReadPrivilegesModel object</returns>
        public UserReadPrivilegesModel Build()
        {
            return new UserReadPrivilegesModel
            {
                // Add default preferences if does not exists.
                Preferences = new(),

                // Add default screen priviliges if does not exists
                ScreenPriviliges = new()
            };
        }
        

        /// <summary>
        /// Builds UserReadPrivilegesModel from Domain.Core.Entities.User.
        /// </summary>
        /// <param name="user">The User Model to build from.</param>
        /// <returns>Created UserReadPrivilegesModel object</returns>
        public List<AdminReportsModel> GetUserReport(UserEntity user)
        {
            List<AdminReportsModel> model = new List<AdminReportsModel>();
            foreach (var usrRole in user.UserRoles)
            {

                foreach (var usrReport in usrRole.Role.RolesReport)
                {
                    var reportList = (from ApplicationReportEntity element in usrReport.Report.ApplicationsReport
                                      where element.Report.IsActive == true && element.Report.IsActivated == true
                                      select Build(element)).ToList();
                    if (reportList.Count() != 0)
                    {
                        model.AddRange(reportList);

                    }
                }
            }            
            return model;
        }

        /// <summary>
        /// Builds UserReadPrivilegesModel from Domain.Core.Entities.User.
        /// </summary>
        /// <param name="user">The User Model to build from.</param>
        /// <returns>Created UserReadPrivilegesModel object</returns>
        public UserReadPrivilegesModel Build(UserEntity user)
        {
            var model = _mapper.Map<UserReadPrivilegesModel>(user);


            // Add default preferences if does not exists.
            if (model.Preferences == null)
                model.Preferences = new();

            var privilegesMergeFactory = new PrivilegesMergeFactory();
            foreach (var usrRole in user.UserRoles)
            {
                if (usrRole.Role is null || usrRole.Role.IsActive is null or false)
                    continue;

                // Add screens
                foreach (var (roleScreen, rs) in from roleScreen in usrRole.Role.RoleScreens
                                                 let rs = Build(roleScreen)
                                                 select (roleScreen, rs))
                {
                    rs.ScreenElementPriviliges = (from RoleScreenElementEntity element in usrRole.Role.RoleScreenElements
                                                  where element.ScreenElement.ScreenId == roleScreen.ScreenId
                                                  select Build(element)).ToList();

                    privilegesMergeFactory.Add(rs);
                }

                // Add reports
                foreach (var usrReport in usrRole.Role.RolesReport)
                {
                    var reportList = (from ApplicationReportEntity element in usrReport.Report.ApplicationsReport
                                      where element.Report.IsActive == true && element.Report.IsActivated == true
                                      select Build(element)).ToList(); 

                    if (reportList.Count != 0)
                    {
                        model.Reports.AddRange(reportList);
                    }
                }
            }

            model.ScreenPriviliges = privilegesMergeFactory.GetMerged().Where(x => x.HasAdminOrCustomPrivilege()).ToList();

            // Add users preferred menus (screens)
            AddUserPreferredMenus(user, model);

            // Return model
            return model;
        }

        /// <summary>
        /// Adds the user preferred menus.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="model">The model.</param>
        private void AddUserPreferredMenus(UserEntity user, UserReadPrivilegesModel model)
        {
            model.ScreenPreferences = new List<int>();
            if (user.UserScreenPreferences != null)
            {
                model.ScreenPreferences.AddRange(from item in user.UserScreenPreferences
                                                 let privilege = model.ScreenPriviliges.FirstOrDefault(x => x.ScreenId == item.ScreenId)
                                                 where item.IsActive != null && item.IsActive == true && privilege != null
                                                 select privilege.ScreenId);
            }
            //Add pagesize preference
            model.PageSizePreferences = new List<PageSizePreferenceModel>();
            if (user.UserScreenPageSizePreferences != null)
            {
                model.PageSizePreferences = _mapper.Map<List<PageSizePreferenceModel>>(user.UserScreenPageSizePreferences.ToList());
            }
        }

        /// <summary>
        /// Builds RoleScreenModel from RoleScreen object.
        /// </summary>
        /// <param name="roleScreen">The RoleScreen Model to build from.</param>
        /// <returns>Created RoleScreenModel object</returns>
        public RoleScreenModel Build(RoleScreenEntity roleScreen)
        {
            return new RoleScreenModel()
            {
                Id = roleScreen.Id,
                ScreenName = roleScreen.Screen.ScreenName,
                ScreenPriviliges = roleScreen.Privilege,
                RoleId = roleScreen.RoleId,
                ScreenId = roleScreen.ScreenId,
                Application = _mapper.Map<ApplicationModel>(roleScreen.Screen.Application)

            };
        }

        /// <summary>
        /// Builds AdminReportsModel from RolesReportEntity object.
        /// </summary>
        /// <param name="element">The AdminReportsModel Model to build from.</param>
        /// <returns>Created AdminReportsModel object</returns>
        public AdminReportsModel Build(ApplicationReportEntity element)
        {
            return new AdminReportsModel()
            {
                ReportName = element.Report.ReportName,
                ReportAccessor = element.ReportId,
                ApplicationId = element.ApplicationId,
                ReportMenuName = element.Report.ReportMenuName,
            };
        }
        /// <summary>
        /// Builds RoleScreenElementModel from RoleScreenElement object.
        /// </summary>
        /// <param name="element">The RoleScreenElement Model to build from.</param>
        /// <returns>Created RoleScreenElementModel object</returns>
        public RoleScreenElementModel Build(RoleScreenElementEntity element)
        {
            return new RoleScreenElementModel()
            {
                Id = element.Id,
                ElementName = element.ScreenElement.ScreenElementName,
                Priviliges = element.Privilege,
                RoleId = element.RoleId,
                ScreenElementId = element.ScreenElementId
            };
        }
    }
}
