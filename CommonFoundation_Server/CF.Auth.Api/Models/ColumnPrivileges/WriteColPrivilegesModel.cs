
using System.ComponentModel.DataAnnotations;

namespace CF.Auth.Api.Models
{
    /// <summary>
    /// Write Column privileges Model used for post request.
    /// </summary>
    public class WriteColPrivilegesModel
    {
        /// <summary>
        /// Gets or sets the role id.
        /// </summary>
        [Required]
        public int? RoleId { get; set; }

        /// <summary>
        /// Gets or sets the screen id.
        /// </summary>
        [Required]
        public int? ScreenId { get; set; }

        /// <summary>
        /// Gets or sets the column ids.
        /// Column ids in the list will be assigned to role, id of which is provided in RoleId property
        /// </summary>
        public int[] ColumnIds { get; set; }
    }
}
