using CF.Shared.Models.Privileges.AppContainer;
using System.Collections.Generic;

namespace CF.Shared.Models.Privileges
{
    /// <summary>
    /// The role pagination model.
    /// </summary>
    public class RolePaginationModel: RoleModel
    {
        /// <summary>
        /// Gets or sets the default application.
        /// </summary>
        public ApplicationModel DefaultApplication { get; set; }

        /// <summary>
        /// Gets or sets the allowed applications.
        /// </summary>
        public List<ApplicationModel> AllowedApplications { get; set; }
    }
}
