using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record AllocateAddressResult
{
    /// <summary>
    /// The ID that represents the allocation of the Elastic IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationId")]
    public string? AllocationId { get; init; }

    /// <summary>
    /// The ID of an address pool that you own.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicIpv4Pool")]
    public string? PublicIpv4Pool { get; init; }

    /// <summary>
    /// The set of Availability Zones, Local Zones, or Wavelength Zones from which Amazon Web Services advertises IP addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkBorderGroup")]
    public string? NetworkBorderGroup { get; init; }

    /// <summary>
    /// The network (vpc).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Domain")]
    public Domain? Domain { get; init; }

    /// <summary>
    /// The customer-owned IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerOwnedIp")]
    public string? CustomerOwnedIp { get; init; }

    /// <summary>
    /// The ID of the customer-owned address pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerOwnedIpv4Pool")]
    public string? CustomerOwnedIpv4Pool { get; init; }

    /// <summary>
    /// The carrier IP address. Available only for network interfaces that reside in a subnet in a Wavelength Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CarrierIp")]
    public string? CarrierIp { get; init; }

    /// <summary>
    /// The Amazon-owned IP address. Not available when using an address pool that you own.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicIp")]
    public string? PublicIp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
