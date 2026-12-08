using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The action assigned to the Traffic Mirror rule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleActionTrafficMirrorFilterRule>))]
public sealed class RuleActionTrafficMirrorFilterRule : OpenStringEnum<RuleActionTrafficMirrorFilterRule>
{
    private RuleActionTrafficMirrorFilterRule(string value) : base(value)
    {
    }

    public static readonly RuleActionTrafficMirrorFilterRule Accept = new("accept");

    public static readonly RuleActionTrafficMirrorFilterRule Reject = new("reject");

    public TResult Match<TResult>(Func<TResult> onAccept, Func<TResult> onReject, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Accept => onAccept(),
            _ when this == Reject => onReject(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccept, Action onReject, Action<string> otherwise)
    {
        if (this == Accept) onAccept();
        else if (this == Reject) onReject();
        else otherwise(Value);
    }
}
