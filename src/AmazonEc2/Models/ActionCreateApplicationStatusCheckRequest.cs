using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionCreateApplicationStatusCheckRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateApplicationStatusCheck";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The health check paths to use for the application status check. Health check paths define the network path from a source subnet to one or more destination subnets for cross-Availability Zone or Availability Zone to Local Zone health checking. If omitted, health checks are performed in the same subnet as the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthCheckPaths")]
    public IReadOnlyList<HealthCheckPathRequestObject>? HealthCheckPaths { get; init; }

    /// <summary>
    /// The aggregation setting for the application status check. When set to included, the result of this check contributes to the instance-level application status reported by DescribeApplicationStatus. When set to excluded, the check runs independently and does not affect the instance-level status. Valid values: included | excluded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Aggregation")]
    public AggregationVariantYksfdd? Aggregation { get; init; }

    /// <summary>
    /// The protocol to use for the health check. Valid values: http | https.
    /// </summary>
    [JsonPropertyName("Protocol")]
    public required ProtocolVariantPylpxm Protocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port to use for the health check. Valid values: 1 to 65535.
    /// </summary>
    [JsonPropertyName("Port")]
    public required int Port { get; init; }

    /// <summary>
    /// The URL path to use for the health check HTTP request (for example, /health or /status).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Path")]
    public string? Path { get; init; }

    /// <summary>
    /// The index of the network device to use for the health check. The value must be greater than or equal to 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceIndex")]
    public int? DeviceIndex { get; init; }

    /// <summary>
    /// The IP version to use for the health check. Valid values: ipv4 and ipv6.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpVersion")]
    public IpVersionVariantVkwvrt? IpVersion { get; init; }

    /// <summary>
    /// The IP scope to use for the health check. Valid value: private.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpScope")]
    public IpScopeVariantVbewfq? IpScope { get; init; }

    /// <summary>
    /// The interval, in seconds, between health checks. Valid value: 60.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Interval")]
    public int? Interval { get; init; }

    /// <summary>
    /// The amount of time, in seconds, to wait for a health check response before considering it failed. Valid values: 1 to 30. The value must be less than Interval.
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
    /// The HTTP status codes that indicate a successful health check response. Specify a comma-separated list of individual status codes or ranges, for example, 200,202,300-399. For a range, the first value must be less than the second value. Maximum length: 64 characters. Default: 200.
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
    /// The tags to apply to the application status check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure that the operation completes no more than one time. If you retry a request with the same token, the service ignores the request but does not return an error. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the operation, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateApplicationStatusCheckRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && HealthCheckPaths.ValueEquals(other.HealthCheckPaths)
            && Aggregation.ValueEquals(other.Aggregation)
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
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && ClientToken.ValueEquals(other.ClientToken)
            && DryRun.ValueEquals(other.DryRun)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(HealthCheckPaths);
        hash.AddValue(Aggregation);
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
        hash.AddValue(TagSpecifications);
        hash.AddValue(ClientToken);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
