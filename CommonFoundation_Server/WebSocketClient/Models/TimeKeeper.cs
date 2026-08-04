using System;

namespace TMA.Simulated.Models
{
    /// <summary>
    /// The time keeper.
    /// </summary>
    public class TimeKeeper
    {
        /// <summary>
        /// Gets or sets the activity time.
        /// </summary>
        public DateTime ActivityTime { get; set; } = DateTime.Now;
    }
}
