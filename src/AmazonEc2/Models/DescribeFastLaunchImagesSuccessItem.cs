using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record DescribeFastLaunchImagesSuccessItem
{
    /// <summary>
    /// The image ID that identifies the Windows fast launch enabled image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageId")]
    public string? ImageId { get; init; }

    /// <summary>
    /// The resource type that Amazon EC2 uses for pre-provisioning the Windows AMI. Supported values include: snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceType")]
    public ResourceTypeDescribeFastLaunchImagesSuccessItem? ResourceType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotConfiguration")]
    public FastLaunchSnapshotConfigurationResponse? SnapshotConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchTemplate")]
    public FastLaunchLaunchTemplateSpecificationResponse? LaunchTemplate { get; init; }

    /// <summary>
    /// The maximum number of instances that Amazon EC2 can launch at the same time to create pre-provisioned snapshots for Windows fast launch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxParallelLaunches")]
    public int? MaxParallelLaunches { get; init; }

    /// <summary>
    /// The owner ID for the Windows fast launch enabled AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The current state of Windows fast launch for the specified Windows AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateEnabling? State { get; init; }

    /// <summary>
    /// The reason that Windows fast launch for the AMI changed to the current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateTransitionReason")]
    public string? StateTransitionReason { get; init; }

    /// <summary>
    /// The time that Windows fast launch for the AMI changed to the current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateTransitionTime")]
    public DateTimeOffset? StateTransitionTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
