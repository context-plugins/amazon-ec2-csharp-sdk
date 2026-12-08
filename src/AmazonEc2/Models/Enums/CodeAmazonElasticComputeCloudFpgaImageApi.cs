using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state. The following are the possible values: pending - AFI bitstream generation is in progress. available - The AFI is available for use. failed - AFI bitstream generation failed. unavailable - The AFI is no longer available for use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonElasticComputeCloudFpgaImageApi>))]
public sealed class CodeAmazonElasticComputeCloudFpgaImageApi : OpenStringEnum<CodeAmazonElasticComputeCloudFpgaImageApi>
{
    private CodeAmazonElasticComputeCloudFpgaImageApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonElasticComputeCloudFpgaImageApi Pending = new("pending");

    public static readonly CodeAmazonElasticComputeCloudFpgaImageApi Failed = new("failed");

    public static readonly CodeAmazonElasticComputeCloudFpgaImageApi Available = new("available");

    public static readonly CodeAmazonElasticComputeCloudFpgaImageApi Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onFailed,
        Func<TResult> onAvailable,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Failed => onFailed(),
            _ when this == Available => onAvailable(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onFailed,
        Action onAvailable,
        Action onUnavailable,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Failed) onFailed();
        else if (this == Available) onAvailable();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
