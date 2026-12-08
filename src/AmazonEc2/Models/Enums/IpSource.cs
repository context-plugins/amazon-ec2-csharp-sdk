using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The source that allocated the IP address space. byoip or amazon indicates public IP address space allocated by Amazon or space that you have allocated with Bring your own IP (BYOIP). none indicates private space.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpSource>))]
public sealed class IpSource : OpenStringEnum<IpSource>
{
    private IpSource(string value) : base(value)
    {
    }

    public static readonly IpSource Amazon = new("amazon");

    public static readonly IpSource Byoip = new("byoip");

    public static readonly IpSource None = new("none");

    public TResult Match<TResult>(Func<TResult> onAmazon,
        Func<TResult> onByoip,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Amazon => onAmazon(),
            _ when this == Byoip => onByoip(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazon, Action onByoip, Action onNone, Action<string> otherwise)
    {
        if (this == Amazon) onAmazon();
        else if (this == Byoip) onByoip();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
