using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the network interface.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusInstanceNetworkInterface>))]
public sealed class StatusInstanceNetworkInterface : OpenStringEnum<StatusInstanceNetworkInterface>
{
    private StatusInstanceNetworkInterface(string value) : base(value)
    {
    }

    public static readonly StatusInstanceNetworkInterface Available = new("available");

    public static readonly StatusInstanceNetworkInterface Associated = new("associated");

    public static readonly StatusInstanceNetworkInterface Attaching = new("attaching");

    public static readonly StatusInstanceNetworkInterface InUse = new("in-use");

    public static readonly StatusInstanceNetworkInterface Detaching = new("detaching");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onAssociated,
        Func<TResult> onAttaching,
        Func<TResult> onInUse,
        Func<TResult> onDetaching,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Associated => onAssociated(),
            _ when this == Attaching => onAttaching(),
            _ when this == InUse => onInUse(),
            _ when this == Detaching => onDetaching(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable,
        Action onAssociated,
        Action onAttaching,
        Action onInUse,
        Action onDetaching,
        Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Associated) onAssociated();
        else if (this == Attaching) onAttaching();
        else if (this == InUse) onInUse();
        else if (this == Detaching) onDetaching();
        else otherwise(Value);
    }
}
