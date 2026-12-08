using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The tenancy of the instance (if the instance is running in a VPC). An instance with a tenancy of dedicated runs on single-tenant hardware. The host tenancy is not supported for Spot Instances.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TenancySpotPlacement>))]
public sealed class TenancySpotPlacement : OpenStringEnum<TenancySpotPlacement>
{
    private TenancySpotPlacement(string value) : base(value)
    {
    }

    public static readonly TenancySpotPlacement Default = new("default");

    public static readonly TenancySpotPlacement Dedicated = new("dedicated");

    public static readonly TenancySpotPlacement Host = new("host");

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
