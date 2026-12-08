using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The exclusion mode for internet gateway traffic. allow-bidirectional: Allow all internet traffic to and from the excluded VPCs and subnets. allow-egress: Allow outbound internet traffic from the excluded VPCs and subnets. Block inbound internet traffic to the excluded VPCs and subnets. Only applies when VPC Block Public Access is set to Bidirectional.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InternetGatewayExclusionMode>))]
public sealed class InternetGatewayExclusionMode : OpenStringEnum<InternetGatewayExclusionMode>
{
    private InternetGatewayExclusionMode(string value) : base(value)
    {
    }

    public static readonly InternetGatewayExclusionMode AllowBidirectional = new("allow-bidirectional");

    public static readonly InternetGatewayExclusionMode AllowEgress = new("allow-egress");

    public TResult Match<TResult>(Func<TResult> onAllowBidirectional,
        Func<TResult> onAllowEgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AllowBidirectional => onAllowBidirectional(),
            _ when this == AllowEgress => onAllowEgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllowBidirectional, Action onAllowEgress, Action<string> otherwise)
    {
        if (this == AllowBidirectional) onAllowBidirectional();
        else if (this == AllowEgress) onAllowEgress();
        else otherwise(Value);
    }
}
