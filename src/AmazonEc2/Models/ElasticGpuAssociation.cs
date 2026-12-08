using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ElasticGpuAssociation
{
    /// <summary>
    /// The ID of the Elastic Graphics accelerator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticGpuId")]
    public string? ElasticGpuId { get; init; }

    /// <summary>
    /// The ID of the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticGpuAssociationId")]
    public string? ElasticGpuAssociationId { get; init; }

    /// <summary>
    /// The state of the association between the instance and the Elastic Graphics accelerator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticGpuAssociationState")]
    public string? ElasticGpuAssociationState { get; init; }

    /// <summary>
    /// The time the Elastic Graphics accelerator was associated with the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticGpuAssociationTime")]
    public string? ElasticGpuAssociationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
