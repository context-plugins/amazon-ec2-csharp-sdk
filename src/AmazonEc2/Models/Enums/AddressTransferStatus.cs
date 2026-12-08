using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The Elastic IP address transfer status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AddressTransferStatus>))]
public sealed class AddressTransferStatus : OpenStringEnum<AddressTransferStatus>
{
    private AddressTransferStatus(string value) : base(value)
    {
    }

    public static readonly AddressTransferStatus Pending = new("pending");

    public static readonly AddressTransferStatus Disabled = new("disabled");

    public static readonly AddressTransferStatus Accepted = new("accepted");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onDisabled,
        Func<TResult> onAccepted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Disabled => onDisabled(),
            _ when this == Accepted => onAccepted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onDisabled, Action onAccepted, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Disabled) onDisabled();
        else if (this == Accepted) onAccepted();
        else otherwise(Value);
    }
}
