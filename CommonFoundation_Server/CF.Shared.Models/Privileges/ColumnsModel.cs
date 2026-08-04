
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models.Privileges
{
    /// <summary>
    /// The column preferences Model.
    /// </summary>
    public class ColumnsModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ColumnsModel"/> class.
        /// </summary>
        public ColumnsModel()
        {
            ColumnNames = new List<string>();
        }

        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        [Required]
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the screen id.
        /// </summary>
        [Required]
        public int ScreenId { get; set; }

        /// <summary>
        /// Gets or sets the column names.
        /// </summary>
        [Required]
        public List<string> ColumnNames { get; set; }

        /// <summary>
        /// Gets or sets the FilterType.{1 = Active Only, 2 = All, 3 = Deleted}
        /// </summary>
        public int FilterType { get; set; } = 1;

        /// <summary>
        /// Adds the column name.
        /// </summary>
        /// <param name="name">The name of the column.</param>
        public void AddColumnName(string name)
        {
            ColumnNames.Add(name);
        }
    }
}
