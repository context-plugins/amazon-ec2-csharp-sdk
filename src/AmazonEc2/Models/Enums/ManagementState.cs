using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The management state of the resource. For more information about management states, see Monitor CIDR usage by resource in the Amazon VPC IPAM User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ManagementState>))]
public sealed class ManagementState : OpenStringEnum<ManagementState>
{
    private ManagementState(string value) : base(value)
    {
    }

    public static readonly ManagementState Managed = new("managed");

    public static readonly ManagementState Unmanaged = new("unmanaged");

    public static readonly ManagementState Ignored = new("ignored");

    public TResult Match<TResult>(Func<TResult> onManaged,
        Func<TResult> onUnmanaged,
        Func<TResult> onIgnored,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Managed => onManaged(),
            _ when this == Unmanaged => onUnmanaged(),
            _ when this == Ignored => onIgnored(),
            _ => otherwise(Value)
        };

    public void Match(Action onManaged, Action onUnmanaged, Action onIgnored, Action<string> otherwise)
    {
        if (this == Managed) onManaged();
        else if (this == Unmanaged) onUnmanaged();
        else if (this == Ignored) onIgnored();
        else otherwise(Value);
    }
}
