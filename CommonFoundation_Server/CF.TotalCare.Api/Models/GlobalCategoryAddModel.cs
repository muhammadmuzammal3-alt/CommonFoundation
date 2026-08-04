using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// This class is use as a data transfer object 
    /// when adding new global category.
    /// </summary>
    public class GlobalCategoryAddModel
    {
        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        [Required]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the Parent Id.
        /// </summary>
        public long? ParentId { get; set; }

        /// <summary>
        /// Gets or sets the Sequence Id.
        /// </summary>
        public long SequenceId { get; set; }

        /// <summary>
        /// Gets or sets the Tree.
        /// </summary>
        public List<TreeModel> Tree { get; set; }
    }
}
