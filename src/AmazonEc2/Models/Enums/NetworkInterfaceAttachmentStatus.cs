using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// For elastic network interfaces, this is the status of whether or not the elastic network interface is attached.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkInterfaceAttachmentStatus>))]
public sealed class NetworkInterfaceAttachmentStatus : OpenStringEnum<NetworkInterfaceAttachmentStatus>
{
    private NetworkInterfaceAttachmentStatus(string value) : base(value)
    {
    }

    public static readonly NetworkInterfaceAttachmentStatus Available = new("available");

    public static readonly NetworkInterfaceAttachmentStatus InUse = new("in-use");

    public TResult Match<TResult>(Func<TResult> onAvailable, Func<TResult> onInUse, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == InUse => onInUse(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onInUse, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == InUse) onInUse();
        else otherwise(Value);
    }
}
