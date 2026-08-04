using System.ComponentModel.DataAnnotations;

namespace CF.Auth.Api.Models
{
    /// <summary>
    /// The user bulk update Model.
    /// </summary>
    public class UserBulkUpdateModel : UserBulkUpdateModelBase
    {
        /// <summary>
        /// Gets or sets the list of user ids required to be updated.
        /// </summary>
        [Required]
        public int[] UserIds { get; set; }
    }
}
