
using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The screen column entity.
    /// </summary>
    public class ScreenColumnEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the screen id.
        /// </summary>
        public int ScreenId { get; set; }

        /// <summary>
        /// Gets or sets the column name.
        /// </summary>
        public string ColumnName { get; set; }

        /// <summary>
        /// Gets or sets the default order.
        /// </summary>
        public int DefaultOrder { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether default visible or not.
        /// </summary>
        public bool DefaultVisibility { get; set; }

        /// <summary>
        /// Gets or sets the screen.
        /// </summary>
        public ScreenEntity Screen { get; set; }

        /// <summary>
        /// Gets or sets the role screen columns.
        /// </summary>
        public ICollection<RoleScreenColumnEntity> RoleScreenColumns { get; set; }
    }
}
