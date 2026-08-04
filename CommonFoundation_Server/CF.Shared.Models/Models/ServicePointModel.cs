
using CF.Shared.Models.Models;
using System.Collections.Generic;

namespace CF.Shared.Models
{
    /// <summary>
    /// The service point Model.
    /// </summary>
    public class ServicePointModel : IdCodeNameModelBase
    {
        /// <summary>
        /// Gets or sets the message cataloge id.
        /// </summary>
        public long? MessageCatalogeId { get; set; }

        /// <summary>
        /// Gets or sets the DowntimeMessageCategoryId.
        /// </summary>
        public long? DowntimeMessageCategoryId { get; set; }

        /// <summary>
        /// Gets or sets the Status.
        /// </summary>
        public short Status { get; set; }

        /// <summary>
        /// Gets or sets the location id.
        /// </summary>
        public int LocationId { get; set; }

        /// <summary>
        /// Gets or sets the working schedule id.
        /// </summary>
        public int WorkingScheduleId { get; set; }

        /// <summary>
        /// Gets or sets the holiday profile id.
        /// </summary>
        public int HolidayProfileId { get; set; }

        /// <summary>
        /// Gets or sets the machine id.
        /// </summary>
        public int MachineId { get; set; }

        /// <summary>
        /// Gets or sets the inactivation date.
        /// </summary>
        public long? InactivationDate { get; set; }

        /// <summary>
        /// Gets or sets the inactivation reason id.
        /// </summary>
        public int? InactivationReasonId { get; set; }

        /// <summary>
        /// Gets or sets the ip address.
        /// </summary>
        public string IPAddress { get; set; }

        /// <summary>
        /// Gets or sets a value IsActivated.
        /// </summary>
        public bool IsActivated { get; set; }

        /// <summary>
        /// Gets or sets the computer name.
        /// </summary>
        public string ComputerName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether ip address is selected.
        /// </summary>
        public bool IsIPAddressSelected { get; set; }

        /// <summary>
        /// Gets or sets the service point group ids.
        /// </summary>
        public int[] ServicePointGroupIds { get; set; }

        /// <summary>
        /// ContactIds
        /// </summary>
        public List<int> ContactIds { get; set; }

        public List<long> ServiceIds { get; set; }

        /// <summary>
        /// Gets or sets the location.
        /// </summary>
        public LocationModel Location { get; set; }

        /// <summary>
        /// Gets or sets the holiday profile.
        /// </summary>
        public HolidayProfileReadModel HolidayProfile { get; set; }

        /// <summary>
        /// Gets or sets the working schedule.
        /// </summary>
        public WorkingScheduleReadModel WorkingSchedule { get; set; }

        /// <summary>
        /// Gets or sets the inactivation reason.
        /// </summary>
        public InactivationReasonModel InactivationReason { get; set; }

        /// <summary>
        /// Gets or sets the machine.
        /// </summary>
        public MachineModel Machine { get; set; }

        /// <summary>
        /// Gets or sets the message catalogue.
        /// </summary>
        public CatalogueModel MessageCatalogue { get; set; }

        /// <summary>
        /// Gets or sets the DowntimeMessageCategory.
        /// </summary>
        public DowntimeCategoryListModel DowntimeMessageCategory { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointGroup.
        /// </summary>
        public ServicePointGroupModel ServicePointGroup
        {
            get
            {
                if (ServicePointGroupSPs?.Count != 0) 
                    return ServicePointGroupSPs?[0].ServicePointGroup;

                else return null;
            }
        }

        /// <summary>
        /// Gets or sets the service point group s ps.
        /// </summary>
        public List<ServicePointGroupSPModel> ServicePointGroupSPs { get; set; }
    }
}
