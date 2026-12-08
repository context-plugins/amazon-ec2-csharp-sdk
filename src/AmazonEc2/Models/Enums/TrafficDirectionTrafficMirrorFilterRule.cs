using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The traffic direction assigned to the Traffic Mirror rule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrafficDirectionTrafficMirrorFilterRule>))]
public sealed class TrafficDirectionTrafficMirrorFilterRule : OpenStringEnum<TrafficDirectionTrafficMirrorFilterRule>
{
    private TrafficDirectionTrafficMirrorFilterRule(string value) : base(value)
    {
    }

    public static readonly TrafficDirectionTrafficMirrorFilterRule Ingress = new("ingress");

    public static readonly TrafficDirectionTrafficMirrorFilterRule Egress = new("egress");

    public TResult Match<TResult>(Func<TResult> onIngress, Func<TResult> onEgress, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ingress => onIngress(),
            _ when this == Egress => onEgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onIngress, Action onEgress, Action<string> otherwise)
    {
        if (this == Ingress) onIngress();
        else if (this == Egress) onEgress();
        else otherwise(Value);
    }
}
