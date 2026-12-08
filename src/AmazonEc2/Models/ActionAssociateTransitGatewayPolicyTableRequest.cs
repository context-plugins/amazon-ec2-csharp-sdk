using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionAssociateTransitGatewayPolicyTableRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "AssociateTransitGatewayPolicyTable";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the transit gateway policy table to associate with the transit gateway attachment.
    /// </summary>
    [JsonPropertyName("TransitGatewayPolicyTableId")]
    public required string TransitGatewayPolicyTableId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the transit gateway attachment to associate with the policy table.
    /// </summary>
    [JsonPropertyName("TransitGatewayAttachmentId")]
    public required string TransitGatewayAttachmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
