namespace CF.Communication.Api.Services.Email.SMTP
{
    /// <summary>
    /// The SMTP options.
    /// </summary>
    public class SMTPOptions
    {
        /// <summary>
        /// Gets or sets the server.
        /// </summary>
        public string Server { get; set; }

        /// <summary>
        /// Gets or sets the port.
        /// </summary>
        public int Port { get; set; }

        /// <summary>
        /// Gets or sets the username.
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets the Encryption Key.
        /// </summary>
        public string EncryptionKey { get; set; }

        /// <summary>
        /// Gets or sets the from email address.
        /// </summary>
        public string From { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether SSL enabled.
        /// </summary>
        public bool SSLEnabled { get; set; }

        /// <summary>
        /// Gets or sets the display name.
        /// </summary>
        public string DisplayName { get; set; }
    }
}
