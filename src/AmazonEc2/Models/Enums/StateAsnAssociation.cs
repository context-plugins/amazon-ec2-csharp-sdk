using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The association's state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAsnAssociation>))]
public sealed class StateAsnAssociation : OpenStringEnum<StateAsnAssociation>
{
    private StateAsnAssociation(string value) : base(value)
    {
    }

    public static readonly StateAsnAssociation Disassociated = new("disassociated");

    public static readonly StateAsnAssociation FailedDisassociation = new("failed-disassociation");

    public static readonly StateAsnAssociation FailedAssociation = new("failed-association");

    public static readonly StateAsnAssociation PendingDisassociation = new("pending-disassociation");

    public static readonly StateAsnAssociation PendingAssociation = new("pending-association");

    public static readonly StateAsnAssociation Associated = new("associated");

    public TResult Match<TResult>(Func<TResult> onDisassociated,
        Func<TResult> onFailedDisassociation,
        Func<TResult> onFailedAssociation,
        Func<TResult> onPendingDisassociation,
        Func<TResult> onPendingAssociation,
        Func<TResult> onAssociated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disassociated => onDisassociated(),
            _ when this == FailedDisassociation => onFailedDisassociation(),
            _ when this == FailedAssociation => onFailedAssociation(),
            _ when this == PendingDisassociation => onPendingDisassociation(),
            _ when this == PendingAssociation => onPendingAssociation(),
            _ when this == Associated => onAssociated(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisassociated,
        Action onFailedDisassociation,
        Action onFailedAssociation,
        Action onPendingDisassociation,
        Action onPendingAssociation,
        Action onAssociated,
        Action<string> otherwise)
    {
        if (this == Disassociated) onDisassociated();
        else if (this == FailedDisassociation) onFailedDisassociation();
        else if (this == FailedAssociation) onFailedAssociation();
        else if (this == PendingDisassociation) onPendingDisassociation();
        else if (this == PendingAssociation) onPendingAssociation();
        else if (this == Associated) onAssociated();
        else otherwise(Value);
    }
}
