using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of VPC BPA.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateVpcBlockPublicAccessOptions>))]
public sealed class StateVpcBlockPublicAccessOptions : OpenStringEnum<StateVpcBlockPublicAccessOptions>
{
    private StateVpcBlockPublicAccessOptions(string value) : base(value)
    {
    }

    public static readonly StateVpcBlockPublicAccessOptions DefaultState = new("default-state");

    public static readonly StateVpcBlockPublicAccessOptions UpdateInProgress = new("update-in-progress");

    public static readonly StateVpcBlockPublicAccessOptions UpdateComplete = new("update-complete");

    public TResult Match<TResult>(Func<TResult> onDefaultState,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onUpdateComplete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DefaultState => onDefaultState(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == UpdateComplete => onUpdateComplete(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefaultState,
        Action onUpdateInProgress,
        Action onUpdateComplete,
        Action<string> otherwise)
    {
        if (this == DefaultState) onDefaultState();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == UpdateComplete) onUpdateComplete();
        else otherwise(Value);
    }
}
