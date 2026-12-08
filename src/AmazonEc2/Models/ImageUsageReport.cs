using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ImageUsageReport
{
    /// <summary>
    /// The ID of the image that was specified when the report was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageId")]
    public string? ImageId { get; init; }

    /// <summary>
    /// The ID of the report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReportId")]
    public string? ReportId { get; init; }

    /// <summary>
    /// The resource types that were specified when the report was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTypes")]
    public IReadOnlyList<ImageUsageResourceType>? ResourceTypes { get; init; }

    /// <summary>
    /// The IDs of the Amazon Web Services accounts that were specified when the report was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountIds")]
    public IReadOnlyList<string>? AccountIds { get; init; }

    /// <summary>
    /// The current state of the report. Possible values: available - The report is available to view. pending - The report is being created and not available to view. error - The report could not be created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// Provides additional details when the report is in an error state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateReason")]
    public string? StateReason { get; init; }

    /// <summary>
    /// The date and time when the report was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The date and time when Amazon EC2 will delete the report (30 days after the report was created).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationTime")]
    public DateTimeOffset? ExpirationTime { get; init; }

    /// <summary>
    /// Any tags assigned to the report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ImageUsageReport? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ImageId.ValueEquals(other.ImageId)
            && ReportId.ValueEquals(other.ReportId)
            && ResourceTypes.ValueEquals(other.ResourceTypes)
            && AccountIds.ValueEquals(other.AccountIds)
            && State.ValueEquals(other.State)
            && StateReason.ValueEquals(other.StateReason)
            && CreationTime.ValueEquals(other.CreationTime)
            && ExpirationTime.ValueEquals(other.ExpirationTime)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ImageId);
        hash.AddValue(ReportId);
        hash.AddValue(ResourceTypes);
        hash.AddValue(AccountIds);
        hash.AddValue(State);
        hash.AddValue(StateReason);
        hash.AddValue(CreationTime);
        hash.AddValue(ExpirationTime);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
