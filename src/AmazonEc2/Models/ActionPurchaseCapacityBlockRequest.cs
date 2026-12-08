using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionPurchaseCapacityBlockRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "PurchaseCapacityBlock";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The tags to apply to the Capacity Block during launch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// The ID of the Capacity Block offering.
    /// </summary>
    [JsonPropertyName("CapacityBlockOfferingId")]
    public required string CapacityBlockOfferingId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of operating system for which to reserve capacity.
    /// </summary>
    [JsonPropertyName("InstancePlatform")]
    public required InstancePlatformVariantFjzewc InstancePlatform
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionPurchaseCapacityBlockRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && CapacityBlockOfferingId.ValueEquals(other.CapacityBlockOfferingId)
            && InstancePlatform.ValueEquals(other.InstancePlatform)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(TagSpecifications);
        hash.AddValue(CapacityBlockOfferingId);
        hash.AddValue(InstancePlatform);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
