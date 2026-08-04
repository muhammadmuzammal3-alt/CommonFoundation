using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class ConsoleBaseModel
    {
        
        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        [Required]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the AddToDashboard.
        /// </summary>
        [Required]
        public bool AddToDashboard { get; set; }

        /// <summary>
        /// Gets or sets the Colour Id.
        /// </summary>
        public long? ColourId { get; set; }

        /// <summary>
        /// Gets or sets the NoOfServicePointsApplied.
        /// </summary>
        public long NoOfServicePointsApplied { get; set; }

        /// <summary>
        /// Gets or sets the ViewType Id.
        /// </summary>
        [Required]
        public long? ViewTypeId { get; set; }

        /// <summary>
        /// Gets or sets the IsActive.
        /// </summary>
        public bool? IsActive { get; set; }
    }
}
