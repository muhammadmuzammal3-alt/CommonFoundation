
namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The inactivation reason entity.
    /// </summary>
    public class InactivationReasonEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        public string Code { get; set; }
    }
}
