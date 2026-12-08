using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionDescribeImageReferencesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeImageReferences";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The IDs of the images to check for resource references.
    /// </summary>
    [JsonPropertyName("ImageIds")]
    public required IReadOnlyList<string> ImageIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether to check all supported Amazon Web Services resource types for image references. When specified, default values are applied for ResourceTypeOptions. For the default values, see How AMI reference checks work in the Amazon EC2 User Guide. If you also specify ResourceTypes with ResourceTypeOptions, your specified values override the default values. Supported resource types: ec2:Instance | ec2:LaunchTemplate | ssm:Parameter | imagebuilder:ImageRecipe | imagebuilder:ContainerRecipe Either IncludeAllResourceTypes or ResourceTypes must be specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeAllResourceTypes")]
    public bool? IncludeAllResourceTypes { get; init; }

    /// <summary>
    /// The Amazon Web Services resource types to check for image references. Either IncludeAllResourceTypes or ResourceTypes must be specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTypes")]
    public IReadOnlyList<ResourceTypeRequest>? ResourceTypes { get; init; }

    /// <summary>
    /// The token returned from a previous paginated request. Pagination continues from the end of the items returned by the previous request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The maximum number of items to return for this request. To get the next page of items, make another request with the token returned in the output. For more information, see Pagination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionDescribeImageReferencesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ImageIds.ValueEquals(other.ImageIds)
            && IncludeAllResourceTypes.ValueEquals(other.IncludeAllResourceTypes)
            && ResourceTypes.ValueEquals(other.ResourceTypes)
            && NextToken.ValueEquals(other.NextToken)
            && DryRun.ValueEquals(other.DryRun)
            && MaxResults.ValueEquals(other.MaxResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(ImageIds);
        hash.AddValue(IncludeAllResourceTypes);
        hash.AddValue(ResourceTypes);
        hash.AddValue(NextToken);
        hash.AddValue(DryRun);
        hash.AddValue(MaxResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
