using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionResetAddressAttributeRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ResetAddressAttribute";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// [EC2-VPC] The allocation ID.
    /// </summary>
    [JsonPropertyName("AllocationId")]
    public required string AllocationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The attribute of the IP address.
    /// </summary>
    [JsonPropertyName("Attribute")]
    public string Attribute { get; } = "domain-name";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
