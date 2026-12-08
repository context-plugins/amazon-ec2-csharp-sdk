using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The Amazon Web Services account to which the usage is charged.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PayerResponsibilityType>))]
public sealed class PayerResponsibilityType : OpenStringEnum<PayerResponsibilityType>
{
    private PayerResponsibilityType(string value) : base(value)
    {
    }

    public static readonly PayerResponsibilityType VpcEndpointAccount = new("vpc-endpoint-account");

    public static readonly PayerResponsibilityType ResourceGatewayAccount = new("resource-gateway-account");

    public static readonly PayerResponsibilityType VpcEndpointServiceAccount = new("vpc-endpoint-service-account");

    public TResult Match<TResult>(Func<TResult> onVpcEndpointAccount,
        Func<TResult> onResourceGatewayAccount,
        Func<TResult> onVpcEndpointServiceAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VpcEndpointAccount => onVpcEndpointAccount(),
            _ when this == ResourceGatewayAccount => onResourceGatewayAccount(),
            _ when this == VpcEndpointServiceAccount => onVpcEndpointServiceAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onVpcEndpointAccount,
        Action onResourceGatewayAccount,
        Action onVpcEndpointServiceAccount,
        Action<string> otherwise)
    {
        if (this == VpcEndpointAccount) onVpcEndpointAccount();
        else if (this == ResourceGatewayAccount) onResourceGatewayAccount();
        else if (this == VpcEndpointServiceAccount) onVpcEndpointServiceAccount();
        else otherwise(Value);
    }
}
