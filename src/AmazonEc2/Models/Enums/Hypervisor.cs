using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The hypervisor type of the image. Only xen is supported. ovm is not supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Hypervisor>))]
public sealed class Hypervisor : OpenStringEnum<Hypervisor>
{
    private Hypervisor(string value) : base(value)
    {
    }

    public static readonly Hypervisor Ovm = new("ovm");

    public static readonly Hypervisor Xen = new("xen");

    public TResult Match<TResult>(Func<TResult> onOvm, Func<TResult> onXen, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ovm => onOvm(),
            _ when this == Xen => onXen(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvm, Action onXen, Action<string> otherwise)
    {
        if (this == Ovm) onOvm();
        else if (this == Xen) onXen();
        else otherwise(Value);
    }
}
