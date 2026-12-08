using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the cancellation quote. Possible values include pending, active, and expired.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QuoteState>))]
public sealed class QuoteState : OpenStringEnum<QuoteState>
{
    private QuoteState(string value) : base(value)
    {
    }

    public static readonly QuoteState Pending = new("pending");

    public static readonly QuoteState Active = new("active");

    public static readonly QuoteState Expired = new("expired");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onActive,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Active => onActive(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onActive, Action onExpired, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Active) onActive();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
