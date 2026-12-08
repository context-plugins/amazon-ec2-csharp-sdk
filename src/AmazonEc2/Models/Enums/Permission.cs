using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of permission to grant.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Permission>))]
public sealed class Permission : OpenStringEnum<Permission>
{
    private Permission(string value) : base(value)
    {
    }

    public static readonly Permission InstanceAttach = new("INSTANCE-ATTACH");

    public static readonly Permission EipAssociate = new("EIP-ASSOCIATE");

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
