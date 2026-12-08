using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current attachment state of the appliance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttachmentState>))]
public sealed class AttachmentState : OpenStringEnum<AttachmentState>
{
    private AttachmentState(string value) : base(value)
    {
    }

    public static readonly AttachmentState Attaching = new("attaching");

    public static readonly AttachmentState Attached = new("attached");

    public static readonly AttachmentState Detaching = new("detaching");

    public static readonly AttachmentState Detached = new("detached");

    public static readonly AttachmentState AttachFailed = new("attach-failed");

    public static readonly AttachmentState DetachFailed = new("detach-failed");

    public TResult Match<TResult>(Func<TResult> onAttaching,
        Func<TResult> onAttached,
        Func<TResult> onDetaching,
        Func<TResult> onDetached,
        Func<TResult> onAttachFailed,
        Func<TResult> onDetachFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Attaching => onAttaching(),
            _ when this == Attached => onAttached(),
            _ when this == Detaching => onDetaching(),
            _ when this == Detached => onDetached(),
            _ when this == AttachFailed => onAttachFailed(),
            _ when this == DetachFailed => onDetachFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAttaching,
        Action onAttached,
        Action onDetaching,
        Action onDetached,
        Action onAttachFailed,
        Action onDetachFailed,
        Action<string> otherwise)
    {
        if (this == Attaching) onAttaching();
        else if (this == Attached) onAttached();
        else if (this == Detaching) onDetaching();
        else if (this == Detached) onDetached();
        else if (this == AttachFailed) onAttachFailed();
        else if (this == DetachFailed) onDetachFailed();
        else otherwise(Value);
    }
}
