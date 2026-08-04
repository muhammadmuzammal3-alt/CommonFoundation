
namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The role screen column entity.
    /// </summary>
    public class RoleScreenColumnEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the role id.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Gets or sets the screen column id.
        /// </summary>
        public int ScreenColumnId { get; set; }

        /// <summary>
        /// Gets or sets the role.
        /// </summary>
        public RoleEntity Role { get; set; }

        /// <summary>
        /// Gets or sets the screen column.
        /// </summary>
        public ScreenColumnEntity ScreenColumn { get; set; }
    }
}
