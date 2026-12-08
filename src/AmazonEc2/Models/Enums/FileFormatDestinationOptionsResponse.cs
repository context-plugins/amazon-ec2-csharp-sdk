using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The format for the flow log.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileFormatDestinationOptionsResponse>))]
public sealed class FileFormatDestinationOptionsResponse : OpenStringEnum<FileFormatDestinationOptionsResponse>
{
    private FileFormatDestinationOptionsResponse(string value) : base(value)
    {
    }

    public static readonly FileFormatDestinationOptionsResponse PlainText = new("plain-text");

    public static readonly FileFormatDestinationOptionsResponse Parquet = new("parquet");

    public TResult Match<TResult>(Func<TResult> onPlainText,
        Func<TResult> onParquet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PlainText => onPlainText(),
            _ when this == Parquet => onParquet(),
            _ => otherwise(Value)
        };

    public void Match(Action onPlainText, Action onParquet, Action<string> otherwise)
    {
        if (this == PlainText) onPlainText();
        else if (this == Parquet) onParquet();
        else otherwise(Value);
    }
}
