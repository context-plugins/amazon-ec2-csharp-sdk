using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ImageMetadata
{
    /// <summary>
    /// The ID of the AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageId")]
    public string? ImageId { get; init; }

    /// <summary>
    /// The name of the AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The current state of the AMI. If the state is available, the AMI is successfully registered and can be used to launch an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateImageMetadata? State { get; init; }

    /// <summary>
    /// The alias of the AMI owner. Valid values: amazon | aws-backup-vault | aws-marketplace
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageOwnerAlias")]
    public string? ImageOwnerAlias { get; init; }

    /// <summary>
    /// The date and time the AMI was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationDate")]
    public string? CreationDate { get; init; }

    /// <summary>
    /// The deprecation date and time of the AMI, in UTC, in the following format: YYYY-MM-DDTHH:MM:SSZ.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeprecationTime")]
    public string? DeprecationTime { get; init; }

    /// <summary>
    /// If true, the AMI satisfies the criteria for Allowed AMIs and can be discovered and used in the account. If false, the AMI can't be discovered or used in the account. For more information, see Control the discovery and use of AMIs in Amazon EC2 with Allowed AMIs in Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageAllowed")]
    public bool? ImageAllowed { get; init; }

    /// <summary>
    /// Indicates whether the AMI has public launch permissions. A value of true means this AMI has public launch permissions, while false means it has only implicit (AMI owner) or explicit (shared with your account) launch permissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsPublic")]
    public bool? IsPublic { get; init; }

    /// <summary>
    /// The watermarks attached to the AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageWatermarks")]
    public IReadOnlyList<ImageWatermark>? ImageWatermarks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ImageMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ImageId.ValueEquals(other.ImageId)
            && Name.ValueEquals(other.Name)
            && OwnerId.ValueEquals(other.OwnerId)
            && State.ValueEquals(other.State)
            && ImageOwnerAlias.ValueEquals(other.ImageOwnerAlias)
            && CreationDate.ValueEquals(other.CreationDate)
            && DeprecationTime.ValueEquals(other.DeprecationTime)
            && ImageAllowed.ValueEquals(other.ImageAllowed)
            && IsPublic.ValueEquals(other.IsPublic)
            && ImageWatermarks.ValueEquals(other.ImageWatermarks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ImageId);
        hash.AddValue(Name);
        hash.AddValue(OwnerId);
        hash.AddValue(State);
        hash.AddValue(ImageOwnerAlias);
        hash.AddValue(CreationDate);
        hash.AddValue(DeprecationTime);
        hash.AddValue(ImageAllowed);
        hash.AddValue(IsPublic);
        hash.AddValue(ImageWatermarks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
