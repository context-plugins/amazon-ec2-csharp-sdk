using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of block public access for snapshots for the account and Region. Returns either block-all-sharing or block-new-sharing if the request succeeds.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateEnableSnapshotBlockPublicAccessResult>))]
public sealed class StateEnableSnapshotBlockPublicAccessResult : OpenStringEnum<StateEnableSnapshotBlockPublicAccessResult>
{
    private StateEnableSnapshotBlockPublicAccessResult(string value) : base(value)
    {
    }

    public static readonly StateEnableSnapshotBlockPublicAccessResult BlockAllSharing = new("block-all-sharing");

    public static readonly StateEnableSnapshotBlockPublicAccessResult BlockNewSharing = new("block-new-sharing");

    public static readonly StateEnableSnapshotBlockPublicAccessResult Unblocked = new("unblocked");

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
