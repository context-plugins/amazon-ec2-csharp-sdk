using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifyVpcEndpointPayerResponsibilityRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyVpcEndpointPayerResponsibility";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the VPC endpoint service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceId")]
    public string? ServiceId { get; init; }

    /// <summary>
    /// The ID of the VPC endpoint.
    /// </summary>
    [JsonPropertyName("VpcEndpointId")]
    public required string VpcEndpointId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account to which the usage of VPC endpoint is charged.
    /// </summary>
    [JsonPropertyName("PayerResponsibility")]
    public required PayerResponsibilityVpcendpointaccount PayerResponsibility
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scope of usage/charges for which the billing account is being modified.
    /// </summary>
    [JsonPropertyName("Scope")]
    public required ScopeVpcendpointcharges Scope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
