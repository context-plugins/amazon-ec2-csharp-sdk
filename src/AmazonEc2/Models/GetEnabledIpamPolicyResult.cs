using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record GetEnabledIpamPolicyResult
{
    /// <summary>
    /// Indicates whether the IPAM policy is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPolicyEnabled")]
    public bool? IpamPolicyEnabled { get; init; }

    /// <summary>
    /// The ID of the enabled IPAM policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPolicyId")]
    public string? IpamPolicyId { get; init; }

    /// <summary>
    /// The entity that manages the IPAM policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedBy")]
    public ManagedByGetEnabledIpamPolicyResult? ManagedBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
