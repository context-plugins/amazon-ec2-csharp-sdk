using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The error code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonElasticComputeCloudFleetApi>))]
public sealed class CodeAmazonElasticComputeCloudFleetApi : OpenStringEnum<CodeAmazonElasticComputeCloudFleetApi>
{
    private CodeAmazonElasticComputeCloudFleetApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonElasticComputeCloudFleetApi FleetIdDoesNotExist = new("fleetIdDoesNotExist");

    public static readonly CodeAmazonElasticComputeCloudFleetApi FleetIdMalformed = new("fleetIdMalformed");

    public static readonly CodeAmazonElasticComputeCloudFleetApi FleetNotInDeletableState = new(
        "fleetNotInDeletableState");

    public static readonly CodeAmazonElasticComputeCloudFleetApi UnexpectedError = new("unexpectedError");

    public TResult Match<TResult>(Func<TResult> onFleetIdDoesNotExist,
        Func<TResult> onFleetIdMalformed,
        Func<TResult> onFleetNotInDeletableState,
        Func<TResult> onUnexpectedError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FleetIdDoesNotExist => onFleetIdDoesNotExist(),
            _ when this == FleetIdMalformed => onFleetIdMalformed(),
            _ when this == FleetNotInDeletableState => onFleetNotInDeletableState(),
            _ when this == UnexpectedError => onUnexpectedError(),
            _ => otherwise(Value)
        };

    public void Match(Action onFleetIdDoesNotExist,
        Action onFleetIdMalformed,
        Action onFleetNotInDeletableState,
        Action onUnexpectedError,
        Action<string> otherwise)
    {
        if (this == FleetIdDoesNotExist) onFleetIdDoesNotExist();
        else if (this == FleetIdMalformed) onFleetIdMalformed();
        else if (this == FleetNotInDeletableState) onFleetNotInDeletableState();
        else if (this == UnexpectedError) onUnexpectedError();
        else otherwise(Value);
    }
}
