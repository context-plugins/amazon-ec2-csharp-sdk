using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether this is a zonal (single-AZ) or regional (multi-AZ) NAT gateway. A zonal NAT gateway is a NAT Gateway that provides redundancy and scalability within a single availability zone. A regional NAT gateway is a single NAT Gateway that works across multiple availability zones (AZs) in your VPC, providing redundancy, scalability and availability across all the AZs in a Region. For more information, see Regional NAT gateways for automatic multi-AZ expansion in the Amazon VPC User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AvailabilityModeNatGateway>))]
public sealed class AvailabilityModeNatGateway : OpenStringEnum<AvailabilityModeNatGateway>
{
    private AvailabilityModeNatGateway(string value) : base(value)
    {
    }

    public static readonly AvailabilityModeNatGateway Zonal = new("zonal");

    public static readonly AvailabilityModeNatGateway Regional = new("regional");

    public TResult Match<TResult>(Func<TResult> onZonal, Func<TResult> onRegional, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Zonal => onZonal(),
            _ when this == Regional => onRegional(),
            _ => otherwise(Value)
        };

    public void Match(Action onZonal, Action onRegional, Action<string> otherwise)
    {
        if (this == Zonal) onZonal();
        else if (this == Regional) onRegional();
        else otherwise(Value);
    }
}
