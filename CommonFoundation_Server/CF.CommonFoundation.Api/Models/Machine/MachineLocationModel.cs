using CF.Shared.Models;
using System.ComponentModel.DataAnnotations;

namespace CF.CommonFoundation.Api.Models
{
    /// <summary>
    /// The machine location Model.
    /// </summary>
    public class MachineLocationModel
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the machine id.
        /// </summary>
        [Required]
        public int MachineId { get; set; }

        /// <summary>
        /// Gets or sets the location id.
        /// </summary>
        [Required]
        public int LocationId { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// Utc format.
        /// </summary>
        [Required]
        public long StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// Utc format.
        /// </summary>
        public long? EndDate { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Gets or sets the location.
        /// </summary>
        public LocationModel Location { get; set; }
    }
}
