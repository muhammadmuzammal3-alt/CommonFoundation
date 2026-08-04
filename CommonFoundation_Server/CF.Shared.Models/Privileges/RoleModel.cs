namespace CF.Shared.Models.Privileges
{
    /// <summary>
    /// The role full model.
    /// </summary>
    public class RoleModel : RoleBaseModel
    {
        /// <summary>
        /// Gets or sets the role id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether role is active or not.
        /// </summary>
        public bool? IsActive { get; set; }
    }
}
