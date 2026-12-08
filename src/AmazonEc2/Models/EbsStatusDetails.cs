using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record EbsStatusDetails
{
    /// <summary>
    /// The date and time when the attached EBS status check failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImpairedSince")]
    public DateTimeOffset? ImpairedSince { get; init; }

    /// <summary>
    /// The name of the attached EBS status check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public NameEbsStatusDetails? Name { get; init; }

    /// <summary>
    /// The result of the attached EBS status check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusEbsStatusDetails? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
