using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The scope of usage/charges.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScopePayerResponsibilityEntry>))]
public sealed class ScopePayerResponsibilityEntry : OpenStringEnum<ScopePayerResponsibilityEntry>
{
    private ScopePayerResponsibilityEntry(string value) : base(value)
    {
    }

    public static readonly ScopePayerResponsibilityEntry VpcEndpointCharges = new("vpc-endpoint-charges");

    public static readonly ScopePayerResponsibilityEntry ResourceGatewayCharges = new("resource-gateway-charges");

    public TResult Match<TResult>(Func<TResult> onVpcEndpointCharges,
        Func<TResult> onResourceGatewayCharges,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VpcEndpointCharges => onVpcEndpointCharges(),
            _ when this == ResourceGatewayCharges => onResourceGatewayCharges(),
            _ => otherwise(Value)
        };

    public void Match(Action onVpcEndpointCharges, Action onResourceGatewayCharges, Action<string> otherwise)
    {
        if (this == VpcEndpointCharges) onVpcEndpointCharges();
        else if (this == ResourceGatewayCharges) onResourceGatewayCharges();
        else otherwise(Value);
    }
}
