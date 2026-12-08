using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CreateSnapshotsRequest
{
    /// <summary>
    /// A description propagated to every snapshot specified by the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonPropertyName("InstanceSpecification")]
    public required InstanceSpecification InstanceSpecification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Only supported for instances on Outposts. If the source instance is not on an Outpost, omit this parameter. To create the snapshots on the same Outpost as the source instance, specify the ARN of that Outpost. The snapshots must be created on the same Outpost as the instance. To create the snapshots in the parent Region of the Outpost, omit this parameter. For more information, see Create local snapshots from volumes on an Outpost in the Amazon EBS User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// Tags to apply to every snapshot specified by the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// Copies the tags from the specified volume to corresponding snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CopyTagsFromSource")]
    public CopyTagsFromSource? CopyTagsFromSource { get; init; }

    /// <summary>
    /// Only supported for instances in Local Zones. If the source instance is not in a Local Zone, omit this parameter. To create local snapshots in the same Local Zone as the source instance, specify local. To create regional snapshots in the parent Region of the Local Zone, specify regional or omit this parameter. Default value: regional
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public LocationVariantHpjwps? Location { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateSnapshotsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && InstanceSpecification.ValueEquals(other.InstanceSpecification)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && DryRun.ValueEquals(other.DryRun)
            && CopyTagsFromSource.ValueEquals(other.CopyTagsFromSource)
            && Location.ValueEquals(other.Location)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(InstanceSpecification);
        hash.AddValue(OutpostArn);
        hash.AddValue(TagSpecifications);
        hash.AddValue(DryRun);
        hash.AddValue(CopyTagsFromSource);
        hash.AddValue(Location);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
