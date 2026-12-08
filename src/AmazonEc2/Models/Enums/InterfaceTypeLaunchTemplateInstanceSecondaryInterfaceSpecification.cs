using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of secondary interface.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InterfaceTypeLaunchTemplateInstanceSecondaryInterfaceSpecification>))]
public sealed class InterfaceTypeLaunchTemplateInstanceSecondaryInterfaceSpecification : OpenStringEnum<InterfaceTypeLaunchTemplateInstanceSecondaryInterfaceSpecification>
{
    private InterfaceTypeLaunchTemplateInstanceSecondaryInterfaceSpecification(string value) : base(value)
    {
    }

    public static readonly InterfaceTypeLaunchTemplateInstanceSecondaryInterfaceSpecification Secondary = new(
        "secondary");

    public TResult Match<TResult>(Func<TResult> onSecondary, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Secondary => onSecondary(),
            _ => otherwise(Value)
        };

    public void Match(Action onSecondary, Action<string> otherwise)
    {
        if (this == Secondary) onSecondary();
        else otherwise(Value);
    }
}
