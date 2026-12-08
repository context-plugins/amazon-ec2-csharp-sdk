using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeVerifiedAccessLogDeliveryStatus>))]
public sealed class CodeVerifiedAccessLogDeliveryStatus : OpenStringEnum<CodeVerifiedAccessLogDeliveryStatus>
{
    private CodeVerifiedAccessLogDeliveryStatus(string value) : base(value)
    {
    }

    public static readonly CodeVerifiedAccessLogDeliveryStatus Success = new("success");

    public static readonly CodeVerifiedAccessLogDeliveryStatus Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onSuccess, Func<TResult> onFailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess, Action onFailed, Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
