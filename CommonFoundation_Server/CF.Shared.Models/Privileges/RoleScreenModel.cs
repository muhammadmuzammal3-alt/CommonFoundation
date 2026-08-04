using CF.Shared.Models.Privileges.AppContainer;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models.Privileges
{
    /// <summary>
    /// The role screen Model.
    /// </summary>
    public class RoleScreenModel
    {
        /// <summary>
        /// No privilege.
        /// </summary>
        public const int NO_PRIVILEGE = 0;

        /// <summary>
        /// Admin privilege.
        /// </summary>
        public const int ADMIN_PRIVILEGE = 1;

        /// <summary>
        /// Custom privilege.
        /// </summary>
        public const int CUSTOM_PRIVILEGE = 2;

        /// <summary>
        /// Gets or sets the role screen Id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Screen Name.
        /// </summary>
        public string ScreenName { get; set; }

        /// <summary>
        /// Gets or sets the Screen Priviliges.
        /// 0 = None, 1 = Admin, 2 = Custom
        /// </summary>
        [Required]
        public int ScreenPriviliges { get; set; }

        /// <summary>
        /// Gets or sets the Role Id.
        /// </summary>
        [Required]
        public int RoleId { get; set; }

        /// <summary>
        /// Gets or sets the Screen Id.
        /// </summary>
        [Required]
        public int ScreenId { get; set; }

        /// <summary>
        /// Gets or sets the application.
        /// </summary>
        public ApplicationModel Application { get; set; }

        /// <summary>
        /// Gets or sets the Screen Element Priviliges.
        /// </summary>
        public List<RoleScreenElementModel> ScreenElementPriviliges { get; set; }
       // public List<AdminReportsModel> Reports { get; set; }
        /// <summary>
        /// Check if assigned privilege of role screen is NO_PRIVILEGE.
        /// </summary>
        /// <returns>A bool.</returns>
        public bool HasNoPrivilege()
        {
            return ScreenPriviliges == NO_PRIVILEGE;
        }

        /// <summary>
        /// Check if assigned privilege of role screen is ADMIN_PRIVILEGE.
        /// </summary>
        /// <returns>A bool.</returns>
        public bool HasAdminPrivilege()
        {
            return ScreenPriviliges == ADMIN_PRIVILEGE;
        }

        /// <summary>
        /// Check if assigned privilege of role screen is CUSTOM_PRIVILEGE.
        /// </summary>
        /// <returns>A bool.</returns>
        public bool HasCustomPrivilege()
        {
            return ScreenPriviliges == CUSTOM_PRIVILEGE;
        }

        /// <summary>
        /// Check if assigned privilege of role screen is ADMIN_PRIVILEGE or CUSTOM_PRIVILEGE.
        /// </summary>
        /// <returns>A bool.</returns>
        public bool HasAdminOrCustomPrivilege()
        {
            return ScreenPriviliges == ADMIN_PRIVILEGE || ScreenPriviliges == CUSTOM_PRIVILEGE;
        }
    }
}