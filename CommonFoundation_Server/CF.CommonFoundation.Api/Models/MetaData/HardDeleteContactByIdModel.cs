using System.ComponentModel.DataAnnotations;

namespace CF.CommonFoundation.Api.Models.MetaData
{
    /// <summary>
    /// HardDeleteContactByIdModel
    /// </summary>
    public class HardDeleteContactByIdModel
    {
        /// <summary>
        /// Get or Set Id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Get or Set ApplyChanges
        /// </summary>
        [Required]
        public bool? ApplyChanges { get; set; }

        /// <summary>
        /// AssociatedEntities
        /// </summary>
        public int AssociatedEntities { get; set; }

    }
}
