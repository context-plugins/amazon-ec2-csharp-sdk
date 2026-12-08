using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The name of the attached EBS status check.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameEbsStatusDetails>))]
public sealed class NameEbsStatusDetails : OpenStringEnum<NameEbsStatusDetails>
{
    private NameEbsStatusDetails(string value) : base(value)
    {
    }

    public static readonly NameEbsStatusDetails Reachability = new("reachability");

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
