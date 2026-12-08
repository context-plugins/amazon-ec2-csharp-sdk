using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionGetFlowLogsIntegrationTemplateRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "GetFlowLogsIntegrationTemplate";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the flow log.
    /// </summary>
    [JsonPropertyName("FlowLogId")]
    public required string FlowLogId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// To store the CloudFormation template in Amazon S3, specify the location in Amazon S3.
    /// </summary>
    [JsonPropertyName("ConfigDeliveryS3DestinationArn")]
    public required string ConfigDeliveryS3DestinationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("IntegrateServices")]
    public required IntegrateServices IntegrateServices
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
