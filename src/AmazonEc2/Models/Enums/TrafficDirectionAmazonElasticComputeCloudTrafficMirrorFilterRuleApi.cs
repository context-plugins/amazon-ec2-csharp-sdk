using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of traffic.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrafficDirectionAmazonElasticComputeCloudTrafficMirrorFilterRuleApi>))]
public sealed class TrafficDirectionAmazonElasticComputeCloudTrafficMirrorFilterRuleApi : OpenStringEnum<TrafficDirectionAmazonElasticComputeCloudTrafficMirrorFilterRuleApi>
{
    private TrafficDirectionAmazonElasticComputeCloudTrafficMirrorFilterRuleApi(string value) : base(value)
    {
    }

    public static readonly TrafficDirectionAmazonElasticComputeCloudTrafficMirrorFilterRuleApi Ingress = new("ingress");

    public static readonly TrafficDirectionAmazonElasticComputeCloudTrafficMirrorFilterRuleApi Egress = new("egress");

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
