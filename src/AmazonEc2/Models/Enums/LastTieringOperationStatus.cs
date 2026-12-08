using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the last archive or restore process.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LastTieringOperationStatus>))]
public sealed class LastTieringOperationStatus : OpenStringEnum<LastTieringOperationStatus>
{
    private LastTieringOperationStatus(string value) : base(value)
    {
    }

    public static readonly LastTieringOperationStatus ArchivalInProgress = new("archival-in-progress");

    public static readonly LastTieringOperationStatus ArchivalCompleted = new("archival-completed");

    public static readonly LastTieringOperationStatus ArchivalFailed = new("archival-failed");

    public static readonly LastTieringOperationStatus TemporaryRestoreInProgress = new("temporary-restore-in-progress");

    public static readonly LastTieringOperationStatus TemporaryRestoreCompleted = new("temporary-restore-completed");

    public static readonly LastTieringOperationStatus TemporaryRestoreFailed = new("temporary-restore-failed");

    public static readonly LastTieringOperationStatus PermanentRestoreInProgress = new("permanent-restore-in-progress");

    public static readonly LastTieringOperationStatus PermanentRestoreCompleted = new("permanent-restore-completed");

    public static readonly LastTieringOperationStatus PermanentRestoreFailed = new("permanent-restore-failed");

    public TResult Match<TResult>(Func<TResult> onArchivalInProgress,
        Func<TResult> onArchivalCompleted,
        Func<TResult> onArchivalFailed,
        Func<TResult> onTemporaryRestoreInProgress,
        Func<TResult> onTemporaryRestoreCompleted,
        Func<TResult> onTemporaryRestoreFailed,
        Func<TResult> onPermanentRestoreInProgress,
        Func<TResult> onPermanentRestoreCompleted,
        Func<TResult> onPermanentRestoreFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ArchivalInProgress => onArchivalInProgress(),
            _ when this == ArchivalCompleted => onArchivalCompleted(),
            _ when this == ArchivalFailed => onArchivalFailed(),
            _ when this == TemporaryRestoreInProgress => onTemporaryRestoreInProgress(),
            _ when this == TemporaryRestoreCompleted => onTemporaryRestoreCompleted(),
            _ when this == TemporaryRestoreFailed => onTemporaryRestoreFailed(),
            _ when this == PermanentRestoreInProgress => onPermanentRestoreInProgress(),
            _ when this == PermanentRestoreCompleted => onPermanentRestoreCompleted(),
            _ when this == PermanentRestoreFailed => onPermanentRestoreFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onArchivalInProgress,
        Action onArchivalCompleted,
        Action onArchivalFailed,
        Action onTemporaryRestoreInProgress,
        Action onTemporaryRestoreCompleted,
        Action onTemporaryRestoreFailed,
        Action onPermanentRestoreInProgress,
        Action onPermanentRestoreCompleted,
        Action onPermanentRestoreFailed,
        Action<string> otherwise)
    {
        if (this == ArchivalInProgress) onArchivalInProgress();
        else if (this == ArchivalCompleted) onArchivalCompleted();
        else if (this == ArchivalFailed) onArchivalFailed();
        else if (this == TemporaryRestoreInProgress) onTemporaryRestoreInProgress();
        else if (this == TemporaryRestoreCompleted) onTemporaryRestoreCompleted();
        else if (this == TemporaryRestoreFailed) onTemporaryRestoreFailed();
        else if (this == PermanentRestoreInProgress) onPermanentRestoreInProgress();
        else if (this == PermanentRestoreCompleted) onPermanentRestoreCompleted();
        else if (this == PermanentRestoreFailed) onPermanentRestoreFailed();
        else otherwise(Value);
    }
}
