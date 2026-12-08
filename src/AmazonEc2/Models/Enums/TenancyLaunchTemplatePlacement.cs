using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The tenancy of the instance. An instance with a tenancy of dedicated runs on single-tenant hardware.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TenancyLaunchTemplatePlacement>))]
public sealed class TenancyLaunchTemplatePlacement : OpenStringEnum<TenancyLaunchTemplatePlacement>
{
    private TenancyLaunchTemplatePlacement(string value) : base(value)
    {
    }

    public static readonly TenancyLaunchTemplatePlacement Default = new("default");

    public static readonly TenancyLaunchTemplatePlacement Dedicated = new("dedicated");

    public static readonly TenancyLaunchTemplatePlacement Host = new("host");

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
