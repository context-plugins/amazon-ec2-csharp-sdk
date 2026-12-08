using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current data ingestion status. Initial ingestion may take several hours after enabling Capacity Manager.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IngestionStatus>))]
public sealed class IngestionStatus : OpenStringEnum<IngestionStatus>
{
    private IngestionStatus(string value) : base(value)
    {
    }

    public static readonly IngestionStatus InitialIngestionInProgress = new("initial-ingestion-in-progress");

    public static readonly IngestionStatus IngestionComplete = new("ingestion-complete");

    public static readonly IngestionStatus IngestionFailed = new("ingestion-failed");

    public TResult Match<TResult>(Func<TResult> onInitialIngestionInProgress,
        Func<TResult> onIngestionComplete,
        Func<TResult> onIngestionFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InitialIngestionInProgress => onInitialIngestionInProgress(),
            _ when this == IngestionComplete => onIngestionComplete(),
            _ when this == IngestionFailed => onIngestionFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitialIngestionInProgress,
        Action onIngestionComplete,
        Action onIngestionFailed,
        Action<string> otherwise)
    {
        if (this == InitialIngestionInProgress) onInitialIngestionInProgress();
        else if (this == IngestionComplete) onIngestionComplete();
        else if (this == IngestionFailed) onIngestionFailed();
        else otherwise(Value);
    }
}
