using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The mode in which to enable block public access for snapshots for the Region. Specify one of the following values: block-all-sharing - Prevents all public sharing of snapshots in the Region. Users in the account will no longer be able to request new public sharing. Additionally, snapshots that are already publicly shared are treated as private and they are no longer publicly available. block-new-sharing - Prevents only new public sharing of snapshots in the Region. Users in the account will no longer be able to request new public sharing. However, snapshots that are already publicly shared, re
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateBlockallsharing>))]
public sealed class StateBlockallsharing : OpenStringEnum<StateBlockallsharing>
{
    private StateBlockallsharing(string value) : base(value)
    {
    }

    public static readonly StateBlockallsharing BlockAllSharing = new("block-all-sharing");

    public static readonly StateBlockallsharing BlockNewSharing = new("block-new-sharing");

    public static readonly StateBlockallsharing Unblocked = new("unblocked");

    public TResult Match<TResult>(Func<TResult> onBlockAllSharing,
        Func<TResult> onBlockNewSharing,
        Func<TResult> onUnblocked,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BlockAllSharing => onBlockAllSharing(),
            _ when this == BlockNewSharing => onBlockNewSharing(),
            _ when this == Unblocked => onUnblocked(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlockAllSharing, Action onBlockNewSharing, Action onUnblocked, Action<string> otherwise)
    {
        if (this == BlockAllSharing) onBlockAllSharing();
        else if (this == BlockNewSharing) onBlockNewSharing();
        else if (this == Unblocked) onUnblocked();
        else otherwise(Value);
    }
}
