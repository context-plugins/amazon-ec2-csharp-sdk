using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The name of the dimension to filter by.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Dimension>))]
public sealed class Dimension : OpenStringEnum<Dimension>
{
    private Dimension(string value) : base(value)
    {
    }

    public static readonly Dimension ResourceRegion = new("resource-region");

    public static readonly Dimension AvailabilityZoneId = new("availability-zone-id");

    public static readonly Dimension AccountId = new("account-id");

    public static readonly Dimension AccountName = new("account-name");

    public static readonly Dimension InstanceFamily = new("instance-family");

    public static readonly Dimension InstanceType = new("instance-type");

    public static readonly Dimension InstancePlatform = new("instance-platform");

    public static readonly Dimension ReservationArn = new("reservation-arn");

    public static readonly Dimension ReservationId = new("reservation-id");

    public static readonly Dimension ReservationType = new("reservation-type");

    public static readonly Dimension ReservationCreateTimestamp = new("reservation-create-timestamp");

    public static readonly Dimension ReservationStartTimestamp = new("reservation-start-timestamp");

    public static readonly Dimension ReservationEndTimestamp = new("reservation-end-timestamp");

    public static readonly Dimension ReservationEndDateType = new("reservation-end-date-type");

    public static readonly Dimension Tenancy = new("tenancy");

    public static readonly Dimension ReservationState = new("reservation-state");

    public static readonly Dimension ReservationInstanceMatchCriteria = new("reservation-instance-match-criteria");

    public static readonly Dimension ReservationUnusedFinancialOwner = new("reservation-unused-financial-owner");

    public TResult Match<TResult>(Func<TResult> onResourceRegion,
        Func<TResult> onAvailabilityZoneId,
        Func<TResult> onAccountId,
        Func<TResult> onAccountName,
        Func<TResult> onInstanceFamily,
        Func<TResult> onInstanceType,
        Func<TResult> onInstancePlatform,
        Func<TResult> onReservationArn,
        Func<TResult> onReservationId,
        Func<TResult> onReservationType,
        Func<TResult> onReservationCreateTimestamp,
        Func<TResult> onReservationStartTimestamp,
        Func<TResult> onReservationEndTimestamp,
        Func<TResult> onReservationEndDateType,
        Func<TResult> onTenancy,
        Func<TResult> onReservationState,
        Func<TResult> onReservationInstanceMatchCriteria,
        Func<TResult> onReservationUnusedFinancialOwner,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ResourceRegion => onResourceRegion(),
            _ when this == AvailabilityZoneId => onAvailabilityZoneId(),
            _ when this == AccountId => onAccountId(),
            _ when this == AccountName => onAccountName(),
            _ when this == InstanceFamily => onInstanceFamily(),
            _ when this == InstanceType => onInstanceType(),
            _ when this == InstancePlatform => onInstancePlatform(),
            _ when this == ReservationArn => onReservationArn(),
            _ when this == ReservationId => onReservationId(),
            _ when this == ReservationType => onReservationType(),
            _ when this == ReservationCreateTimestamp => onReservationCreateTimestamp(),
            _ when this == ReservationStartTimestamp => onReservationStartTimestamp(),
            _ when this == ReservationEndTimestamp => onReservationEndTimestamp(),
            _ when this == ReservationEndDateType => onReservationEndDateType(),
            _ when this == Tenancy => onTenancy(),
            _ when this == ReservationState => onReservationState(),
            _ when this == ReservationInstanceMatchCriteria => onReservationInstanceMatchCriteria(),
            _ when this == ReservationUnusedFinancialOwner => onReservationUnusedFinancialOwner(),
            _ => otherwise(Value)
        };

    public void Match(Action onResourceRegion,
        Action onAvailabilityZoneId,
        Action onAccountId,
        Action onAccountName,
        Action onInstanceFamily,
        Action onInstanceType,
        Action onInstancePlatform,
        Action onReservationArn,
        Action onReservationId,
        Action onReservationType,
        Action onReservationCreateTimestamp,
        Action onReservationStartTimestamp,
        Action onReservationEndTimestamp,
        Action onReservationEndDateType,
        Action onTenancy,
        Action onReservationState,
        Action onReservationInstanceMatchCriteria,
        Action onReservationUnusedFinancialOwner,
        Action<string> otherwise)
    {
        if (this == ResourceRegion) onResourceRegion();
        else if (this == AvailabilityZoneId) onAvailabilityZoneId();
        else if (this == AccountId) onAccountId();
        else if (this == AccountName) onAccountName();
        else if (this == InstanceFamily) onInstanceFamily();
        else if (this == InstanceType) onInstanceType();
        else if (this == InstancePlatform) onInstancePlatform();
        else if (this == ReservationArn) onReservationArn();
        else if (this == ReservationId) onReservationId();
        else if (this == ReservationType) onReservationType();
        else if (this == ReservationCreateTimestamp) onReservationCreateTimestamp();
        else if (this == ReservationStartTimestamp) onReservationStartTimestamp();
        else if (this == ReservationEndTimestamp) onReservationEndTimestamp();
        else if (this == ReservationEndDateType) onReservationEndDateType();
        else if (this == Tenancy) onTenancy();
        else if (this == ReservationState) onReservationState();
        else if (this == ReservationInstanceMatchCriteria) onReservationInstanceMatchCriteria();
        else if (this == ReservationUnusedFinancialOwner) onReservationUnusedFinancialOwner();
        else otherwise(Value);
    }
}
