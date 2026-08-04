using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Shared.Models.Models
{
    public class TranslationViewModel
    {
        /// <summary>
        /// Get or set Translation
        /// </summary>
        public TranslationModelBase Translations { get; set; }

        /// <summary>
        /// Get or set is view
        /// </summary>
        public bool IsView { get; set; }
    }
}
