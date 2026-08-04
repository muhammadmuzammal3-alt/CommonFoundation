using CF.Shared.Models.Privileges.AppContainer;
using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models.Models
{
    /// <summary>
    /// The screens Model.
    /// </summary>
    public class ScreensModel
    {
        /// <summary>
        /// Gets or sets the screen Id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the ScreenName.
        /// </summary>
        [MaxLength(50)]
        public string ScreenName { get; set; } = "";

        /// <summary>
        /// 
        /// </summary>
        public int ScreenPrivilege { get; set; }

        /// <summary>
        /// Gets or sets the application.
        /// </summary>
        public ApplicationModel Application { get; set; }
    }
}
