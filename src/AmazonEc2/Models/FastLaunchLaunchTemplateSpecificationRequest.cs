using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record FastLaunchLaunchTemplateSpecificationRequest
{
    /// <summary>
    /// Specify the ID of the launch template that the AMI should use for Windows fast launch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchTemplateId")]
    public string? LaunchTemplateId { get; init; }

    /// <summary>
    /// Specify the name of the launch template that the AMI should use for Windows fast launch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchTemplateName")]
    public string? LaunchTemplateName { get; init; }

    /// <summary>
    /// Specify the version of the launch template that the AMI should use for Windows fast launch.
    /// </summary>
    [JsonPropertyName("Version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
