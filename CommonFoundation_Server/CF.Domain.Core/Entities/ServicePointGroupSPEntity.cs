
namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The n-n relation between ServicePointGroups and ServicePoints entities.
    /// </summary>
    public class ServicePointGroupSPEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the ServicePointGroupId.
        /// </summary>
        public int ServicePointGroupId { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointId.
        /// </summary>
        public int ServicePointId { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointGroup.
        /// </summary>
        public ServicePointGroupEntity ServicePointGroup { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoint.
        /// </summary>
        public ServicePointEntity ServicePoint { get; set; }
    }
}
