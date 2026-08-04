using CF.Shared.Models.Models;
using CF.Shared.Models.Privileges.AppContainer;
using System.Collections.Generic;

namespace CF.Auth.Api.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class AllPrivilegesModel
    {

        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// All screens of application.
        /// </summary>
        public List<ScreensModel> Screens { get; set; }
    }
}
