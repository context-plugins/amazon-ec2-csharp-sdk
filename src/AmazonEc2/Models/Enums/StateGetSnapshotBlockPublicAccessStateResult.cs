using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of block public access for snapshots. Possible values include: block-all-sharing - All public sharing of snapshots is blocked. Users in the account can't request new public sharing. Additionally, snapshots that were already publicly shared are treated as private and are not publicly available. block-new-sharing - Only new public sharing of snapshots is blocked. Users in the account can't request new public sharing. However, snapshots that were already publicly shared, remain publicly available. unblocked - Public sharing is not blocked. Users can publicly share snapshots.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateGetSnapshotBlockPublicAccessStateResult>))]
public sealed class StateGetSnapshotBlockPublicAccessStateResult : OpenStringEnum<StateGetSnapshotBlockPublicAccessStateResult>
{
    private StateGetSnapshotBlockPublicAccessStateResult(string value) : base(value)
    {
    }

    public static readonly StateGetSnapshotBlockPublicAccessStateResult BlockAllSharing = new("block-all-sharing");

    public static readonly StateGetSnapshotBlockPublicAccessStateResult BlockNewSharing = new("block-new-sharing");

    public static readonly StateGetSnapshotBlockPublicAccessStateResult Unblocked = new("unblocked");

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
