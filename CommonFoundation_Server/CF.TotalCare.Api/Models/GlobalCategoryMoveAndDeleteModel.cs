using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// This class is use as a data transfer object 
    /// when moving and deleting Global Category.
    /// </summary>
    public class GlobalCategoryMoveAndDeleteModel
    {
        /// <summary>
        /// Gets or sets the Tree.
        /// </summary>
        [Required]
        public List<TreeModel> Tree { get; set; }
    }
}