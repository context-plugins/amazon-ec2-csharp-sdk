using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The file format of the exported data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputFormat>))]
public sealed class OutputFormat : OpenStringEnum<OutputFormat>
{
    private OutputFormat(string value) : base(value)
    {
    }

    public static readonly OutputFormat Csv = new("csv");

    public static readonly OutputFormat Parquet = new("parquet");

    public TResult Match<TResult>(Func<TResult> onCsv, Func<TResult> onParquet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Csv => onCsv(),
            _ when this == Parquet => onParquet(),
            _ => otherwise(Value)
        };

    public void Match(Action onCsv, Action onParquet, Action<string> otherwise)
    {
        if (this == Csv) onCsv();
        else if (this == Parquet) onParquet();
        else otherwise(Value);
    }
}
