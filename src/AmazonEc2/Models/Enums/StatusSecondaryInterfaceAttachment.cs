using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The attachment state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusSecondaryInterfaceAttachment>))]
public sealed class StatusSecondaryInterfaceAttachment : OpenStringEnum<StatusSecondaryInterfaceAttachment>
{
    private StatusSecondaryInterfaceAttachment(string value) : base(value)
    {
    }

    public static readonly StatusSecondaryInterfaceAttachment Attaching = new("attaching");

    public static readonly StatusSecondaryInterfaceAttachment Attached = new("attached");

    public static readonly StatusSecondaryInterfaceAttachment Detaching = new("detaching");

    public static readonly StatusSecondaryInterfaceAttachment Detached = new("detached");

    public TResult Match<TResult>(Func<TResult> onAttaching,
        Func<TResult> onAttached,
        Func<TResult> onDetaching,
        Func<TResult> onDetached,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Attaching => onAttaching(),
            _ when this == Attached => onAttached(),
            _ when this == Detaching => onDetaching(),
            _ when this == Detached => onDetached(),
            _ => otherwise(Value)
        };

    public void Match(Action onAttaching,
        Action onAttached,
        Action onDetaching,
        Action onDetached,
        Action<string> otherwise)
    {
        if (this == Attaching) onAttaching();
        else if (this == Attached) onAttached();
        else if (this == Detaching) onDetaching();
        else if (this == Detached) onDetached();
        else otherwise(Value);
    }
}
