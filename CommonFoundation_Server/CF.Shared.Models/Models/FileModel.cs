using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models
{
    /// <summary>
    /// The file model.
    /// Used to sent file from http request to api server.
    /// </summary>
    public class FileModel
    {
        /// <summary>
        /// Gets or sets the file from form http request.
        /// </summary>
        [Required]
        public IFormFile File { get; set; }
    }
}
