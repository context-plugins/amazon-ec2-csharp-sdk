using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionModifyVpcPeeringConnectionOptionsRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyVpcPeeringConnectionOptions";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccepterPeeringConnectionOptions")]
    public PeeringConnectionOptionsRequest? AccepterPeeringConnectionOptions { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequesterPeeringConnectionOptions")]
    public PeeringConnectionOptionsRequest? RequesterPeeringConnectionOptions { get; init; }

    /// <summary>
    /// The ID of the VPC peering connection.
    /// </summary>
    [JsonPropertyName("VpcPeeringConnectionId")]
    public required string VpcPeeringConnectionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
