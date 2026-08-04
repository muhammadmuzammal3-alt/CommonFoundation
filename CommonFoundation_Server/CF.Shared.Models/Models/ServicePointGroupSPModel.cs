using CF.Domain.Core.Entities;

namespace CF.Shared.Models
{
    public class ServicePointGroupSPModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public int Id { get; set; }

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
        public ServicePointGroupModel ServicePointGroup { get; set; }
    }
}
