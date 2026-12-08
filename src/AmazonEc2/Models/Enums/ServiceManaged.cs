using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The service that manages the elastic IP address. The only option supported today is alb.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceManaged>))]
public sealed class ServiceManaged : OpenStringEnum<ServiceManaged>
{
    private ServiceManaged(string value) : base(value)
    {
    }

    public static readonly ServiceManaged Alb = new("alb");

    public static readonly ServiceManaged Nlb = new("nlb");

    public static readonly ServiceManaged Rnat = new("rnat");

    public static readonly ServiceManaged Rds = new("rds");

    public TResult Match<TResult>(Func<TResult> onAlb,
        Func<TResult> onNlb,
        Func<TResult> onRnat,
        Func<TResult> onRds,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Alb => onAlb(),
            _ when this == Nlb => onNlb(),
            _ when this == Rnat => onRnat(),
            _ when this == Rds => onRds(),
            _ => otherwise(Value)
        };

    public void Match(Action onAlb, Action onNlb, Action onRnat, Action onRds, Action<string> otherwise)
    {
        if (this == Alb) onAlb();
        else if (this == Nlb) onNlb();
        else if (this == Rnat) onRnat();
        else if (this == Rds) onRds();
        else otherwise(Value);
    }
}
