using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MarketType>))]
public sealed class MarketType : OpenStringEnum<MarketType>
{
    private MarketType(string value) : base(value)
    {
    }

    public static readonly MarketType OnDemand = new("on-demand");

    public TResult Match<TResult>(Func<TResult> onOnDemand, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnDemand => onOnDemand(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnDemand, Action<string> otherwise)
    {
        if (this == OnDemand) onOnDemand();
        else otherwise(Value);
    }
}
