
namespace CF.Shared.Models.Models
{
    /// <summary>
    /// The machine bulk update Model.
    /// It will be used for updating multiple machines.
    /// </summary>
    public class MachineBulkUpdateBaseModel
    {
        /// <summary>
        /// Gets or sets the machine configuration id.
        /// </summary>
        public int? ConfigId { get; set; }
    }
}
