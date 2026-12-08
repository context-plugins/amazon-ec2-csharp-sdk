using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Only supported for UltraServers. Indicates whether you can launch instances into the Capacity Reservation. A Capacity Reservation can have the following launch statuses: launchable - You can launch instances into the Capacity Reservation. unlaunchable - You can't launch instances into the Capacity Reservation. For example, the Capacity Reservation is not active.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LaunchStatus>))]
public sealed class LaunchStatus : OpenStringEnum<LaunchStatus>
{
    private LaunchStatus(string value) : base(value)
    {
    }

    public static readonly LaunchStatus Launchable = new("launchable");

    public static readonly LaunchStatus Unlaunchable = new("unlaunchable");

    public TResult Match<TResult>(Func<TResult> onLaunchable,
        Func<TResult> onUnlaunchable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Launchable => onLaunchable(),
            _ when this == Unlaunchable => onUnlaunchable(),
            _ => otherwise(Value)
        };

    public void Match(Action onLaunchable, Action onUnlaunchable, Action<string> otherwise)
    {
        if (this == Launchable) onLaunchable();
        else if (this == Unlaunchable) onUnlaunchable();
        else otherwise(Value);
    }
}
