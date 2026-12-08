using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusInstanceStatusDetails>))]
public sealed class StatusInstanceStatusDetails : OpenStringEnum<StatusInstanceStatusDetails>
{
    private StatusInstanceStatusDetails(string value) : base(value)
    {
    }

    public static readonly StatusInstanceStatusDetails Passed = new("passed");

    public static readonly StatusInstanceStatusDetails Failed = new("failed");

    public static readonly StatusInstanceStatusDetails InsufficientData = new("insufficient-data");

    public static readonly StatusInstanceStatusDetails Initializing = new("initializing");

    public TResult Match<TResult>(Func<TResult> onPassed,
        Func<TResult> onFailed,
        Func<TResult> onInsufficientData,
        Func<TResult> onInitializing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Passed => onPassed(),
            _ when this == Failed => onFailed(),
            _ when this == InsufficientData => onInsufficientData(),
            _ when this == Initializing => onInitializing(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassed,
        Action onFailed,
        Action onInsufficientData,
        Action onInitializing,
        Action<string> otherwise)
    {
        if (this == Passed) onPassed();
        else if (this == Failed) onFailed();
        else if (this == InsufficientData) onInsufficientData();
        else if (this == Initializing) onInitializing();
        else otherwise(Value);
    }
}
