
namespace CF.Auth.Api.Models
{
    /// <summary>
    /// The user bulk update Model.
    /// </summary>
    public class UserBulkUpdateModelBase
    {
        /// <summary>
        /// Gets or sets the user type id.
        /// Can be omitted or set to null, if not required to update.
        /// </summary>
        public int? UserTypeId { get; set; }

        /// <summary>
        /// Gets or sets the organization id.
        /// Can be omitted or set to null, if not required to update.
        /// </summary>
        public int? OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the user group id.
        /// Can be omitted or set to null, if not required to update.
        /// </summary>
        public int? UserGroupId { get; set; }
    }
}
