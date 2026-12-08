using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The error code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeUnsuccessfulInstanceCreditSpecificationItemError>))]
public sealed class CodeUnsuccessfulInstanceCreditSpecificationItemError : OpenStringEnum<CodeUnsuccessfulInstanceCreditSpecificationItemError>
{
    private CodeUnsuccessfulInstanceCreditSpecificationItemError(string value) : base(value)
    {
    }

    public static readonly CodeUnsuccessfulInstanceCreditSpecificationItemError InvalidInstanceIdMalformed = new(
        "InvalidInstanceID.Malformed");

    public static readonly CodeUnsuccessfulInstanceCreditSpecificationItemError InvalidInstanceIdNotFound = new(
        "InvalidInstanceID.NotFound");

    public static readonly CodeUnsuccessfulInstanceCreditSpecificationItemError IncorrectInstanceState = new(
        "IncorrectInstanceState");

    public static readonly CodeUnsuccessfulInstanceCreditSpecificationItemError InstanceCreditSpecificationNotSupported = new(
        "InstanceCreditSpecification.NotSupported");

    public TResult Match<TResult>(Func<TResult> onInvalidInstanceIdMalformed,
        Func<TResult> onInvalidInstanceIdNotFound,
        Func<TResult> onIncorrectInstanceState,
        Func<TResult> onInstanceCreditSpecificationNotSupported,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidInstanceIdMalformed => onInvalidInstanceIdMalformed(),
            _ when this == InvalidInstanceIdNotFound => onInvalidInstanceIdNotFound(),
            _ when this == IncorrectInstanceState => onIncorrectInstanceState(),
            _ when this == InstanceCreditSpecificationNotSupported => onInstanceCreditSpecificationNotSupported(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidInstanceIdMalformed,
        Action onInvalidInstanceIdNotFound,
        Action onIncorrectInstanceState,
        Action onInstanceCreditSpecificationNotSupported,
        Action<string> otherwise)
    {
        if (this == InvalidInstanceIdMalformed) onInvalidInstanceIdMalformed();
        else if (this == InvalidInstanceIdNotFound) onInvalidInstanceIdNotFound();
        else if (this == IncorrectInstanceState) onIncorrectInstanceState();
        else if (this == InstanceCreditSpecificationNotSupported) onInstanceCreditSpecificationNotSupported();
        else otherwise(Value);
    }
}
