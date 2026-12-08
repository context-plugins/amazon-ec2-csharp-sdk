using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of notification.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectionNotificationType>))]
public sealed class ConnectionNotificationType : OpenStringEnum<ConnectionNotificationType>
{
    private ConnectionNotificationType(string value) : base(value)
    {
    }

    public static readonly ConnectionNotificationType Topic = new("Topic");

    public TResult Match<TResult>(Func<TResult> onTopic, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Topic => onTopic(),
            _ => otherwise(Value)
        };

    public void Match(Action onTopic, Action<string> otherwise)
    {
        if (this == Topic) onTopic();
        else otherwise(Value);
    }
}
