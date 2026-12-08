using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionGetVpnConnectionDeviceSampleConfigurationRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "GetVpnConnectionDeviceSampleConfiguration";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The VpnConnectionId specifies the Site-to-Site VPN connection used for the sample configuration.
    /// </summary>
    [JsonPropertyName("VpnConnectionId")]
    public required string VpnConnectionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Device identifier provided by the GetVpnConnectionDeviceTypes API.
    /// </summary>
    [JsonPropertyName("VpnConnectionDeviceTypeId")]
    public required string VpnConnectionDeviceTypeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IKE version to be used in the sample configuration file for your customer gateway device. You can specify one of the following versions: ikev1 or ikev2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InternetKeyExchangeVersion")]
    public string? InternetKeyExchangeVersion { get; init; }

    /// <summary>
    /// The type of sample configuration to generate. Valid values are "compatibility" (includes IKEv1) or "recommended" (throws UnsupportedOperationException for IKEv1).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SampleType")]
    public string? SampleType { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
