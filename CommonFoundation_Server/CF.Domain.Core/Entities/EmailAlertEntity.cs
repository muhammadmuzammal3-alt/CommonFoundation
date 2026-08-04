using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class EmailAlertEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the IsEmailAlertActive.
        /// </summary>
        public bool IsEmailAlertActive { get; set; }

        /// <summary>
        /// Gets or sets the SMTPServer.
        /// </summary>
        [StringLength(200)]
        public string SmtpServer { get; set; }

        /// <summary>
        /// Gets or sets the Port.
        /// </summary>
        public int? Port { get; set; }

        /// <summary>
        /// Gets or sets the Username.
        /// </summary>
        [StringLength(200)]
        public string Username { get; set; }

        /// <summary>
        /// Gets or sets the Password.
        /// </summary>
        [StringLength(200)]
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets the 1 = None, 2 = TLS, if available, 3 = TLS, 4 = SSL.
        /// </summary>
        public int? ConnectionSecurityId { get; set; }

        /// <summary>
        /// Gets or sets the geographical dept.
        /// </summary>
        public ConnectionSecurityEntity ConnectionSecurity { get; set; }

        /// <summary>
        /// Gets or sets the UserServerAuthentication.
        /// </summary>
        public bool UserSecureAuthentication { get; set; }

        /// <summary>
        /// Gets or sets the SenderEmail.
        /// </summary>
        [StringLength(200)]
        public string SenderEmail { get; set; }
    }
}
