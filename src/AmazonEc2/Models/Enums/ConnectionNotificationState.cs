using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the notification.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectionNotificationState>))]
public sealed class ConnectionNotificationState : OpenStringEnum<ConnectionNotificationState>
{
    private ConnectionNotificationState(string value) : base(value)
    {
    }

    public static readonly ConnectionNotificationState Enabled = new("Enabled");

    public static readonly ConnectionNotificationState Disabled = new("Disabled");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
