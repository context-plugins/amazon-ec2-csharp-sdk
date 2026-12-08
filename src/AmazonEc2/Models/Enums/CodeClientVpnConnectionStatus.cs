using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the client connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeClientVpnConnectionStatus>))]
public sealed class CodeClientVpnConnectionStatus : OpenStringEnum<CodeClientVpnConnectionStatus>
{
    private CodeClientVpnConnectionStatus(string value) : base(value)
    {
    }

    public static readonly CodeClientVpnConnectionStatus Active = new("active");

    public static readonly CodeClientVpnConnectionStatus FailedToTerminate = new("failed-to-terminate");

    public static readonly CodeClientVpnConnectionStatus Terminating = new("terminating");

    public static readonly CodeClientVpnConnectionStatus Terminated = new("terminated");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onFailedToTerminate,
        Func<TResult> onTerminating,
        Func<TResult> onTerminated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == FailedToTerminate => onFailedToTerminate(),
            _ when this == Terminating => onTerminating(),
            _ when this == Terminated => onTerminated(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onFailedToTerminate,
        Action onTerminating,
        Action onTerminated,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == FailedToTerminate) onFailedToTerminate();
        else if (this == Terminating) onTerminating();
        else if (this == Terminated) onTerminated();
        else otherwise(Value);
    }
}
