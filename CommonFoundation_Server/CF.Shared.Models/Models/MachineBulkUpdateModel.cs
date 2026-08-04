using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models.Models
{
    /// <summary>
    /// The machine bulk update Model.
    /// It will be used for updating multiple machines.
    /// </summary>
    public class MachineBulkUpdateModel : MachineBulkUpdateBaseModel
    {
        /// <summary>
        /// Gets or sets the list of machine ids to be updated.
        /// </summary>
        [Required]
        public int[] MachineIds { get; set; }
    }
}
