
using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models
{
    /// <summary>
    /// The working schedule detail Model.
    /// </summary>
    public class WorkingScheduleDetailModel
    {
        /// <summary>
        /// Gets or sets the day in week.
        /// 0 = Sun, 1 = Mon, 2 = Tue, 3 = Wed, 4 = Thu, 5 = Fri, 6 = Sat
        /// </summary>
        [Required]
        public int DayInWeek { get; set; }

        /// <summary>
        /// Gets or sets whether closed or not.
        /// 0 = Closed, 1 = All day, 2 = Custom 
        /// </summary>
        public int ScheduleType { get; set; } = 2;

        /// <summary>
        /// Gets or sets the start time.
        /// </summary>
        [Required]
        [MaxLength(10)]
        public string StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time.
        /// </summary>
        [Required]
        [MaxLength(10)]
        public string EndTime { get; set; }

        /// <summary>
        /// Gets or sets the IsEnable.
        /// </summary>
        public bool IsEnable { get; set; }
    }
}
