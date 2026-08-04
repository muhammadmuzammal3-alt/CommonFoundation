namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The role screen element entity.
    /// </summary>
    public class RoleScreenElementEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the role id.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Gets or sets the role.
        /// </summary>
        public RoleEntity Role { get; set; }

        /// <summary>
        /// Gets or sets the screen element id.
        /// </summary>
        public int ScreenElementId { get; set; }

        /// <summary>
        /// Gets or sets the screen element.
        /// </summary>
        public ScreenElementEntity ScreenElement { get; set; }

        /// <summary>
        /// 0 = Not Shown, 1 = readonly, 2 = Full control
        /// </summary>
        public int Privilege { get; set; }
    }
}
