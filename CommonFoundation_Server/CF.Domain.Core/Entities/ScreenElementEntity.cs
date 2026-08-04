using System.Collections.Generic;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The screen element entity.
    /// Screen elements represents each element on screen.
    /// e.g. Add New, Edit, Export and input elements on model forms.
    /// </summary>
    public class ScreenElementEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the screen element name.
        /// </summary>
        public string ScreenElementName { get; set; }

        /// <summary>
        /// Gets or sets the screen id.
        /// </summary>
        public int ScreenId { get; set; }

        /// <summary>
        /// Gets or sets the screen.
        /// </summary>
        public ScreenEntity Screen { get; set; }

        /// <summary>
        /// Gets or sets the role screen elements.
        /// </summary>
        public ICollection<RoleScreenElementEntity> RoleScreenElements { get; set; }
    }
}
