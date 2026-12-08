using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The Dedicated Host's state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateHost>))]
public sealed class StateHost : OpenStringEnum<StateHost>
{
    private StateHost(string value) : base(value)
    {
    }

    public static readonly StateHost Available = new("available");

    public static readonly StateHost UnderAssessment = new("under-assessment");

    public static readonly StateHost PermanentFailure = new("permanent-failure");

    public static readonly StateHost Released = new("released");

    public static readonly StateHost ReleasedPermanentFailure = new("released-permanent-failure");

    public static readonly StateHost Pending = new("pending");

    public static readonly StateHost Configuring = new("configuring");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onUnderAssessment,
        Func<TResult> onPermanentFailure,
        Func<TResult> onReleased,
        Func<TResult> onReleasedPermanentFailure,
        Func<TResult> onPending,
        Func<TResult> onConfiguring,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == UnderAssessment => onUnderAssessment(),
            _ when this == PermanentFailure => onPermanentFailure(),
            _ when this == Released => onReleased(),
            _ when this == ReleasedPermanentFailure => onReleasedPermanentFailure(),
            _ when this == Pending => onPending(),
            _ when this == Configuring => onConfiguring(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable,
        Action onUnderAssessment,
        Action onPermanentFailure,
        Action onReleased,
        Action onReleasedPermanentFailure,
        Action onPending,
        Action onConfiguring,
        Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == UnderAssessment) onUnderAssessment();
        else if (this == PermanentFailure) onPermanentFailure();
        else if (this == Released) onReleased();
        else if (this == ReleasedPermanentFailure) onReleasedPermanentFailure();
        else if (this == Pending) onPending();
        else if (this == Configuring) onConfiguring();
        else otherwise(Value);
    }
}
