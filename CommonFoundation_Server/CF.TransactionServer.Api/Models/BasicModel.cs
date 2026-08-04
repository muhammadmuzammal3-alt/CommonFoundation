using System;
using System.ComponentModel.DataAnnotations;

namespace TestPlugin.PickUP
{
    /// <summary>
    /// The Basic Model
    /// </summary>
    public class BasicModel
    {
        /// <summary>
        /// DB Id
        /// </summary>
        [Required]
        public Guid Id { get; set; }

        /// <summary>
        /// Create Time
        /// </summary>
        [Required]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// Create User
        /// </summary>
        /// 
        [Required]
        public string CreateUser { get; set; }

        /// <summary>
        /// Update Time
        /// </summary>
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// Update User
        /// </summary>
        public string UpdateUser { get; set; }

        /// <summary>
        /// Concurrency index
        /// </summary>
        /// 
        [Required]
        public long Concurrent { get; set; }

    }
}
