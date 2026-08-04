
namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The working schedule detail entity.
    /// </summary>
    public class WorkingScheduleDetailEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the working schedule id.
        /// </summary>
        public int WorkingScheduleId { get; set; }

        /// <summary>
        /// Gets or sets the day in week.
        /// 0 = Sun, 1 = Mon, 2 = Tue, 3 = Wed, 4 = Thu, 5 = Fri, 6 = Sat
        /// </summary>
        public int DayInWeek { get; set; }

        /// <summary>
        /// Gets or sets whether closed or not.
        /// 0 = Closed, 1 = All day, 2 = Custom 
        /// </summary>
        public int ScheduleType { get; set; }

        /// <summary>
        /// Gets or sets the start time.
        /// </summary>
        public string StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time.
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// Gets or sets the IsEnable.
        /// </summary>
        public bool IsEnable { get; set; }

        /// <summary>
        /// Gets or sets the working schedule.
        /// </summary>
        public WorkingScheduleEntity WorkingSchedule { get; set; }
    }
}
