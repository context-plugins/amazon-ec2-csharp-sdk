using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The health status of the instance. If the status of either the instance status check or the system status check is impaired, the health status of the instance is unhealthy. Otherwise, the health status is healthy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceHealth>))]
public sealed class InstanceHealth : OpenStringEnum<InstanceHealth>
{
    private InstanceHealth(string value) : base(value)
    {
    }

    public static readonly InstanceHealth Healthy = new("healthy");

    public static readonly InstanceHealth Unhealthy = new("unhealthy");

    public TResult Match<TResult>(Func<TResult> onHealthy,
        Func<TResult> onUnhealthy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Healthy => onHealthy(),
            _ when this == Unhealthy => onUnhealthy(),
            _ => otherwise(Value)
        };

    public void Match(Action onHealthy, Action onUnhealthy, Action<string> otherwise)
    {
        if (this == Healthy) onHealthy();
        else if (this == Unhealthy) onUnhealthy();
        else otherwise(Value);
    }
}
