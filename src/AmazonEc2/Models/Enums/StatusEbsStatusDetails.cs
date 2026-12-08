using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The result of the attached EBS status check.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusEbsStatusDetails>))]
public sealed class StatusEbsStatusDetails : OpenStringEnum<StatusEbsStatusDetails>
{
    private StatusEbsStatusDetails(string value) : base(value)
    {
    }

    public static readonly StatusEbsStatusDetails Passed = new("passed");

    public static readonly StatusEbsStatusDetails Failed = new("failed");

    public static readonly StatusEbsStatusDetails InsufficientData = new("insufficient-data");

    public static readonly StatusEbsStatusDetails Initializing = new("initializing");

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
