using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DeleteLaunchTemplateVersionsResult
{
    /// <summary>
    /// Information about the launch template versions that were successfully deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuccessfullyDeletedLaunchTemplateVersions")]
    public IReadOnlyList<DeleteLaunchTemplateVersionsResponseSuccessItem>? SuccessfullyDeletedLaunchTemplateVersions { get; init; }

    /// <summary>
    /// Information about the launch template versions that could not be deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnsuccessfullyDeletedLaunchTemplateVersions")]
    public IReadOnlyList<DeleteLaunchTemplateVersionsResponseErrorItem>? UnsuccessfullyDeletedLaunchTemplateVersions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeleteLaunchTemplateVersionsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuccessfullyDeletedLaunchTemplateVersions.ValueEquals(other.SuccessfullyDeletedLaunchTemplateVersions)
            && UnsuccessfullyDeletedLaunchTemplateVersions.ValueEquals(
                other.UnsuccessfullyDeletedLaunchTemplateVersions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuccessfullyDeletedLaunchTemplateVersions);
        hash.AddValue(UnsuccessfullyDeletedLaunchTemplateVersions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
