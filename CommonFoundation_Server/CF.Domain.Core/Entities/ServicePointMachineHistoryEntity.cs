
namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The service point machine history entity.
    /// </summary>
    public class ServicePointMachineHistoryEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the machine id.
        /// </summary>
        public int MachineId { get; set; }

        /// <summary>
        /// Gets or sets the service point id.
        /// </summary>
        public int ServicePointId { get; set; }

        /// <summary>
        /// Gets or sets the Machine.
        /// </summary>
        public MachineEntity Machine { get; set; }

        /// <summary>
        /// Gets or sets the service point.
        /// </summary>
        public ServicePointEntity ServicePoint { get; set; }
    }
}
