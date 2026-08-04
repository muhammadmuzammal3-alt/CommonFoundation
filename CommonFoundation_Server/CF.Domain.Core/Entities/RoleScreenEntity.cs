
namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The role screen entity.
    /// </summary>
    public class RoleScreenEntity : BaseEntity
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
        /// Gets or sets the role id.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Gets or sets the role.
        /// </summary>
        public RoleEntity Role { get; set; }

        /// <summary>
        /// Gets or sets the screen id.
        /// </summary>
        public int ScreenId { get; set; }

        /// <summary>
        /// Gets or sets the screen.
        /// </summary>
        public ScreenEntity Screen { get; set; }

        /// <summary>
        /// 0 = Not Shown, 1 = admin, 2 = custom
        /// </summary>
        public int Privilege { get; set; }

        /// <summary>
        /// Have no privilege.
        /// </summary>
        /// <returns>A bool.</returns>
        public bool HasNoPrivilege()
        {
            return Privilege == NO_PRIVILEGE;
        }

        /// <summary>
        /// Have admin privilege.
        /// </summary>
        /// <returns>A bool.</returns>
        public bool HasAdminPrivilege()
        {
            return Privilege == ADMIN_PRIVILEGE;
        }

        /// <summary>
        /// Have custom privilege.
        /// </summary>
        /// <returns>A bool.</returns>
        public bool HasCustomPrivilege()
        {
            return Privilege == CUSTOM_PRIVILEGE;
        }

        /// <summary>
        /// Have admin or custom privilege.
        /// </summary>
        /// <returns>A bool.</returns>
        public bool HasAdminOrCustomPrivilege()
        {
            return Privilege == ADMIN_PRIVILEGE || Privilege == CUSTOM_PRIVILEGE;
        }
    }
}
