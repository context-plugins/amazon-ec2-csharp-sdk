using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the metadata option changes. pending - The metadata options are being updated and the instance is not ready to process metadata traffic with the new selection. applied - The metadata options have been successfully applied on the instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateInstanceMetadataOptionsResponse>))]
public sealed class StateInstanceMetadataOptionsResponse : OpenStringEnum<StateInstanceMetadataOptionsResponse>
{
    private StateInstanceMetadataOptionsResponse(string value) : base(value)
    {
    }

    public static readonly StateInstanceMetadataOptionsResponse Pending = new("pending");

    public static readonly StateInstanceMetadataOptionsResponse Applied = new("applied");

    public TResult Match<TResult>(Func<TResult> onPending, Func<TResult> onApplied, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Applied => onApplied(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onApplied, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Applied) onApplied();
        else otherwise(Value);
    }
}
