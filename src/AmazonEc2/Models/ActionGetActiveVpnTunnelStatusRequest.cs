using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionGetActiveVpnTunnelStatusRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "GetActiveVpnTunnelStatus";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the VPN connection for which to retrieve the active tunnel status.
    /// </summary>
    [JsonPropertyName("VpnConnectionId")]
    public required string VpnConnectionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The external IP address of the VPN tunnel for which to retrieve the active status.
    /// </summary>
    [JsonPropertyName("VpnTunnelOutsideIpAddress")]
    public required string VpnTunnelOutsideIpAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
