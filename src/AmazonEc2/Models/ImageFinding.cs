using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ImageFinding
{
    /// <summary>
    /// Specifies whether a fix is available for the finding. This value is true when Amazon Inspector reports a full or partial fix for the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FixAvailable")]
    public bool? FixAvailable { get; init; }

    /// <summary>
    /// The Amazon Inspector score for the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Score")]
    public double? Score { get; init; }

    /// <summary>
    /// The date and time, in the ISO 8601 format in the UTC time zone (YYYY-MM-DDThh:mm:ss.sssZ), when Amazon Inspector first observed the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstObservedAt")]
    public DateTimeOffset? FirstObservedAt { get; init; }

    /// <summary>
    /// The date and time, in the ISO 8601 format in the UTC time zone (YYYY-MM-DDThh:mm:ss.sssZ), when Amazon Inspector last updated the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The title of the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Title")]
    public string? Title { get; init; }

    /// <summary>
    /// The file paths in the AMI that are affected by the finding. Amazon EC2 returns up to 10 file paths for each finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Paths")]
    public IReadOnlyList<string>? Paths { get; init; }

    /// <summary>
    /// The severity of the finding. The valid values are the following Amazon Inspector severity levels, which correspond to CVSS score ranges: informational - CVSS score of 0. low - CVSS score of 0.1 to 3.9. medium - CVSS score of 4.0 to 6.9. high - CVSS score of 7.0 to 8.9. critical - CVSS score of 9.0 to 10.0. For more information, see Software package vulnerability severity in the Amazon Inspector User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeverityLabel")]
    public SeverityLabel? SeverityLabel { get; init; }

    /// <summary>
    /// The ID of the Amazon EBS snapshot of the AMI in which the finding was detected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotId")]
    public string? SnapshotId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ImageFinding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FixAvailable.ValueEquals(other.FixAvailable)
            && Score.ValueEquals(other.Score)
            && FirstObservedAt.ValueEquals(other.FirstObservedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Title.ValueEquals(other.Title)
            && Paths.ValueEquals(other.Paths)
            && SeverityLabel.ValueEquals(other.SeverityLabel)
            && SnapshotId.ValueEquals(other.SnapshotId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FixAvailable);
        hash.AddValue(Score);
        hash.AddValue(FirstObservedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Title);
        hash.AddValue(Paths);
        hash.AddValue(SeverityLabel);
        hash.AddValue(SnapshotId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
