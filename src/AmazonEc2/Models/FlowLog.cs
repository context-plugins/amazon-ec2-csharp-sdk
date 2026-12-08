using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record FlowLog
{
    /// <summary>
    /// The date and time the flow log was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// Information about the error that occurred. Rate limited indicates that CloudWatch Logs throttling has been applied for one or more network interfaces, or that you've reached the limit on the number of log groups that you can create. Access error indicates that the IAM role associated with the flow log does not have sufficient permissions to publish to CloudWatch Logs. Unknown error indicates an internal error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliverLogsErrorMessage")]
    public string? DeliverLogsErrorMessage { get; init; }

    /// <summary>
    /// The ARN of the IAM role allows the service to publish logs to CloudWatch Logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliverLogsPermissionArn")]
    public string? DeliverLogsPermissionArn { get; init; }

    /// <summary>
    /// The ARN of the IAM role that allows the service to publish flow logs across accounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliverCrossAccountRole")]
    public string? DeliverCrossAccountRole { get; init; }

    /// <summary>
    /// The status of the logs delivery (SUCCESS | FAILED).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliverLogsStatus")]
    public string? DeliverLogsStatus { get; init; }

    /// <summary>
    /// The ID of the flow log.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowLogId")]
    public string? FlowLogId { get; init; }

    /// <summary>
    /// The status of the flow log (ACTIVE).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowLogStatus")]
    public string? FlowLogStatus { get; init; }

    /// <summary>
    /// The name of the flow log group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogGroupName")]
    public string? LogGroupName { get; init; }

    /// <summary>
    /// The ID of the resource being monitored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceId")]
    public string? ResourceId { get; init; }

    /// <summary>
    /// The type of traffic captured for the flow log.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficType")]
    public TrafficTypeFlowLog? TrafficType { get; init; }

    /// <summary>
    /// The type of destination for the flow log data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogDestinationType")]
    public LogDestinationTypeFlowLog? LogDestinationType { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the destination for the flow log data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogDestination")]
    public string? LogDestination { get; init; }

    /// <summary>
    /// The format of the flow log record.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogFormat")]
    public string? LogFormat { get; init; }

    /// <summary>
    /// The tags for the flow log.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The maximum interval of time, in seconds, during which a flow of packets is captured and aggregated into a flow log record. When a network interface is attached to a Nitro-based instance, the aggregation interval is always 60 seconds (1 minute) or less, regardless of the specified value. Valid Values: 60 | 600
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxAggregationInterval")]
    public int? MaxAggregationInterval { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationOptions")]
    public DestinationOptionsResponse? DestinationOptions { get; init; }

    /// <summary>
    /// The tag configuration associated with the Flow Logs Amazon EC2 Tags feature fields in your custom log format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagFieldSpecifications")]
    public IReadOnlyList<TagFieldSpecificationResponse>? TagFieldSpecifications { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowLog? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreationTime.ValueEquals(other.CreationTime)
            && DeliverLogsErrorMessage.ValueEquals(other.DeliverLogsErrorMessage)
            && DeliverLogsPermissionArn.ValueEquals(other.DeliverLogsPermissionArn)
            && DeliverCrossAccountRole.ValueEquals(other.DeliverCrossAccountRole)
            && DeliverLogsStatus.ValueEquals(other.DeliverLogsStatus)
            && FlowLogId.ValueEquals(other.FlowLogId)
            && FlowLogStatus.ValueEquals(other.FlowLogStatus)
            && LogGroupName.ValueEquals(other.LogGroupName)
            && ResourceId.ValueEquals(other.ResourceId)
            && TrafficType.ValueEquals(other.TrafficType)
            && LogDestinationType.ValueEquals(other.LogDestinationType)
            && LogDestination.ValueEquals(other.LogDestination)
            && LogFormat.ValueEquals(other.LogFormat)
            && Tags.ValueEquals(other.Tags)
            && MaxAggregationInterval.ValueEquals(other.MaxAggregationInterval)
            && DestinationOptions.ValueEquals(other.DestinationOptions)
            && TagFieldSpecifications.ValueEquals(other.TagFieldSpecifications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreationTime);
        hash.AddValue(DeliverLogsErrorMessage);
        hash.AddValue(DeliverLogsPermissionArn);
        hash.AddValue(DeliverCrossAccountRole);
        hash.AddValue(DeliverLogsStatus);
        hash.AddValue(FlowLogId);
        hash.AddValue(FlowLogStatus);
        hash.AddValue(LogGroupName);
        hash.AddValue(ResourceId);
        hash.AddValue(TrafficType);
        hash.AddValue(LogDestinationType);
        hash.AddValue(LogDestination);
        hash.AddValue(LogFormat);
        hash.AddValue(Tags);
        hash.AddValue(MaxAggregationInterval);
        hash.AddValue(DestinationOptions);
        hash.AddValue(TagFieldSpecifications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
