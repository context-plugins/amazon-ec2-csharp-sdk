using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AcceleratorType>))]
public sealed class AcceleratorType : OpenStringEnum<AcceleratorType>
{
    private AcceleratorType(string value) : base(value)
    {
    }

    public static readonly AcceleratorType Gpu = new("gpu");

    public static readonly AcceleratorType Fpga = new("fpga");

    public static readonly AcceleratorType Inference = new("inference");

    public static readonly AcceleratorType Media = new("media");

    public TResult Match<TResult>(Func<TResult> onGpu,
        Func<TResult> onFpga,
        Func<TResult> onInference,
        Func<TResult> onMedia,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Gpu => onGpu(),
            _ when this == Fpga => onFpga(),
            _ when this == Inference => onInference(),
            _ when this == Media => onMedia(),
            _ => otherwise(Value)
        };

    public void Match(Action onGpu, Action onFpga, Action onInference, Action onMedia, Action<string> otherwise)
    {
        if (this == Gpu) onGpu();
        else if (this == Fpga) onFpga();
        else if (this == Inference) onInference();
        else if (this == Media) onMedia();
        else otherwise(Value);
    }
}
