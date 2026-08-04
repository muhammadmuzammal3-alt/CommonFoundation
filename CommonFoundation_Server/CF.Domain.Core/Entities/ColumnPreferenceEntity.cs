
namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The column preferences entity.
    /// </summary>
    public class ColumnPreferenceEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the screen id.
        /// </summary>
        public int ScreenId { get; set; }

        /// <summary>
        /// Gets or sets the column name.
        /// </summary>
        public string ColumnName { get; set; }

        /// <summary>
        /// Gets or sets the user.
        /// </summary>
        public UserEntity User { get; set; }

        /// <summary>
        /// Gets or sets the screen.
        /// </summary>
        public ScreenEntity Screen { get; set; }
    }
}
