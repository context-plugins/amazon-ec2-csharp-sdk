using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the account-level VPC Encryption Control configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudOperationsApi>))]
public sealed class StateAmazonElasticComputeCloudOperationsApi : OpenStringEnum<StateAmazonElasticComputeCloudOperationsApi>
{
    private StateAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudOperationsApi DefaultState = new("default-state");

    public static readonly StateAmazonElasticComputeCloudOperationsApi TransitionsInProgress = new(
        "transitions-in-progress");

    public static readonly StateAmazonElasticComputeCloudOperationsApi TransitionsPartiallySuccessful = new(
        "transitions-partially-successful");

    public static readonly StateAmazonElasticComputeCloudOperationsApi TransitionsSuccessful = new(
        "transitions-successful");

    public static readonly StateAmazonElasticComputeCloudOperationsApi TransitionsFailed = new("transitions-failed");

    public TResult Match<TResult>(Func<TResult> onDefaultState,
        Func<TResult> onTransitionsInProgress,
        Func<TResult> onTransitionsPartiallySuccessful,
        Func<TResult> onTransitionsSuccessful,
        Func<TResult> onTransitionsFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DefaultState => onDefaultState(),
            _ when this == TransitionsInProgress => onTransitionsInProgress(),
            _ when this == TransitionsPartiallySuccessful => onTransitionsPartiallySuccessful(),
            _ when this == TransitionsSuccessful => onTransitionsSuccessful(),
            _ when this == TransitionsFailed => onTransitionsFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefaultState,
        Action onTransitionsInProgress,
        Action onTransitionsPartiallySuccessful,
        Action onTransitionsSuccessful,
        Action onTransitionsFailed,
        Action<string> otherwise)
    {
        if (this == DefaultState) onDefaultState();
        else if (this == TransitionsInProgress) onTransitionsInProgress();
        else if (this == TransitionsPartiallySuccessful) onTransitionsPartiallySuccessful();
        else if (this == TransitionsSuccessful) onTransitionsSuccessful();
        else if (this == TransitionsFailed) onTransitionsFailed();
        else otherwise(Value);
    }
}
