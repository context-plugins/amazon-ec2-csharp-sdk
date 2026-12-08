using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The attribute.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeWithoutDescription>))]
public sealed class AttributeWithoutDescription : OpenStringEnum<AttributeWithoutDescription>
{
    private AttributeWithoutDescription(string value) : base(value)
    {
    }

    public static readonly AttributeWithoutDescription LoadPermission = new("loadPermission");

    public TResult Match<TResult>(Func<TResult> onLoadPermission, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LoadPermission => onLoadPermission(),
            _ => otherwise(Value)
        };

    public void Match(Action onLoadPermission, Action<string> otherwise)
    {
        if (this == LoadPermission) onLoadPermission();
        else otherwise(Value);
    }
}
