using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class LocalizationEntity : BaseEntity
    {
        /// <summary>
        /// Get or set English.
        /// </summary>
        [StringLength(1000)]
        public string Key { get; set; }

        /// <summary>
        /// Get or set English.
        /// </summary>
        [StringLength(1000)]
        public string English { get; set; }

        /// <summary>
        /// Get or set Greek.
        /// </summary>
        [StringLength(1000)]
        public string? Greek { get; set; }

        /// <summary>
        /// Get or set Spanish.
        /// </summary>
        [StringLength(1000)]
        public string? Spanish { get; set; }

        /// <summary>
        /// Get or set IsConfigurationalData.
        /// </summary>
        public bool IsConfigurationalData { get; set; }

        /// <summary>
        /// Gets or sets screen id
        /// </summary>
        public int? ScreenId { get; set; }

        /// <summary>
        /// Gets or sets screen entity
        /// </summary>
        public ScreenEntity Screen { get; set; }
    }
}
