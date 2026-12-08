using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RemoveField>))]
public sealed class RemoveField : OpenStringEnum<RemoveField>
{
    private RemoveField(string value) : base(value)
    {
    }

    public static readonly RemoveField DestinationPortRange = new("destination-port-range");

    public static readonly RemoveField SourcePortRange = new("source-port-range");

    public static readonly RemoveField Protocol = new("protocol");

    public static readonly RemoveField Description = new("description");

    public TResult Match<TResult>(Func<TResult> onDestinationPortRange,
        Func<TResult> onSourcePortRange,
        Func<TResult> onProtocol,
        Func<TResult> onDescription,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DestinationPortRange => onDestinationPortRange(),
            _ when this == SourcePortRange => onSourcePortRange(),
            _ when this == Protocol => onProtocol(),
            _ when this == Description => onDescription(),
            _ => otherwise(Value)
        };

    public void Match(Action onDestinationPortRange,
        Action onSourcePortRange,
        Action onProtocol,
        Action onDescription,
        Action<string> otherwise)
    {
        if (this == DestinationPortRange) onDestinationPortRange();
        else if (this == SourcePortRange) onSourcePortRange();
        else if (this == Protocol) onProtocol();
        else if (this == Description) onDescription();
        else otherwise(Value);
    }
}
