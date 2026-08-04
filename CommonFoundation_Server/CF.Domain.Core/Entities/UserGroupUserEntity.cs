
namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The UserGroupUser entity used for n-n relation between UserGroup and User.
    /// </summary>
    public class UserGroupUserEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the user group id.
        /// </summary>
        public int UserGroupId { get; set; }

        /// <summary>
        /// Gets or sets the user.
        /// </summary>
        public UserEntity User { get; set; }

        /// <summary>
        /// Gets or sets the user group.
        /// </summary>
        public UserGroupEntity UserGroup { get; set; }
    }
}
