using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models.Privileges
{
    /// <summary>
    /// The role screen element Model.
    /// </summary>
    public class RoleScreenElementModel
    {
        /// <summary>
        /// NONE
        /// </summary>
        public const int NONE = 0;

        /// <summary>
        /// READ_ONLY
        /// </summary>
        public const int READ_ONLY = 1;

        /// <summary>
        /// FULL_CONTROL
        /// </summary>
        public const int FULL_CONTROL = 2;

        /// <summary>
        /// Gets or sets the role screen element Id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Element Name.
        /// </summary>
        public string ElementName { get; set; }

        /// <summary>
        /// Gets or sets the Priviliges.
        /// 0 = None, 1 = Read only, 2 = Full control
        /// </summary>
        [Required]
        public int Priviliges { get; set; }

        /// <summary>
        /// Gets or sets the Role Id.
        /// </summary>
        [Required]
        public int RoleId { get; set; }

        /// <summary>
        /// Gets or sets the Screen Element Id.
        /// </summary>
        [Required]
        public int ScreenElementId { get; set; }

        /// <summary>
        /// Is allowed or not.
        /// </summary>
        /// <returns>A bool.</returns>
        public bool IsNotAllowed
        {
            get
            {
                return Priviliges == NONE;
            }
        }

        /// <summary>
        /// Check if assigned privilege of role screen element is READ_ONLY.
        /// </summary>
        /// <returns>A bool.</returns>
        public bool IsReadOnly
        {
            get
            {
                return Priviliges == READ_ONLY;
            }
        }

        /// <summary>
        /// Check if assigned privilege of role screen element is FULL_CONTROL.
        /// </summary>
        /// <returns>A bool.</returns>
        public bool IsModifiable
        {
            get
            {
                return Priviliges == FULL_CONTROL;
            }
        }
    }
}