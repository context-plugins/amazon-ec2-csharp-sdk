using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionModifyIpamResourceCidrRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyIpamResourceCidr";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// A check for whether you have the required permissions for the action without actually making the request and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the resource you want to modify.
    /// </summary>
    [JsonPropertyName("ResourceId")]
    public required string ResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CIDR of the resource you want to modify.
    /// </summary>
    [JsonPropertyName("ResourceCidr")]
    public required string ResourceCidr
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services Region of the resource you want to modify.
    /// </summary>
    [JsonPropertyName("ResourceRegion")]
    public required string ResourceRegion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the current scope that the resource CIDR is in.
    /// </summary>
    [JsonPropertyName("CurrentIpamScopeId")]
    public required string CurrentIpamScopeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the scope you want to transfer the resource CIDR to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationIpamScopeId")]
    public string? DestinationIpamScopeId { get; init; }

    /// <summary>
    /// Determines if the resource is monitored by IPAM. If a resource is monitored, the resource is discovered by IPAM and you can view details about the resource’s CIDR.
    /// </summary>
    [JsonPropertyName("Monitored")]
    public required bool Monitored { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
