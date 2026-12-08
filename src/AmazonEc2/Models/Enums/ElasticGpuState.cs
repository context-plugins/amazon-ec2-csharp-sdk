using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the Elastic Graphics accelerator.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ElasticGpuState>))]
public sealed class ElasticGpuState : OpenStringEnum<ElasticGpuState>
{
    private ElasticGpuState(string value) : base(value)
    {
    }

    public static readonly ElasticGpuState Attached = new("ATTACHED");

    public TResult Match<TResult>(Func<TResult> onAttached, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Attached => onAttached(),
            _ => otherwise(Value)
        };

    public void Match(Action onAttached, Action<string> otherwise)
    {
        if (this == Attached) onAttached();
        else otherwise(Value);
    }
}
