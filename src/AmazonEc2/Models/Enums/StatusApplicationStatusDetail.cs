using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the individual application status check. Possible values: passed – The check reached its success threshold. failed – The check reached its failure threshold. initializing – The check is initializing or has not reached a success or failure threshold. insufficient-data – The check does not have enough data to determine a result. not-applicable – The check does not apply to the instance. This value reflects the check result and is not affected by aggregation or suppression.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusApplicationStatusDetail>))]
public sealed class StatusApplicationStatusDetail : OpenStringEnum<StatusApplicationStatusDetail>
{
    private StatusApplicationStatusDetail(string value) : base(value)
    {
    }

    public static readonly StatusApplicationStatusDetail Passed = new("passed");

    public static readonly StatusApplicationStatusDetail Failed = new("failed");

    public static readonly StatusApplicationStatusDetail Initializing = new("initializing");

    public static readonly StatusApplicationStatusDetail InsufficientData = new("insufficient-data");

    public static readonly StatusApplicationStatusDetail NotApplicable = new("not-applicable");

    public TResult Match<TResult>(Func<TResult> onPassed,
        Func<TResult> onFailed,
        Func<TResult> onInitializing,
        Func<TResult> onInsufficientData,
        Func<TResult> onNotApplicable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Passed => onPassed(),
            _ when this == Failed => onFailed(),
            _ when this == Initializing => onInitializing(),
            _ when this == InsufficientData => onInsufficientData(),
            _ when this == NotApplicable => onNotApplicable(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassed,
        Action onFailed,
        Action onInitializing,
        Action onInsufficientData,
        Action onNotApplicable,
        Action<string> otherwise)
    {
        if (this == Passed) onPassed();
        else if (this == Failed) onFailed();
        else if (this == Initializing) onInitializing();
        else if (this == InsufficientData) onInsufficientData();
        else if (this == NotApplicable) onNotApplicable();
        else otherwise(Value);
    }
}
