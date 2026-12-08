using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of instance status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameInstanceStatusDetails>))]
public sealed class NameInstanceStatusDetails : OpenStringEnum<NameInstanceStatusDetails>
{
    private NameInstanceStatusDetails(string value) : base(value)
    {
    }

    public static readonly NameInstanceStatusDetails Reachability = new("reachability");

    public TResult Match<TResult>(Func<TResult> onReachability, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Reachability => onReachability(),
            _ => otherwise(Value)
        };

    public void Match(Action onReachability, Action<string> otherwise)
    {
        if (this == Reachability) onReachability();
        else otherwise(Value);
    }
}
