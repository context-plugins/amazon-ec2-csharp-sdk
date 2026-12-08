using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ReasonCode>))]
public sealed class ReasonCode : OpenStringEnum<ReasonCode>
{
    private ReasonCode(string value) : base(value)
    {
    }

    public static readonly ReasonCode InstanceStuckInState = new("instance-stuck-in-state");

    public static readonly ReasonCode Unresponsive = new("unresponsive");

    public static readonly ReasonCode NotAcceptingCredentials = new("not-accepting-credentials");

    public static readonly ReasonCode PasswordNotAvailable = new("password-not-available");

    public static readonly ReasonCode PerformanceNetwork = new("performance-network");

    public static readonly ReasonCode PerformanceInstanceStore = new("performance-instance-store");

    public static readonly ReasonCode PerformanceEbsVolume = new("performance-ebs-volume");

    public static readonly ReasonCode PerformanceOther = new("performance-other");

    public static readonly ReasonCode Other = new("other");

    public TResult Match<TResult>(Func<TResult> onInstanceStuckInState,
        Func<TResult> onUnresponsive,
        Func<TResult> onNotAcceptingCredentials,
        Func<TResult> onPasswordNotAvailable,
        Func<TResult> onPerformanceNetwork,
        Func<TResult> onPerformanceInstanceStore,
        Func<TResult> onPerformanceEbsVolume,
        Func<TResult> onPerformanceOther,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InstanceStuckInState => onInstanceStuckInState(),
            _ when this == Unresponsive => onUnresponsive(),
            _ when this == NotAcceptingCredentials => onNotAcceptingCredentials(),
            _ when this == PasswordNotAvailable => onPasswordNotAvailable(),
            _ when this == PerformanceNetwork => onPerformanceNetwork(),
            _ when this == PerformanceInstanceStore => onPerformanceInstanceStore(),
            _ when this == PerformanceEbsVolume => onPerformanceEbsVolume(),
            _ when this == PerformanceOther => onPerformanceOther(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstanceStuckInState,
        Action onUnresponsive,
        Action onNotAcceptingCredentials,
        Action onPasswordNotAvailable,
        Action onPerformanceNetwork,
        Action onPerformanceInstanceStore,
        Action onPerformanceEbsVolume,
        Action onPerformanceOther,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == InstanceStuckInState) onInstanceStuckInState();
        else if (this == Unresponsive) onUnresponsive();
        else if (this == NotAcceptingCredentials) onNotAcceptingCredentials();
        else if (this == PasswordNotAvailable) onPasswordNotAvailable();
        else if (this == PerformanceNetwork) onPerformanceNetwork();
        else if (this == PerformanceInstanceStore) onPerformanceInstanceStore();
        else if (this == PerformanceEbsVolume) onPerformanceEbsVolume();
        else if (this == PerformanceOther) onPerformanceOther();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
