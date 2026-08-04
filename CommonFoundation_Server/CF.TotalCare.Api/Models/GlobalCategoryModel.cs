using CF.TotalCare.Domain.Entities;
using System;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// This class is use as a data transfer object 
    /// when retriving Global Category.
    /// </summary>
    public class GlobalCategoryModel
    {
        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the Parent Id.
        /// </summary>
        public long? ParentId { get; set; }

        /// <summary>
        /// Gets or sets the Sequence Id.
        /// </summary>
        public long SequenceId { get; set; }

        /// <summary>
        /// Gets or sets the InverseParent.
        /// </summary>
        public List<GlobalCategoryModel> InverseParent { get; set; }

        /// <summary>
        /// Gets or sets the IsOpen.
        /// </summary>
        public bool IsOpen { get; set; }

        /// <summary>
        /// Gets or sets the IsSelected.
        /// </summary>
        public bool IsSelected { get; set; }

        /// <summary>
        /// Gets or sets the Path.
        /// </summary>
        public string Path { get; set; }
    }
}
