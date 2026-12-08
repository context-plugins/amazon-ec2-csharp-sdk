using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AddressAttribute
{
    /// <summary>
    /// The public IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicIp")]
    public string? PublicIp { get; init; }

    /// <summary>
    /// [EC2-VPC] The allocation ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationId")]
    public string? AllocationId { get; init; }

    /// <summary>
    /// The pointer (PTR) record for the IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PtrRecord")]
    public string? PtrRecord { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PtrRecordUpdate")]
    public PtrUpdateStatus? PtrRecordUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
