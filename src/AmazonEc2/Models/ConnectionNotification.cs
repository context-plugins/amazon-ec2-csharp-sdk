using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ConnectionNotification
{
    /// <summary>
    /// The ID of the notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionNotificationId")]
    public string? ConnectionNotificationId { get; init; }

    /// <summary>
    /// The ID of the endpoint service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceId")]
    public string? ServiceId { get; init; }

    /// <summary>
    /// The ID of the VPC endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointId")]
    public string? VpcEndpointId { get; init; }

    /// <summary>
    /// The type of notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionNotificationType")]
    public ConnectionNotificationType? ConnectionNotificationType { get; init; }

    /// <summary>
    /// The ARN of the SNS topic for the notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionNotificationArn")]
    public string? ConnectionNotificationArn { get; init; }

    /// <summary>
    /// The events for the notification. Valid values are Accept, Connect, Delete, and Reject.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionEvents")]
    public IReadOnlyList<string>? ConnectionEvents { get; init; }

    /// <summary>
    /// The state of the notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionNotificationState")]
    public ConnectionNotificationState? ConnectionNotificationState { get; init; }

    /// <summary>
    /// The Region for the endpoint service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceRegion")]
    public string? ServiceRegion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectionNotification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectionNotificationId.ValueEquals(other.ConnectionNotificationId)
            && ServiceId.ValueEquals(other.ServiceId)
            && VpcEndpointId.ValueEquals(other.VpcEndpointId)
            && ConnectionNotificationType.ValueEquals(other.ConnectionNotificationType)
            && ConnectionNotificationArn.ValueEquals(other.ConnectionNotificationArn)
            && ConnectionEvents.ValueEquals(other.ConnectionEvents)
            && ConnectionNotificationState.ValueEquals(other.ConnectionNotificationState)
            && ServiceRegion.ValueEquals(other.ServiceRegion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectionNotificationId);
        hash.AddValue(ServiceId);
        hash.AddValue(VpcEndpointId);
        hash.AddValue(ConnectionNotificationType);
        hash.AddValue(ConnectionNotificationArn);
        hash.AddValue(ConnectionEvents);
        hash.AddValue(ConnectionNotificationState);
        hash.AddValue(ServiceRegion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
