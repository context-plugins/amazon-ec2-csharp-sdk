using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The payer responsibility.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PayerResponsibility>))]
public sealed class PayerResponsibility : OpenStringEnum<PayerResponsibility>
{
    private PayerResponsibility(string value) : base(value)
    {
    }

    public static readonly PayerResponsibility ServiceOwner = new("ServiceOwner");

    public TResult Match<TResult>(Func<TResult> onServiceOwner, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ServiceOwner => onServiceOwner(),
            _ => otherwise(Value)
        };

    public void Match(Action onServiceOwner, Action<string> otherwise)
    {
        if (this == ServiceOwner) onServiceOwner();
        else otherwise(Value);
    }
}
