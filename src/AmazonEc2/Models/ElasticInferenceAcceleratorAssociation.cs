using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ElasticInferenceAcceleratorAssociation
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the elastic inference accelerator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticInferenceAcceleratorArn")]
    public string? ElasticInferenceAcceleratorArn { get; init; }

    /// <summary>
    /// The ID of the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticInferenceAcceleratorAssociationId")]
    public string? ElasticInferenceAcceleratorAssociationId { get; init; }

    /// <summary>
    /// The state of the elastic inference accelerator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticInferenceAcceleratorAssociationState")]
    public string? ElasticInferenceAcceleratorAssociationState { get; init; }

    /// <summary>
    /// The time at which the elastic inference accelerator is associated with an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticInferenceAcceleratorAssociationTime")]
    public DateTimeOffset? ElasticInferenceAcceleratorAssociationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
