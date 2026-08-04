using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using WebSocketClient.Models;

public static class Factory
{
    public static readonly string TerminalMonitoringMessage = nameof(TerminalMonitoringMessage);

    public static object  GetLoadingIncidentMsg(string clientId)
    {
        return GetMessage(TerminalMonitoringMessage, clientId);
    }

    private static object GetMessage(string key, string clientId)
    {
        return new Dictionary<string, KioskIncident>
        {
            [key] = GetIncident(clientId)
        };
    }

    private static KioskIncident GetIncident(string clientId)
    {
        var loadingIncidentMsg = new KioskIncident
        {
            MessageId = GetSHA256HexValue(GetUniqueId()),
            ClientId = clientId,
            DateTimeOccured = DateTime.Now.ToUniversalTime().Ticks,
            MessageCode = "AP000200",
            Description = "Application Loading",
            TerminalVendor = "Unixfor",
            TerminalType = "APS"
        };
        return loadingIncidentMsg;
    }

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

    public static string GetUniqueId()
    {
        return $"{GetGuid()}{GetGuid()}";
    }

    private static string GetGuid()
    {
        return Guid.NewGuid().ToString().Replace("-", string.Empty);
    }
}
