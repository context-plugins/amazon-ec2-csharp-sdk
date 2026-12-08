using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The SQL Server High Availability status of the instance. Valid values are: processing - The SQL Server High Availability status for the SQL Server High Availability instance is being updated. active - The SQL Server High Availability instance is an active node in an SQL Server High Availability cluster. standby - The SQL Server High Availability instance is a standby failover node in an SQL Server High Availability cluster. invalid - An error occurred due to misconfigured permissions, or unable to dertemine SQL Server High Availability status for the SQL Server High Availability instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HaStatus>))]
public sealed class HaStatus : OpenStringEnum<HaStatus>
{
    private HaStatus(string value) : base(value)
    {
    }

    public static readonly HaStatus Processing = new("processing");

    public static readonly HaStatus Active = new("active");

    public static readonly HaStatus Standby = new("standby");

    public static readonly HaStatus Invalid = new("invalid");

    public TResult Match<TResult>(Func<TResult> onProcessing,
        Func<TResult> onActive,
        Func<TResult> onStandby,
        Func<TResult> onInvalid,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Processing => onProcessing(),
            _ when this == Active => onActive(),
            _ when this == Standby => onStandby(),
            _ when this == Invalid => onInvalid(),
            _ => otherwise(Value)
        };

    public void Match(Action onProcessing,
        Action onActive,
        Action onStandby,
        Action onInvalid,
        Action<string> otherwise)
    {
        if (this == Processing) onProcessing();
        else if (this == Active) onActive();
        else if (this == Standby) onStandby();
        else if (this == Invalid) onInvalid();
        else otherwise(Value);
    }
}
