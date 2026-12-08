using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCreateImageUsageReportRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateImageUsageReport";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the image to report on.
    /// </summary>
    [JsonPropertyName("ImageId")]
    public required string ImageId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The resource types to include in the report.
    /// </summary>
    [JsonPropertyName("ResourceTypes")]
    public required IReadOnlyList<ImageUsageResourceTypeRequest> ResourceTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account IDs to include in the report. To include all accounts, omit this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountIds")]
    public IReadOnlyList<string>? AccountIds { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The tags to apply to the report on creation. The ResourceType must be set to image-usage-report; any other value will cause the report creation to fail. To tag a report after it has been created, see CreateTags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateImageUsageReportRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ImageId.ValueEquals(other.ImageId)
            && DryRun.ValueEquals(other.DryRun)
            && ResourceTypes.ValueEquals(other.ResourceTypes)
            && AccountIds.ValueEquals(other.AccountIds)
            && ClientToken.ValueEquals(other.ClientToken)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(ImageId);
        hash.AddValue(DryRun);
        hash.AddValue(ResourceTypes);
        hash.AddValue(AccountIds);
        hash.AddValue(ClientToken);
        hash.AddValue(TagSpecifications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
