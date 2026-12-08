using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionRestoreManagedPrefixListVersionRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "RestoreManagedPrefixListVersion";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the prefix list.
    /// </summary>
    [JsonPropertyName("PrefixListId")]
    public required string PrefixListId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version to restore.
    /// </summary>
    [JsonPropertyName("PreviousVersion")]
    public required int PreviousVersion { get; init; }

    /// <summary>
    /// The current version number for the prefix list.
    /// </summary>
    [JsonPropertyName("CurrentVersion")]
    public required int CurrentVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
