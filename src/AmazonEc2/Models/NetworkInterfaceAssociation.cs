using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record NetworkInterfaceAssociation
{
    /// <summary>
    /// The allocation ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationId")]
    public string? AllocationId { get; init; }

    /// <summary>
    /// The association ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociationId")]
    public string? AssociationId { get; init; }

    /// <summary>
    /// The ID of the Elastic IP address owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpOwnerId")]
    public string? IpOwnerId { get; init; }

    /// <summary>
    /// The public DNS name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicDnsName")]
    public string? PublicDnsName { get; init; }

    /// <summary>
    /// The address of the Elastic IP address bound to the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicIp")]
    public string? PublicIp { get; init; }

    /// <summary>
    /// The customer-owned IP address associated with the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerOwnedIp")]
    public string? CustomerOwnedIp { get; init; }

    /// <summary>
    /// The carrier IP address associated with the network interface. This option is only available when the network interface is in a subnet which is associated with a Wavelength Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CarrierIp")]
    public string? CarrierIp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
