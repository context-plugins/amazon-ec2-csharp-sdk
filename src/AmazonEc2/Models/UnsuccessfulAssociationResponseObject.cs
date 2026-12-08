using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record UnsuccessfulAssociationResponseObject
{
    /// <summary>
    /// The ID of the application status check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationStatusCheckId")]
    public string? ApplicationStatusCheckId { get; init; }

    /// <summary>
    /// The type of association. Valid values: EC2TAG and INSTANCE_ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociationType")]
    public string? AssociationType { get; init; }

    /// <summary>
    /// The association value. For EC2TAG, the value is formatted as key=value. For INSTANCE_ID, the value is the instance ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociationValue")]
    public string? AssociationValue { get; init; }

    /// <summary>
    /// The reason the association failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reason")]
    public string? Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
