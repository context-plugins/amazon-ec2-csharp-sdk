using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionReleaseIpamPoolAllocationRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ReleaseIpamPoolAllocation";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// A check for whether you have the required permissions for the action without actually making the request and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the IPAM pool which contains the allocation you want to release.
    /// </summary>
    [JsonPropertyName("IpamPoolId")]
    public required string IpamPoolId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CIDR of the allocation you want to release.
    /// </summary>
    [JsonPropertyName("Cidr")]
    public required string Cidr
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the allocation.
    /// </summary>
    [JsonPropertyName("IpamPoolAllocationId")]
    public required string IpamPoolAllocationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
