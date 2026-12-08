using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Limits which service in Amazon Web Services that the pool can be used in. "ec2", for example, allows users to use space for Elastic IP addresses and VPCs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AwsService>))]
public sealed class AwsService : OpenStringEnum<AwsService>
{
    private AwsService(string value) : base(value)
    {
    }

    public static readonly AwsService Ec2 = new("ec2");

    public static readonly AwsService GlobalServices = new("global-services");

    public TResult Match<TResult>(Func<TResult> onEc2,
        Func<TResult> onGlobalServices,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2 => onEc2(),
            _ when this == GlobalServices => onGlobalServices(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2, Action onGlobalServices, Action<string> otherwise)
    {
        if (this == Ec2) onEc2();
        else if (this == GlobalServices) onGlobalServices();
        else otherwise(Value);
    }
}
