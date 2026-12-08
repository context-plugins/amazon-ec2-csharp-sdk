using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The action to take on the filtered traffic.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleActionAmazonElasticComputeCloudTrafficMirrorFilterRuleApi>))]
public sealed class RuleActionAmazonElasticComputeCloudTrafficMirrorFilterRuleApi : OpenStringEnum<RuleActionAmazonElasticComputeCloudTrafficMirrorFilterRuleApi>
{
    private RuleActionAmazonElasticComputeCloudTrafficMirrorFilterRuleApi(string value) : base(value)
    {
    }

    public static readonly RuleActionAmazonElasticComputeCloudTrafficMirrorFilterRuleApi Accept = new("accept");

    public static readonly RuleActionAmazonElasticComputeCloudTrafficMirrorFilterRuleApi Reject = new("reject");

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
