using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The error code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonElasticComputeCloudSpotFleetRequestApi>))]
public sealed class CodeAmazonElasticComputeCloudSpotFleetRequestApi : OpenStringEnum<CodeAmazonElasticComputeCloudSpotFleetRequestApi>
{
    private CodeAmazonElasticComputeCloudSpotFleetRequestApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonElasticComputeCloudSpotFleetRequestApi FleetRequestIdDoesNotExist = new(
        "fleetRequestIdDoesNotExist");

    public static readonly CodeAmazonElasticComputeCloudSpotFleetRequestApi FleetRequestIdMalformed = new(
        "fleetRequestIdMalformed");

    public static readonly CodeAmazonElasticComputeCloudSpotFleetRequestApi FleetRequestNotInCancellableState = new(
        "fleetRequestNotInCancellableState");

    public static readonly CodeAmazonElasticComputeCloudSpotFleetRequestApi UnexpectedError = new("unexpectedError");

    public TResult Match<TResult>(Func<TResult> onFleetRequestIdDoesNotExist,
        Func<TResult> onFleetRequestIdMalformed,
        Func<TResult> onFleetRequestNotInCancellableState,
        Func<TResult> onUnexpectedError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FleetRequestIdDoesNotExist => onFleetRequestIdDoesNotExist(),
            _ when this == FleetRequestIdMalformed => onFleetRequestIdMalformed(),
            _ when this == FleetRequestNotInCancellableState => onFleetRequestNotInCancellableState(),
            _ when this == UnexpectedError => onUnexpectedError(),
            _ => otherwise(Value)
        };

    public void Match(Action onFleetRequestIdDoesNotExist,
        Action onFleetRequestIdMalformed,
        Action onFleetRequestNotInCancellableState,
        Action onUnexpectedError,
        Action<string> otherwise)
    {
        if (this == FleetRequestIdDoesNotExist) onFleetRequestIdDoesNotExist();
        else if (this == FleetRequestIdMalformed) onFleetRequestIdMalformed();
        else if (this == FleetRequestNotInCancellableState) onFleetRequestNotInCancellableState();
        else if (this == UnexpectedError) onUnexpectedError();
        else otherwise(Value);
    }
}
