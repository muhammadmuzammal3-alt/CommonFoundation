
using System.Collections.Generic;
using System.Linq;

namespace CF.Shared.Models.Privileges
{
    /// <summary>
    /// Read Column privileges Model used from get request.
    /// </summary>
    public class ReadColPrivilegesModel : ColumnsModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReadColPrivilegesModel"/> class.
        /// </summary>
        public ReadColPrivilegesModel()
        {
            AllowedColumns = new List<string>();
        }

        /// <summary>
        /// Gets or sets the screen name.
        /// </summary>
        public string ScreenName { get; set; }

        /// <summary>
        /// Gets the allowed column names array.
        /// </summary>
        public List<string> AllowedColumns { get; set; }

        /// <summary>
        /// Adds the allowed column name.
        /// </summary>
        /// <param name="name">The name of the allowed column.</param>
        public void AddAllowedColumn(string name)
        {
            AllowedColumns.Add(name);
        }

        /// <summary>
        /// Checks if Allowed column exists or not.
        /// </summary>
        /// <param name="name">The column name.</param>
        /// <returns>A bool.</returns>
        public bool AllowedColumnExists(string name)
        {
            return AllowedColumns.FirstOrDefault(x => x == name) != null;
        }
    }
}
