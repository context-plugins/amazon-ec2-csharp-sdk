using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record LaunchTemplateCpuOptionsAmazonElasticComputeCloudOperationsApi
{
    /// <summary>
    /// The number of CPU cores for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreCount")]
    public int? CoreCount { get; init; }

    /// <summary>
    /// The number of threads per CPU core.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThreadsPerCore")]
    public int? ThreadsPerCore { get; init; }

    /// <summary>
    /// Indicates whether the instance is enabled for AMD SEV-SNP. For more information, see AMD SEV-SNP for Amazon EC2 instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmdSevSnp")]
    public AmdSevSnpLaunchTemplateCpuOptions? AmdSevSnp { get; init; }

    /// <summary>
    /// Indicates whether the instance is enabled for nested virtualization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NestedVirtualization")]
    public NestedVirtualization? NestedVirtualization { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
