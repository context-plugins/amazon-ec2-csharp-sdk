using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The encryption mode for the account encryption control configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeVariantGpfqsh>))]
public sealed class ModeVariantGpfqsh : OpenStringEnum<ModeVariantGpfqsh>
{
    private ModeVariantGpfqsh(string value) : base(value)
    {
    }

    public static readonly ModeVariantGpfqsh Unmanaged = new("unmanaged");

    public static readonly ModeVariantGpfqsh AttemptMonitor = new("attempt-monitor");

    public static readonly ModeVariantGpfqsh AttemptEnforce = new("attempt-enforce");

    public TResult Match<TResult>(Func<TResult> onUnmanaged,
        Func<TResult> onAttemptMonitor,
        Func<TResult> onAttemptEnforce,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unmanaged => onUnmanaged(),
            _ when this == AttemptMonitor => onAttemptMonitor(),
            _ when this == AttemptEnforce => onAttemptEnforce(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnmanaged, Action onAttemptMonitor, Action onAttemptEnforce, Action<string> otherwise)
    {
        if (this == Unmanaged) onUnmanaged();
        else if (this == AttemptMonitor) onAttemptMonitor();
        else if (this == AttemptEnforce) onAttemptEnforce();
        else otherwise(Value);
    }
}
