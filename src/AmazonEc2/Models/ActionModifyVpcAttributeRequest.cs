using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionModifyVpcAttributeRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyVpcAttribute";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableDnsHostnames")]
    public AttributeBooleanValue? EnableDnsHostnames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableDnsSupport")]
    public AttributeBooleanValue? EnableDnsSupport { get; init; }

    /// <summary>
    /// The ID of the VPC.
    /// </summary>
    [JsonPropertyName("VpcId")]
    public required string VpcId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableNetworkAddressUsageMetrics")]
    public AttributeBooleanValue? EnableNetworkAddressUsageMetrics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
