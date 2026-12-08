using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of permission.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PermissionNetworkInterfacePermission>))]
public sealed class PermissionNetworkInterfacePermission : OpenStringEnum<PermissionNetworkInterfacePermission>
{
    private PermissionNetworkInterfacePermission(string value) : base(value)
    {
    }

    public static readonly PermissionNetworkInterfacePermission InstanceAttach = new("INSTANCE-ATTACH");

    public static readonly PermissionNetworkInterfacePermission EipAssociate = new("EIP-ASSOCIATE");

    public TResult Match<TResult>(Func<TResult> onInstanceAttach,
        Func<TResult> onEipAssociate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InstanceAttach => onInstanceAttach(),
            _ when this == EipAssociate => onEipAssociate(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstanceAttach, Action onEipAssociate, Action<string> otherwise)
    {
        if (this == InstanceAttach) onInstanceAttach();
        else if (this == EipAssociate) onEipAssociate();
        else otherwise(Value);
    }
}
