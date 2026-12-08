using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionModifyVpnTunnelCertificateRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyVpnTunnelCertificate";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the Amazon Web Services Site-to-Site VPN connection.
    /// </summary>
    [JsonPropertyName("VpnConnectionId")]
    public required string VpnConnectionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The external IP address of the VPN tunnel.
    /// </summary>
    [JsonPropertyName("VpnTunnelOutsideIpAddress")]
    public required string VpnTunnelOutsideIpAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
