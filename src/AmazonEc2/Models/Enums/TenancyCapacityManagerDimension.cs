using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The tenancy of the EC2 instances associated with this capacity dimension. Valid values are 'default' for shared tenancy, 'dedicated' for dedicated instances, or 'host' for dedicated hosts.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TenancyCapacityManagerDimension>))]
public sealed class TenancyCapacityManagerDimension : OpenStringEnum<TenancyCapacityManagerDimension>
{
    private TenancyCapacityManagerDimension(string value) : base(value)
    {
    }

    public static readonly TenancyCapacityManagerDimension Default = new("default");

    public static readonly TenancyCapacityManagerDimension Dedicated = new("dedicated");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onDedicated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Dedicated => onDedicated(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onDedicated, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Dedicated) onDedicated();
        else otherwise(Value);
    }
}
