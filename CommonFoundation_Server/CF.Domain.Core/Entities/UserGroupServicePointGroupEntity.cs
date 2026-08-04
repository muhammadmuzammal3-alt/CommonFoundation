
namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The n-n relation between UserGroup and ServicePointGroup entity.
    /// </summary>
    public class UserGroupServicePointGroupEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the user group id.
        /// </summary>
        public int UserGroupId { get; set; }

        /// <summary>
        /// Gets or sets the service point group id.
        /// </summary>
        public int ServicePointGroupId { get; set; }

        /// <summary>
        /// Gets or sets the user group.
        /// </summary>
        public UserGroupEntity UserGroup { get; set; }

        /// <summary>
        /// Gets or sets the service point group.
        /// </summary>
        public ServicePointGroupEntity ServicePointGroup { get; set; }
    }
}
