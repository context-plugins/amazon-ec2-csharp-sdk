using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the prefix list.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateManagedPrefixList>))]
public sealed class StateManagedPrefixList : OpenStringEnum<StateManagedPrefixList>
{
    private StateManagedPrefixList(string value) : base(value)
    {
    }

    public static readonly StateManagedPrefixList CreateInProgress = new("create-in-progress");

    public static readonly StateManagedPrefixList CreateComplete = new("create-complete");

    public static readonly StateManagedPrefixList CreateFailed = new("create-failed");

    public static readonly StateManagedPrefixList ModifyInProgress = new("modify-in-progress");

    public static readonly StateManagedPrefixList ModifyComplete = new("modify-complete");

    public static readonly StateManagedPrefixList ModifyFailed = new("modify-failed");

    public static readonly StateManagedPrefixList RestoreInProgress = new("restore-in-progress");

    public static readonly StateManagedPrefixList RestoreComplete = new("restore-complete");

    public static readonly StateManagedPrefixList RestoreFailed = new("restore-failed");

    public static readonly StateManagedPrefixList DeleteInProgress = new("delete-in-progress");

    public static readonly StateManagedPrefixList DeleteComplete = new("delete-complete");

    public static readonly StateManagedPrefixList DeleteFailed = new("delete-failed");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onCreateComplete,
        Func<TResult> onCreateFailed,
        Func<TResult> onModifyInProgress,
        Func<TResult> onModifyComplete,
        Func<TResult> onModifyFailed,
        Func<TResult> onRestoreInProgress,
        Func<TResult> onRestoreComplete,
        Func<TResult> onRestoreFailed,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteComplete,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateComplete => onCreateComplete(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == ModifyInProgress => onModifyInProgress(),
            _ when this == ModifyComplete => onModifyComplete(),
            _ when this == ModifyFailed => onModifyFailed(),
            _ when this == RestoreInProgress => onRestoreInProgress(),
            _ when this == RestoreComplete => onRestoreComplete(),
            _ when this == RestoreFailed => onRestoreFailed(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteComplete => onDeleteComplete(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateInProgress,
        Action onCreateComplete,
        Action onCreateFailed,
        Action onModifyInProgress,
        Action onModifyComplete,
        Action onModifyFailed,
        Action onRestoreInProgress,
        Action onRestoreComplete,
        Action onRestoreFailed,
        Action onDeleteInProgress,
        Action onDeleteComplete,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateComplete) onCreateComplete();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == ModifyInProgress) onModifyInProgress();
        else if (this == ModifyComplete) onModifyComplete();
        else if (this == ModifyFailed) onModifyFailed();
        else if (this == RestoreInProgress) onRestoreInProgress();
        else if (this == RestoreComplete) onRestoreComplete();
        else if (this == RestoreFailed) onRestoreFailed();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteComplete) onDeleteComplete();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
