using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Shared.Models.Models
{
    public class ServicePointUpdateModel : IdCodeNameModelBase
    {
        /// <summary>
        /// Gets or sets the message cataloge id.
        /// </summary>
        public long? MessageCatalogeId { get; set; }

        /// <summary>
        /// Gets or sets DowntimeMessageCategoryId
        /// </summary>
        public long? DowntimeMessageCategoryId { get; set; }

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
        /// Gets or sets a value IsActivated.
        /// </summary>
        public bool IsActivated { get; set; }

        /// <summary>
        /// Gets or sets the ip address.
        /// </summary>
        public string IPAddress { get; set; }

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
    }
}
