using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record NetworkInterfacePrivateIpAddress
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Association")]
    public NetworkInterfaceAssociation? Association { get; init; }

    /// <summary>
    /// Indicates whether this IPv4 address is the primary private IPv4 address of the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Primary")]
    public bool? Primary { get; init; }

    /// <summary>
    /// The private DNS name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsName")]
    public string? PrivateDnsName { get; init; }

    /// <summary>
    /// The private IPv4 address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddress")]
    public string? PrivateIpAddress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
