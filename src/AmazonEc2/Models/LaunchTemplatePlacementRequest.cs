using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record LaunchTemplatePlacementRequest
{
    /// <summary>
    /// The Availability Zone for the instance. Either AvailabilityZone or AvailabilityZoneId can be specified, but not both
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The ID of the Availability Zone for the instance. Either AvailabilityZone or AvailabilityZoneId can be specified, but not both
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The affinity setting for an instance on a Dedicated Host.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Affinity")]
    public string? Affinity { get; init; }

    /// <summary>
    /// The name of the placement group for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupName")]
    public string? GroupName { get; init; }

    /// <summary>
    /// The ID of the Dedicated Host for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostId")]
    public string? HostId { get; init; }

    /// <summary>
    /// The tenancy of the instance. An instance with a tenancy of dedicated runs on single-tenant hardware.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tenancy")]
    public TenancyAmazonElasticComputeCloudLaunchTemplateVersionApi? Tenancy { get; init; }

    /// <summary>
    /// Reserved for future use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpreadDomain")]
    public string? SpreadDomain { get; init; }

    /// <summary>
    /// The ARN of the host resource group in which to launch the instances. If you specify a host resource group ARN, omit the Tenancy parameter or set it to host.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostResourceGroupArn")]
    public string? HostResourceGroupArn { get; init; }

    /// <summary>
    /// The number of the partition the instance should launch in. Valid only if the placement group strategy is set to partition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartitionNumber")]
    public int? PartitionNumber { get; init; }

    /// <summary>
    /// The Group Id of a placement group. You must specify the Placement Group Group Id to launch an instance in a shared placement group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupId")]
    public string? GroupId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
