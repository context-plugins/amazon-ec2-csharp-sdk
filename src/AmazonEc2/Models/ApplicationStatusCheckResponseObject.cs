using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ApplicationStatusCheckResponseObject
{
    /// <summary>
    /// The ID of the application status check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationStatusCheckId")]
    public string? ApplicationStatusCheckId { get; init; }

    /// <summary>
    /// The aggregation setting for the application status check. When set to included, the result of this check contributes to the instance-level application status. When set to excluded, the check runs independently and does not affect the instance-level status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Aggregation")]
    public Aggregation? Aggregation { get; init; }

    /// <summary>
    /// The health check paths for the application status check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthCheckPaths")]
    public IReadOnlyList<HealthCheckPathResponseObject>? HealthCheckPaths { get; init; }

    /// <summary>
    /// The protocol used for the health check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public Protocol? Protocol { get; init; }

    /// <summary>
    /// The port used for the health check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// The URL path used for the health check HTTP request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Path")]
    public string? Path { get; init; }

    /// <summary>
    /// The index of the network device used for the health check. The value is greater than or equal to 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceIndex")]
    public int? DeviceIndex { get; init; }

    /// <summary>
    /// The IP version used for the health check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpVersion")]
    public IpVersion? IpVersion { get; init; }

    /// <summary>
    /// The IP scope used for the health check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpScope")]
    public IpScope? IpScope { get; init; }

    /// <summary>
    /// The interval, in seconds, between health checks. Valid value: 60.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Interval")]
    public int? Interval { get; init; }

    /// <summary>
    /// The amount of time, in seconds, to wait for a health check response. Valid values: 1 to 30.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timeout")]
    public int? Timeout { get; init; }

    /// <summary>
    /// The number of consecutive failed health checks before the application status is considered impaired. The value must be greater than 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureThreshold")]
    public int? FailureThreshold { get; init; }

    /// <summary>
    /// The number of consecutive successful health checks before the application status is considered healthy. The value must be greater than 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuccessThreshold")]
    public int? SuccessThreshold { get; init; }

    /// <summary>
    /// The comma-separated list of individual HTTP status codes or ranges that indicate a successful health check response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusCodeMatcher")]
    public string? StatusCodeMatcher { get; init; }

    /// <summary>
    /// The number of seconds to wait before starting health checks after an instance is launched. Valid values: 1 to 600.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitializationGracePeriodSeconds")]
    public int? InitializationGracePeriodSeconds { get; init; }

    /// <summary>
    /// The date and time when the application status check was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// The tags associated with the application status check. Instances with these tags are automatically monitored by this check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetTagAssociations")]
    public IReadOnlyList<CustomTagKeyValueResponsePair>? TargetTagAssociations { get; init; }

    /// <summary>
    /// The tags assigned to the application status check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The date and time when the application status check was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The date and time when the application status check was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModifyTime")]
    public DateTimeOffset? ModifyTime { get; init; }

    /// <summary>
    /// The date and time when the application status check was deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionTime")]
    public DateTimeOffset? DeletionTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApplicationStatusCheckResponseObject? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationStatusCheckId.ValueEquals(other.ApplicationStatusCheckId)
            && Aggregation.ValueEquals(other.Aggregation)
            && HealthCheckPaths.ValueEquals(other.HealthCheckPaths)
            && Protocol.ValueEquals(other.Protocol)
            && Port.ValueEquals(other.Port)
            && Path.ValueEquals(other.Path)
            && DeviceIndex.ValueEquals(other.DeviceIndex)
            && IpVersion.ValueEquals(other.IpVersion)
            && IpScope.ValueEquals(other.IpScope)
            && Interval.ValueEquals(other.Interval)
            && Timeout.ValueEquals(other.Timeout)
            && FailureThreshold.ValueEquals(other.FailureThreshold)
            && SuccessThreshold.ValueEquals(other.SuccessThreshold)
            && StatusCodeMatcher.ValueEquals(other.StatusCodeMatcher)
            && InitializationGracePeriodSeconds.ValueEquals(other.InitializationGracePeriodSeconds)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && TargetTagAssociations.ValueEquals(other.TargetTagAssociations)
            && Tags.ValueEquals(other.Tags)
            && CreationTime.ValueEquals(other.CreationTime)
            && ModifyTime.ValueEquals(other.ModifyTime)
            && DeletionTime.ValueEquals(other.DeletionTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationStatusCheckId);
        hash.AddValue(Aggregation);
        hash.AddValue(HealthCheckPaths);
        hash.AddValue(Protocol);
        hash.AddValue(Port);
        hash.AddValue(Path);
        hash.AddValue(DeviceIndex);
        hash.AddValue(IpVersion);
        hash.AddValue(IpScope);
        hash.AddValue(Interval);
        hash.AddValue(Timeout);
        hash.AddValue(FailureThreshold);
        hash.AddValue(SuccessThreshold);
        hash.AddValue(StatusCodeMatcher);
        hash.AddValue(InitializationGracePeriodSeconds);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(TargetTagAssociations);
        hash.AddValue(Tags);
        hash.AddValue(CreationTime);
        hash.AddValue(ModifyTime);
        hash.AddValue(DeletionTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
