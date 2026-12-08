using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionModifyVpcEndpointConnectionNotificationRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyVpcEndpointConnectionNotification";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the notification.
    /// </summary>
    [JsonPropertyName("ConnectionNotificationId")]
    public required string ConnectionNotificationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN for the SNS topic for the notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionNotificationArn")]
    public string? ConnectionNotificationArn { get; init; }

    /// <summary>
    /// The events for the endpoint. Valid values are Accept, Connect, Delete, and Reject.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionEvents")]
    public IReadOnlyList<string>? ConnectionEvents { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyVpcEndpointConnectionNotificationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && ConnectionNotificationId.ValueEquals(other.ConnectionNotificationId)
            && ConnectionNotificationArn.ValueEquals(other.ConnectionNotificationArn)
            && ConnectionEvents.ValueEquals(other.ConnectionEvents)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(ConnectionNotificationId);
        hash.AddValue(ConnectionNotificationArn);
        hash.AddValue(ConnectionEvents);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
