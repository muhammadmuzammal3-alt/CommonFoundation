using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// This class is use as a data transfer object 
    /// when updating existing Global Category.
    /// </summary>
    public class GlobalCategoryUpdateModel : GlobalCategoryAddModel
    {
        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the IsActive.
        /// </summary>
        public bool? IsActive { get; set; }
    }
}
