using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether running instances should be terminated if the total target capacity of the EC2 Fleet is decreased below the current size of the EC2 Fleet. Supported only for fleets of type maintain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExcessCapacityTerminationPolicy>))]
public sealed class ExcessCapacityTerminationPolicy : OpenStringEnum<ExcessCapacityTerminationPolicy>
{
    private ExcessCapacityTerminationPolicy(string value) : base(value)
    {
    }

    public static readonly ExcessCapacityTerminationPolicy NoTermination = new("no-termination");

    public static readonly ExcessCapacityTerminationPolicy Termination = new("termination");

    public TResult Match<TResult>(Func<TResult> onNoTermination,
        Func<TResult> onTermination,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoTermination => onNoTermination(),
            _ when this == Termination => onTermination(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoTermination, Action onTermination, Action<string> otherwise)
    {
        if (this == NoTermination) onNoTermination();
        else if (this == Termination) onTermination();
        else otherwise(Value);
    }
}
