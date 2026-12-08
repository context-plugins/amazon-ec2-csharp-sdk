using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The direction for the route table announcement.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AnnouncementDirection>))]
public sealed class AnnouncementDirection : OpenStringEnum<AnnouncementDirection>
{
    private AnnouncementDirection(string value) : base(value)
    {
    }

    public static readonly AnnouncementDirection Outgoing = new("outgoing");

    public static readonly AnnouncementDirection Incoming = new("incoming");

    public TResult Match<TResult>(Func<TResult> onOutgoing,
        Func<TResult> onIncoming,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Outgoing => onOutgoing(),
            _ when this == Incoming => onIncoming(),
            _ => otherwise(Value)
        };

    public void Match(Action onOutgoing, Action onIncoming, Action<string> otherwise)
    {
        if (this == Outgoing) onOutgoing();
        else if (this == Incoming) onIncoming();
        else otherwise(Value);
    }
}
