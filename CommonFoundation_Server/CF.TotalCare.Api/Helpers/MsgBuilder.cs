using CF.TotalCare.Api.Constants;
using CF.TotalCare.Api.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace CF.TotalCare.Api.Helpers
{
    /// <summary>
    /// The msg builder.
    /// </summary>
    public static class MsgBuilder
    {
        /// <summary>
        /// Builds the response message.
        /// </summary>
        /// <param name="key">The dictionary key.</param>
        /// <param name="messageId">The message id.</param>
        /// <param name="clientId">The client id.</param>
        /// <param name="status">The status.</param>
        /// <returns>A string.</returns>
        public static string BuildResponseMessage(string key, string messageId, string clientId, string status)
        {
            var dictionary = new Dictionary<string, MessageResponseModel>
            {
                [key] = new MessageResponseModel
                {
                    MessageId = messageId,
                    ClientId = clientId,
                    MsgProcessingStatus = status
                }
            };
            return JsonConvert.SerializeObject(dictionary);
        }

        /// <summary>
        /// Builds the heartbeat request.
        /// </summary>
        /// <param name="messageId">The message id.</param>
        /// <returns>A string.</returns>
        public static string BuildHeartbeatRequest()
        {
            var dictionary = new Dictionary<string, HeartbeatRequestModel>
            {
                [MessageConstants.HeartbeatRequest] = new HeartbeatRequestModel
                {
                    MessageId = GetSHA256HexValue(GetUniqueId())
                }
            };
            return JsonConvert.SerializeObject(dictionary);
        }

        /// <summary>
        /// Gets the sha256 hex value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>A string.</returns>
        private static string GetSHA256HexValue(string value)
        {
            var sb = new StringBuilder();

            using (var hash = SHA256.Create())
            {
                var encoding = Encoding.UTF8;
                var result = hash.ComputeHash(encoding.GetBytes(value));

                foreach (var b in result)
                    sb.Append(b.ToString("x2"));
            }

            return sb.ToString();
        }

        /// <summary>
        /// Gets the unique id.
        /// </summary>
        /// <returns>A string.</returns>
        private static string GetUniqueId()
        {
            return $"{GetGuid()}{GetGuid()}";
        }

        /// <summary>
        /// Gets the guid.
        /// </summary>
        /// <returns>A string.</returns>
        private static string GetGuid()
        {
            return Guid.NewGuid().ToString().Replace("-", string.Empty);
        }
    }
}
