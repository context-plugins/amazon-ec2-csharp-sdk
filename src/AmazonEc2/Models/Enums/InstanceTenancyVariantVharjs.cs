using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The tenancy of the instances covered by the reservation. A Reserved Instance with a tenancy of dedicated is applied to instances that run in a VPC on single-tenant hardware (i.e., Dedicated Instances). Important: The host value cannot be used with this parameter. Use the default or dedicated values only. Default: default
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceTenancyVariantVharjs>))]
public sealed class InstanceTenancyVariantVharjs : OpenStringEnum<InstanceTenancyVariantVharjs>
{
    private InstanceTenancyVariantVharjs(string value) : base(value)
    {
    }

    public static readonly InstanceTenancyVariantVharjs Default = new("default");

    public static readonly InstanceTenancyVariantVharjs Dedicated = new("dedicated");

    public static readonly InstanceTenancyVariantVharjs Host = new("host");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onDedicated,
        Func<TResult> onHost,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Dedicated => onDedicated(),
            _ when this == Host => onHost(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onDedicated, Action onHost, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Dedicated) onDedicated();
        else if (this == Host) onHost();
        else otherwise(Value);
    }
}
