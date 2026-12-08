using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record PublicIpv4PoolRange
{
    /// <summary>
    /// The first IP address in the range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstAddress")]
    public string? FirstAddress { get; init; }

    /// <summary>
    /// The last IP address in the range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastAddress")]
    public string? LastAddress { get; init; }

    /// <summary>
    /// The number of addresses in the range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddressCount")]
    public int? AddressCount { get; init; }

    /// <summary>
    /// The number of available addresses in the range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailableAddressCount")]
    public int? AvailableAddressCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
