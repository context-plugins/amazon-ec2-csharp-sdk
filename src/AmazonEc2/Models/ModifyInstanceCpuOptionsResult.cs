using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ModifyInstanceCpuOptionsResult
{
    /// <summary>
    /// The ID of the instance that was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The number of CPU cores that are running for the specified instance after the update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreCount")]
    public int? CoreCount { get; init; }

    /// <summary>
    /// The number of threads that are running per CPU core for the specified instance after the update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThreadsPerCore")]
    public int? ThreadsPerCore { get; init; }

    /// <summary>
    /// Indicates whether nested virtualization has been enabled or disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NestedVirtualization")]
    public NestedVirtualizationModifyInstanceCpuOptionsResult? NestedVirtualization { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
