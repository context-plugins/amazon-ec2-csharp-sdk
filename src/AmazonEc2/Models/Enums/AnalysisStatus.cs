using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of Network Access Scope Analysis.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AnalysisStatus>))]
public sealed class AnalysisStatus : OpenStringEnum<AnalysisStatus>
{
    private AnalysisStatus(string value) : base(value)
    {
    }

    public static readonly AnalysisStatus Running = new("running");

    public static readonly AnalysisStatus Succeeded = new("succeeded");

    public static readonly AnalysisStatus Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning, Action onSucceeded, Action onFailed, Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
