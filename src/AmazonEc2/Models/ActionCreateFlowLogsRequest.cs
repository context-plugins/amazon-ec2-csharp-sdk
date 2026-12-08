using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionCreateFlowLogsRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateFlowLogs";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the request. For more information, see How to ensure idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The ARN of the IAM role that allows Amazon EC2 to publish flow logs to the log destination. This parameter is required if the destination type is cloud-watch-logs, or if the destination type is kinesis-data-firehose and the delivery stream and the resources to monitor are in different accounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliverLogsPermissionArn")]
    public string? DeliverLogsPermissionArn { get; init; }

    /// <summary>
    /// The ARN of the IAM role that allows Amazon EC2 to publish flow logs across accounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliverCrossAccountRole")]
    public string? DeliverCrossAccountRole { get; init; }

    /// <summary>
    /// The name of a new or existing CloudWatch Logs log group where Amazon EC2 publishes your flow logs. This parameter is valid only if the destination type is cloud-watch-logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogGroupName")]
    public string? LogGroupName { get; init; }

    /// <summary>
    /// The IDs of the resources to monitor. For example, if the resource type is VPC, specify the IDs of the VPCs. Constraints: Maximum of 25 for transit gateway resource types. Maximum of 300 for the other resource types.
    /// </summary>
    [JsonPropertyName("ResourceIds")]
    public required IReadOnlyList<string> ResourceIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of resource to monitor.
    /// </summary>
    [JsonPropertyName("ResourceType")]
    public required ResourceTypeAmazonElasticComputeCloudFlowLogApi ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of traffic to monitor (accepted traffic, rejected traffic, or all traffic). This parameter is not supported for transit gateway or Cloud WAN resource types. It is required for the other resource types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficType")]
    public TrafficType? TrafficType { get; init; }

    /// <summary>
    /// The type of destination for the flow log data. Default: cloud-watch-logs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogDestinationType")]
    public LogDestinationType? LogDestinationType { get; init; }

    /// <summary>
    /// The destination for the flow log data. The meaning of this parameter depends on the destination type. If the destination type is cloud-watch-logs, specify the ARN of a CloudWatch Logs log group. For example: arn:aws:logs:region:account_id:log-group:my_group Alternatively, use the LogGroupName parameter. If the destination type is s3, specify the ARN of an S3 bucket. For example: arn:aws:s3:::my_bucket/my_subfolder/ The subfolder is optional. Note that you can't use AWSLogs as a subfolder name. If the destination type is kinesis-data-firehose, specify the ARN of a Kinesis Data Firehose delivery
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogDestination")]
    public string? LogDestination { get; init; }

    /// <summary>
    /// The fields to include in the flow log record. List the fields in the order in which they should appear. If you omit this parameter, the flow log is created using the default format. If you specify this parameter, you must include at least one field. For more information about the available fields, see Flow log records in the Amazon VPC User Guide, Transit Gateway Flow Log records in the Amazon Web Services Transit Gateway Guide, or Cloud WAN Flow Log records in the Amazon Web Services Cloud WAN User Guide. Specify the fields using the ${field-id} format, separated by spaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogFormat")]
    public string? LogFormat { get; init; }

    /// <summary>
    /// The tags to apply to the flow logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecificationAmazonElasticComputeCloudFlowLogApi>? TagSpecifications { get; init; }

    /// <summary>
    /// The maximum interval of time during which a flow of packets is captured and aggregated into a flow log record. The possible values are 60 seconds (1 minute) or 600 seconds (10 minutes). This parameter must be 60 seconds for transit gateway and Cloud WAN resource types. When a network interface is attached to a Nitro-based instance, the aggregation interval is always 60 seconds or less, regardless of the value that you specify. Default: 600
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxAggregationInterval")]
    public int? MaxAggregationInterval { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationOptions")]
    public DestinationOptionsRequest? DestinationOptions { get; init; }

    /// <summary>
    /// The tag configuration associated with the Flow Logs Amazon EC2 Tags feature fields in your custom log format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagFieldSpecifications")]
    public IReadOnlyList<TagFieldSpecificationRequest>? TagFieldSpecifications { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateFlowLogsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && ClientToken.ValueEquals(other.ClientToken)
            && DeliverLogsPermissionArn.ValueEquals(other.DeliverLogsPermissionArn)
            && DeliverCrossAccountRole.ValueEquals(other.DeliverCrossAccountRole)
            && LogGroupName.ValueEquals(other.LogGroupName)
            && ResourceIds.ValueEquals(other.ResourceIds)
            && ResourceType.ValueEquals(other.ResourceType)
            && TrafficType.ValueEquals(other.TrafficType)
            && LogDestinationType.ValueEquals(other.LogDestinationType)
            && LogDestination.ValueEquals(other.LogDestination)
            && LogFormat.ValueEquals(other.LogFormat)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && MaxAggregationInterval.ValueEquals(other.MaxAggregationInterval)
            && DestinationOptions.ValueEquals(other.DestinationOptions)
            && TagFieldSpecifications.ValueEquals(other.TagFieldSpecifications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(ClientToken);
        hash.AddValue(DeliverLogsPermissionArn);
        hash.AddValue(DeliverCrossAccountRole);
        hash.AddValue(LogGroupName);
        hash.AddValue(ResourceIds);
        hash.AddValue(ResourceType);
        hash.AddValue(TrafficType);
        hash.AddValue(LogDestinationType);
        hash.AddValue(LogDestination);
        hash.AddValue(LogFormat);
        hash.AddValue(TagSpecifications);
        hash.AddValue(MaxAggregationInterval);
        hash.AddValue(DestinationOptions);
        hash.AddValue(TagFieldSpecifications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
