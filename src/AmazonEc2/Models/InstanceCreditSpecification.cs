using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record InstanceCreditSpecification
{
    /// <summary>
    /// The ID of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The credit option for CPU usage of the instance. Valid values: standard | unlimited
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CpuCredits")]
    public string? CpuCredits { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
