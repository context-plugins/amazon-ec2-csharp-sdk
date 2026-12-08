using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record InstanceStatusDetails
{
    /// <summary>
    /// The time when a status check failed. For an instance that was launched and impaired, this is the time when the instance was launched.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImpairedSince")]
    public DateTimeOffset? ImpairedSince { get; init; }

    /// <summary>
    /// The type of instance status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public NameInstanceStatusDetails? Name { get; init; }

    /// <summary>
    /// The status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusInstanceStatusDetails? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
