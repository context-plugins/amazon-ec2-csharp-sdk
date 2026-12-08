using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of virtualization of the AMI.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VirtualizationType>))]
public sealed class VirtualizationType : OpenStringEnum<VirtualizationType>
{
    private VirtualizationType(string value) : base(value)
    {
    }

    public static readonly VirtualizationType Hvm = new("hvm");

    public static readonly VirtualizationType Paravirtual = new("paravirtual");

    public TResult Match<TResult>(Func<TResult> onHvm, Func<TResult> onParavirtual, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hvm => onHvm(),
            _ when this == Paravirtual => onParavirtual(),
            _ => otherwise(Value)
        };

    public void Match(Action onHvm, Action onParavirtual, Action<string> otherwise)
    {
        if (this == Hvm) onHvm();
        else if (this == Paravirtual) onParavirtual();
        else otherwise(Value);
    }
}
