using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record SpotFleetRequestConfig
{
    /// <summary>
    /// The progress of the Spot Fleet request. If there is an error, the status is error. After all requests are placed, the status is pending_fulfillment. If the size of the fleet is equal to or greater than its target capacity, the status is fulfilled. If the size of the fleet is decreased, the status is pending_termination while Spot Instances are terminating.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActivityStatus")]
    public ActivityStatusAmazonElasticComputeCloudSpotFleetRequestApi? ActivityStatus { get; init; }

    /// <summary>
    /// The creation date and time of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTime")]
    public DateTimeOffset? CreateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotFleetRequestConfig")]
    public SpotFleetRequestConfigDataAmazonElasticComputeCloudSpotFleetRequestApi? SpotFleetRequestConfigValue { get; init; }

    /// <summary>
    /// The ID of the Spot Fleet request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotFleetRequestId")]
    public string? SpotFleetRequestId { get; init; }

    /// <summary>
    /// The state of the Spot Fleet request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotFleetRequestState")]
    public SpotFleetRequestState? SpotFleetRequestState { get; init; }

    /// <summary>
    /// The tags for a Spot Fleet resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SpotFleetRequestConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActivityStatus.ValueEquals(other.ActivityStatus)
            && CreateTime.ValueEquals(other.CreateTime)
            && SpotFleetRequestConfigValue.ValueEquals(other.SpotFleetRequestConfigValue)
            && SpotFleetRequestId.ValueEquals(other.SpotFleetRequestId)
            && SpotFleetRequestState.ValueEquals(other.SpotFleetRequestState)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActivityStatus);
        hash.AddValue(CreateTime);
        hash.AddValue(SpotFleetRequestConfigValue);
        hash.AddValue(SpotFleetRequestId);
        hash.AddValue(SpotFleetRequestState);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
