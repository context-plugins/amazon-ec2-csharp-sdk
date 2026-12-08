using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayMeteringPolicy
{
    /// <summary>
    /// The ID of the transit gateway metering policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayMeteringPolicyId")]
    public string? TransitGatewayMeteringPolicyId { get; init; }

    /// <summary>
    /// The ID of the transit gateway associated with the metering policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayId")]
    public string? TransitGatewayId { get; init; }

    /// <summary>
    /// The IDs of the middlebox attachments associated with the metering policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MiddleboxAttachmentIds")]
    public IReadOnlyList<string>? MiddleboxAttachmentIds { get; init; }

    /// <summary>
    /// The state of the transit gateway metering policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyApi? State { get; init; }

    /// <summary>
    /// The date and time when the metering policy update becomes effective.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateEffectiveAt")]
    public DateTimeOffset? UpdateEffectiveAt { get; init; }

    /// <summary>
    /// The tags assigned to the transit gateway metering policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransitGatewayMeteringPolicy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TransitGatewayMeteringPolicyId.ValueEquals(other.TransitGatewayMeteringPolicyId)
            && TransitGatewayId.ValueEquals(other.TransitGatewayId)
            && MiddleboxAttachmentIds.ValueEquals(other.MiddleboxAttachmentIds)
            && State.ValueEquals(other.State)
            && UpdateEffectiveAt.ValueEquals(other.UpdateEffectiveAt)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TransitGatewayMeteringPolicyId);
        hash.AddValue(TransitGatewayId);
        hash.AddValue(MiddleboxAttachmentIds);
        hash.AddValue(State);
        hash.AddValue(UpdateEffectiveAt);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
