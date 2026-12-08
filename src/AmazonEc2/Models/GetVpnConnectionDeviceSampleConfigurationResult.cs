using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record GetVpnConnectionDeviceSampleConfigurationResult
{
    /// <summary>
    /// Sample configuration file for the specified customer gateway device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpnConnectionDeviceSampleConfiguration")]
    public string? VpnConnectionDeviceSampleConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
