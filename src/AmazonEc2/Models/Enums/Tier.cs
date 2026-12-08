using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// IPAM is offered in a Free Tier and an Advanced Tier. For more information about the features available in each tier and the costs associated with the tiers, see Amazon VPC pricing &gt; IPAM tab.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Tier>))]
public sealed class Tier : OpenStringEnum<Tier>
{
    private Tier(string value) : base(value)
    {
    }

    public static readonly Tier Free = new("free");

    public static readonly Tier Advanced = new("advanced");

    public TResult Match<TResult>(Func<TResult> onFree, Func<TResult> onAdvanced, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Free => onFree(),
            _ when this == Advanced => onAdvanced(),
            _ => otherwise(Value)
        };

    public void Match(Action onFree, Action onAdvanced, Action<string> otherwise)
    {
        if (this == Free) onFree();
        else if (this == Advanced) onAdvanced();
        else otherwise(Value);
    }
}
