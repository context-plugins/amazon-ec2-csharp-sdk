using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusNetworkInsightsAccessScopeAnalysis>))]
public sealed class StatusNetworkInsightsAccessScopeAnalysis : OpenStringEnum<StatusNetworkInsightsAccessScopeAnalysis>
{
    private StatusNetworkInsightsAccessScopeAnalysis(string value) : base(value)
    {
    }

    public static readonly StatusNetworkInsightsAccessScopeAnalysis Running = new("running");

    public static readonly StatusNetworkInsightsAccessScopeAnalysis Succeeded = new("succeeded");

    public static readonly StatusNetworkInsightsAccessScopeAnalysis Failed = new("failed");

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
