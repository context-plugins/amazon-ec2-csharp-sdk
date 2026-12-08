using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionModifyVpcEndpointServicePayerResponsibilityRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyVpcEndpointServicePayerResponsibility";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the service.
    /// </summary>
    [JsonPropertyName("ServiceId")]
    public required string ServiceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The entity that is responsible for the endpoint costs. The default is the endpoint owner. If you set the payer responsibility to the service owner, you cannot set it back to the endpoint owner.
    /// </summary>
    [JsonPropertyName("PayerResponsibility")]
    public string PayerResponsibility { get; } = "ServiceOwner";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
