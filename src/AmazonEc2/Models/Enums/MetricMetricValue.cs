using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The name of the metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MetricMetricValue>))]
public sealed class MetricMetricValue : OpenStringEnum<MetricMetricValue>
{
    private MetricMetricValue(string value) : base(value)
    {
    }

    public static readonly MetricMetricValue ReservationTotalCapacityHrsVcpu = new(
        "reservation-total-capacity-hrs-vcpu");

    public static readonly MetricMetricValue ReservationTotalCapacityHrsInst = new(
        "reservation-total-capacity-hrs-inst");

    public static readonly MetricMetricValue ReservationMaxSizeVcpu = new("reservation-max-size-vcpu");

    public static readonly MetricMetricValue ReservationMaxSizeInst = new("reservation-max-size-inst");

    public static readonly MetricMetricValue ReservationMinSizeVcpu = new("reservation-min-size-vcpu");

    public static readonly MetricMetricValue ReservationMinSizeInst = new("reservation-min-size-inst");

    public static readonly MetricMetricValue ReservationUnusedTotalCapacityHrsVcpu = new(
        "reservation-unused-total-capacity-hrs-vcpu");

    public static readonly MetricMetricValue ReservationUnusedTotalCapacityHrsInst = new(
        "reservation-unused-total-capacity-hrs-inst");

    public static readonly MetricMetricValue ReservationUnusedTotalEstimatedCost = new(
        "reservation-unused-total-estimated-cost");

    public static readonly MetricMetricValue ReservationMaxUnusedSizeVcpu = new("reservation-max-unused-size-vcpu");

    public static readonly MetricMetricValue ReservationMaxUnusedSizeInst = new("reservation-max-unused-size-inst");

    public static readonly MetricMetricValue ReservationMinUnusedSizeVcpu = new("reservation-min-unused-size-vcpu");

    public static readonly MetricMetricValue ReservationMinUnusedSizeInst = new("reservation-min-unused-size-inst");

    public static readonly MetricMetricValue ReservationMaxUtilization = new("reservation-max-utilization");

    public static readonly MetricMetricValue ReservationMinUtilization = new("reservation-min-utilization");

    public static readonly MetricMetricValue ReservationAvgUtilizationVcpu = new("reservation-avg-utilization-vcpu");

    public static readonly MetricMetricValue ReservationAvgUtilizationInst = new("reservation-avg-utilization-inst");

    public static readonly MetricMetricValue ReservationTotalCount = new("reservation-total-count");

    public static readonly MetricMetricValue ReservationTotalEstimatedCost = new("reservation-total-estimated-cost");

    public static readonly MetricMetricValue ReservationAvgFutureSizeVcpu = new("reservation-avg-future-size-vcpu");

    public static readonly MetricMetricValue ReservationAvgFutureSizeInst = new("reservation-avg-future-size-inst");

    public static readonly MetricMetricValue ReservationMinFutureSizeVcpu = new("reservation-min-future-size-vcpu");

    public static readonly MetricMetricValue ReservationMinFutureSizeInst = new("reservation-min-future-size-inst");

    public static readonly MetricMetricValue ReservationMaxFutureSizeVcpu = new("reservation-max-future-size-vcpu");

    public static readonly MetricMetricValue ReservationMaxFutureSizeInst = new("reservation-max-future-size-inst");

    public static readonly MetricMetricValue ReservationAvgCommittedSizeVcpu = new(
        "reservation-avg-committed-size-vcpu");

    public static readonly MetricMetricValue ReservationAvgCommittedSizeInst = new(
        "reservation-avg-committed-size-inst");

    public static readonly MetricMetricValue ReservationMaxCommittedSizeVcpu = new(
        "reservation-max-committed-size-vcpu");

    public static readonly MetricMetricValue ReservationMaxCommittedSizeInst = new(
        "reservation-max-committed-size-inst");

    public static readonly MetricMetricValue ReservationMinCommittedSizeVcpu = new(
        "reservation-min-committed-size-vcpu");

    public static readonly MetricMetricValue ReservationMinCommittedSizeInst = new(
        "reservation-min-committed-size-inst");

    public static readonly MetricMetricValue ReservedTotalUsageHrsVcpu = new("reserved-total-usage-hrs-vcpu");

    public static readonly MetricMetricValue ReservedTotalUsageHrsInst = new("reserved-total-usage-hrs-inst");

    public static readonly MetricMetricValue ReservedTotalEstimatedCost = new("reserved-total-estimated-cost");

    public static readonly MetricMetricValue UnreservedTotalUsageHrsVcpu = new("unreserved-total-usage-hrs-vcpu");

    public static readonly MetricMetricValue UnreservedTotalUsageHrsInst = new("unreserved-total-usage-hrs-inst");

    public static readonly MetricMetricValue UnreservedTotalEstimatedCost = new("unreserved-total-estimated-cost");

    public static readonly MetricMetricValue SpotTotalUsageHrsVcpu = new("spot-total-usage-hrs-vcpu");

    public static readonly MetricMetricValue SpotTotalUsageHrsInst = new("spot-total-usage-hrs-inst");

    public static readonly MetricMetricValue SpotTotalEstimatedCost = new("spot-total-estimated-cost");

    public static readonly MetricMetricValue SpotAvgRunTimeBeforeInterruptionInst = new(
        "spot-avg-run-time-before-interruption-inst");

    public static readonly MetricMetricValue SpotMaxRunTimeBeforeInterruptionInst = new(
        "spot-max-run-time-before-interruption-inst");

    public static readonly MetricMetricValue SpotMinRunTimeBeforeInterruptionInst = new(
        "spot-min-run-time-before-interruption-inst");

    public static readonly MetricMetricValue SpotTotalInterruptionsInst = new("spot-total-interruptions-inst");

    public static readonly MetricMetricValue SpotTotalInterruptionsVcpu = new("spot-total-interruptions-vcpu");

    public static readonly MetricMetricValue SpotTotalCountInst = new("spot-total-count-inst");

    public static readonly MetricMetricValue SpotTotalCountVcpu = new("spot-total-count-vcpu");

    public static readonly MetricMetricValue SpotInterruptionRateInst = new("spot-interruption-rate-inst");

    public static readonly MetricMetricValue SpotInterruptionRateVcpu = new("spot-interruption-rate-vcpu");

    public static readonly MetricMetricValue CapacityTotalRequestedVcpu = new("capacity-total-requested-vcpu");

    public static readonly MetricMetricValue CapacityTotalFulfilledVcpu = new("capacity-total-fulfilled-vcpu");

    public static readonly MetricMetricValue SpotCapacityTotalRequestedVcpu = new("spot-capacity-total-requested-vcpu");

    public static readonly MetricMetricValue SpotCapacityTotalFulfilledVcpu = new("spot-capacity-total-fulfilled-vcpu");

    public static readonly MetricMetricValue CapacityRequestFulfillmentRate = new("capacity-request-fulfillment-rate");

    public static readonly MetricMetricValue AvgInstAzCountPerRequestedVcpu = new(
        "avg-inst-az-count-per-requested-vcpu");

    public static readonly MetricMetricValue InstAzFulfillmentRate = new("inst-az-fulfillment-rate");

    public static readonly MetricMetricValue SpotCapacityRequestFulfillmentRate = new(
        "spot-capacity-request-fulfillment-rate");

    public static readonly MetricMetricValue SpotAvgInstAzCountPerRequestedVcpu = new(
        "spot-avg-inst-az-count-per-requested-vcpu");

    public static readonly MetricMetricValue SpotInstAzFulfillmentRate = new("spot-inst-az-fulfillment-rate");

    public TResult Match<TResult>(Func<TResult> onReservationTotalCapacityHrsVcpu,
        Func<TResult> onReservationTotalCapacityHrsInst,
        Func<TResult> onReservationMaxSizeVcpu,
        Func<TResult> onReservationMaxSizeInst,
        Func<TResult> onReservationMinSizeVcpu,
        Func<TResult> onReservationMinSizeInst,
        Func<TResult> onReservationUnusedTotalCapacityHrsVcpu,
        Func<TResult> onReservationUnusedTotalCapacityHrsInst,
        Func<TResult> onReservationUnusedTotalEstimatedCost,
        Func<TResult> onReservationMaxUnusedSizeVcpu,
        Func<TResult> onReservationMaxUnusedSizeInst,
        Func<TResult> onReservationMinUnusedSizeVcpu,
        Func<TResult> onReservationMinUnusedSizeInst,
        Func<TResult> onReservationMaxUtilization,
        Func<TResult> onReservationMinUtilization,
        Func<TResult> onReservationAvgUtilizationVcpu,
        Func<TResult> onReservationAvgUtilizationInst,
        Func<TResult> onReservationTotalCount,
        Func<TResult> onReservationTotalEstimatedCost,
        Func<TResult> onReservationAvgFutureSizeVcpu,
        Func<TResult> onReservationAvgFutureSizeInst,
        Func<TResult> onReservationMinFutureSizeVcpu,
        Func<TResult> onReservationMinFutureSizeInst,
        Func<TResult> onReservationMaxFutureSizeVcpu,
        Func<TResult> onReservationMaxFutureSizeInst,
        Func<TResult> onReservationAvgCommittedSizeVcpu,
        Func<TResult> onReservationAvgCommittedSizeInst,
        Func<TResult> onReservationMaxCommittedSizeVcpu,
        Func<TResult> onReservationMaxCommittedSizeInst,
        Func<TResult> onReservationMinCommittedSizeVcpu,
        Func<TResult> onReservationMinCommittedSizeInst,
        Func<TResult> onReservedTotalUsageHrsVcpu,
        Func<TResult> onReservedTotalUsageHrsInst,
        Func<TResult> onReservedTotalEstimatedCost,
        Func<TResult> onUnreservedTotalUsageHrsVcpu,
        Func<TResult> onUnreservedTotalUsageHrsInst,
        Func<TResult> onUnreservedTotalEstimatedCost,
        Func<TResult> onSpotTotalUsageHrsVcpu,
        Func<TResult> onSpotTotalUsageHrsInst,
        Func<TResult> onSpotTotalEstimatedCost,
        Func<TResult> onSpotAvgRunTimeBeforeInterruptionInst,
        Func<TResult> onSpotMaxRunTimeBeforeInterruptionInst,
        Func<TResult> onSpotMinRunTimeBeforeInterruptionInst,
        Func<TResult> onSpotTotalInterruptionsInst,
        Func<TResult> onSpotTotalInterruptionsVcpu,
        Func<TResult> onSpotTotalCountInst,
        Func<TResult> onSpotTotalCountVcpu,
        Func<TResult> onSpotInterruptionRateInst,
        Func<TResult> onSpotInterruptionRateVcpu,
        Func<TResult> onCapacityTotalRequestedVcpu,
        Func<TResult> onCapacityTotalFulfilledVcpu,
        Func<TResult> onSpotCapacityTotalRequestedVcpu,
        Func<TResult> onSpotCapacityTotalFulfilledVcpu,
        Func<TResult> onCapacityRequestFulfillmentRate,
        Func<TResult> onAvgInstAzCountPerRequestedVcpu,
        Func<TResult> onInstAzFulfillmentRate,
        Func<TResult> onSpotCapacityRequestFulfillmentRate,
        Func<TResult> onSpotAvgInstAzCountPerRequestedVcpu,
        Func<TResult> onSpotInstAzFulfillmentRate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReservationTotalCapacityHrsVcpu => onReservationTotalCapacityHrsVcpu(),
            _ when this == ReservationTotalCapacityHrsInst => onReservationTotalCapacityHrsInst(),
            _ when this == ReservationMaxSizeVcpu => onReservationMaxSizeVcpu(),
            _ when this == ReservationMaxSizeInst => onReservationMaxSizeInst(),
            _ when this == ReservationMinSizeVcpu => onReservationMinSizeVcpu(),
            _ when this == ReservationMinSizeInst => onReservationMinSizeInst(),
            _ when this == ReservationUnusedTotalCapacityHrsVcpu => onReservationUnusedTotalCapacityHrsVcpu(),
            _ when this == ReservationUnusedTotalCapacityHrsInst => onReservationUnusedTotalCapacityHrsInst(),
            _ when this == ReservationUnusedTotalEstimatedCost => onReservationUnusedTotalEstimatedCost(),
            _ when this == ReservationMaxUnusedSizeVcpu => onReservationMaxUnusedSizeVcpu(),
            _ when this == ReservationMaxUnusedSizeInst => onReservationMaxUnusedSizeInst(),
            _ when this == ReservationMinUnusedSizeVcpu => onReservationMinUnusedSizeVcpu(),
            _ when this == ReservationMinUnusedSizeInst => onReservationMinUnusedSizeInst(),
            _ when this == ReservationMaxUtilization => onReservationMaxUtilization(),
            _ when this == ReservationMinUtilization => onReservationMinUtilization(),
            _ when this == ReservationAvgUtilizationVcpu => onReservationAvgUtilizationVcpu(),
            _ when this == ReservationAvgUtilizationInst => onReservationAvgUtilizationInst(),
            _ when this == ReservationTotalCount => onReservationTotalCount(),
            _ when this == ReservationTotalEstimatedCost => onReservationTotalEstimatedCost(),
            _ when this == ReservationAvgFutureSizeVcpu => onReservationAvgFutureSizeVcpu(),
            _ when this == ReservationAvgFutureSizeInst => onReservationAvgFutureSizeInst(),
            _ when this == ReservationMinFutureSizeVcpu => onReservationMinFutureSizeVcpu(),
            _ when this == ReservationMinFutureSizeInst => onReservationMinFutureSizeInst(),
            _ when this == ReservationMaxFutureSizeVcpu => onReservationMaxFutureSizeVcpu(),
            _ when this == ReservationMaxFutureSizeInst => onReservationMaxFutureSizeInst(),
            _ when this == ReservationAvgCommittedSizeVcpu => onReservationAvgCommittedSizeVcpu(),
            _ when this == ReservationAvgCommittedSizeInst => onReservationAvgCommittedSizeInst(),
            _ when this == ReservationMaxCommittedSizeVcpu => onReservationMaxCommittedSizeVcpu(),
            _ when this == ReservationMaxCommittedSizeInst => onReservationMaxCommittedSizeInst(),
            _ when this == ReservationMinCommittedSizeVcpu => onReservationMinCommittedSizeVcpu(),
            _ when this == ReservationMinCommittedSizeInst => onReservationMinCommittedSizeInst(),
            _ when this == ReservedTotalUsageHrsVcpu => onReservedTotalUsageHrsVcpu(),
            _ when this == ReservedTotalUsageHrsInst => onReservedTotalUsageHrsInst(),
            _ when this == ReservedTotalEstimatedCost => onReservedTotalEstimatedCost(),
            _ when this == UnreservedTotalUsageHrsVcpu => onUnreservedTotalUsageHrsVcpu(),
            _ when this == UnreservedTotalUsageHrsInst => onUnreservedTotalUsageHrsInst(),
            _ when this == UnreservedTotalEstimatedCost => onUnreservedTotalEstimatedCost(),
            _ when this == SpotTotalUsageHrsVcpu => onSpotTotalUsageHrsVcpu(),
            _ when this == SpotTotalUsageHrsInst => onSpotTotalUsageHrsInst(),
            _ when this == SpotTotalEstimatedCost => onSpotTotalEstimatedCost(),
            _ when this == SpotAvgRunTimeBeforeInterruptionInst => onSpotAvgRunTimeBeforeInterruptionInst(),
            _ when this == SpotMaxRunTimeBeforeInterruptionInst => onSpotMaxRunTimeBeforeInterruptionInst(),
            _ when this == SpotMinRunTimeBeforeInterruptionInst => onSpotMinRunTimeBeforeInterruptionInst(),
            _ when this == SpotTotalInterruptionsInst => onSpotTotalInterruptionsInst(),
            _ when this == SpotTotalInterruptionsVcpu => onSpotTotalInterruptionsVcpu(),
            _ when this == SpotTotalCountInst => onSpotTotalCountInst(),
            _ when this == SpotTotalCountVcpu => onSpotTotalCountVcpu(),
            _ when this == SpotInterruptionRateInst => onSpotInterruptionRateInst(),
            _ when this == SpotInterruptionRateVcpu => onSpotInterruptionRateVcpu(),
            _ when this == CapacityTotalRequestedVcpu => onCapacityTotalRequestedVcpu(),
            _ when this == CapacityTotalFulfilledVcpu => onCapacityTotalFulfilledVcpu(),
            _ when this == SpotCapacityTotalRequestedVcpu => onSpotCapacityTotalRequestedVcpu(),
            _ when this == SpotCapacityTotalFulfilledVcpu => onSpotCapacityTotalFulfilledVcpu(),
            _ when this == CapacityRequestFulfillmentRate => onCapacityRequestFulfillmentRate(),
            _ when this == AvgInstAzCountPerRequestedVcpu => onAvgInstAzCountPerRequestedVcpu(),
            _ when this == InstAzFulfillmentRate => onInstAzFulfillmentRate(),
            _ when this == SpotCapacityRequestFulfillmentRate => onSpotCapacityRequestFulfillmentRate(),
            _ when this == SpotAvgInstAzCountPerRequestedVcpu => onSpotAvgInstAzCountPerRequestedVcpu(),
            _ when this == SpotInstAzFulfillmentRate => onSpotInstAzFulfillmentRate(),
            _ => otherwise(Value)
        };

    public void Match(Action onReservationTotalCapacityHrsVcpu,
        Action onReservationTotalCapacityHrsInst,
        Action onReservationMaxSizeVcpu,
        Action onReservationMaxSizeInst,
        Action onReservationMinSizeVcpu,
        Action onReservationMinSizeInst,
        Action onReservationUnusedTotalCapacityHrsVcpu,
        Action onReservationUnusedTotalCapacityHrsInst,
        Action onReservationUnusedTotalEstimatedCost,
        Action onReservationMaxUnusedSizeVcpu,
        Action onReservationMaxUnusedSizeInst,
        Action onReservationMinUnusedSizeVcpu,
        Action onReservationMinUnusedSizeInst,
        Action onReservationMaxUtilization,
        Action onReservationMinUtilization,
        Action onReservationAvgUtilizationVcpu,
        Action onReservationAvgUtilizationInst,
        Action onReservationTotalCount,
        Action onReservationTotalEstimatedCost,
        Action onReservationAvgFutureSizeVcpu,
        Action onReservationAvgFutureSizeInst,
        Action onReservationMinFutureSizeVcpu,
        Action onReservationMinFutureSizeInst,
        Action onReservationMaxFutureSizeVcpu,
        Action onReservationMaxFutureSizeInst,
        Action onReservationAvgCommittedSizeVcpu,
        Action onReservationAvgCommittedSizeInst,
        Action onReservationMaxCommittedSizeVcpu,
        Action onReservationMaxCommittedSizeInst,
        Action onReservationMinCommittedSizeVcpu,
        Action onReservationMinCommittedSizeInst,
        Action onReservedTotalUsageHrsVcpu,
        Action onReservedTotalUsageHrsInst,
        Action onReservedTotalEstimatedCost,
        Action onUnreservedTotalUsageHrsVcpu,
        Action onUnreservedTotalUsageHrsInst,
        Action onUnreservedTotalEstimatedCost,
        Action onSpotTotalUsageHrsVcpu,
        Action onSpotTotalUsageHrsInst,
        Action onSpotTotalEstimatedCost,
        Action onSpotAvgRunTimeBeforeInterruptionInst,
        Action onSpotMaxRunTimeBeforeInterruptionInst,
        Action onSpotMinRunTimeBeforeInterruptionInst,
        Action onSpotTotalInterruptionsInst,
        Action onSpotTotalInterruptionsVcpu,
        Action onSpotTotalCountInst,
        Action onSpotTotalCountVcpu,
        Action onSpotInterruptionRateInst,
        Action onSpotInterruptionRateVcpu,
        Action onCapacityTotalRequestedVcpu,
        Action onCapacityTotalFulfilledVcpu,
        Action onSpotCapacityTotalRequestedVcpu,
        Action onSpotCapacityTotalFulfilledVcpu,
        Action onCapacityRequestFulfillmentRate,
        Action onAvgInstAzCountPerRequestedVcpu,
        Action onInstAzFulfillmentRate,
        Action onSpotCapacityRequestFulfillmentRate,
        Action onSpotAvgInstAzCountPerRequestedVcpu,
        Action onSpotInstAzFulfillmentRate,
        Action<string> otherwise)
    {
        if (this == ReservationTotalCapacityHrsVcpu) onReservationTotalCapacityHrsVcpu();
        else if (this == ReservationTotalCapacityHrsInst) onReservationTotalCapacityHrsInst();
        else if (this == ReservationMaxSizeVcpu) onReservationMaxSizeVcpu();
        else if (this == ReservationMaxSizeInst) onReservationMaxSizeInst();
        else if (this == ReservationMinSizeVcpu) onReservationMinSizeVcpu();
        else if (this == ReservationMinSizeInst) onReservationMinSizeInst();
        else if (this == ReservationUnusedTotalCapacityHrsVcpu) onReservationUnusedTotalCapacityHrsVcpu();
        else if (this == ReservationUnusedTotalCapacityHrsInst) onReservationUnusedTotalCapacityHrsInst();
        else if (this == ReservationUnusedTotalEstimatedCost) onReservationUnusedTotalEstimatedCost();
        else if (this == ReservationMaxUnusedSizeVcpu) onReservationMaxUnusedSizeVcpu();
        else if (this == ReservationMaxUnusedSizeInst) onReservationMaxUnusedSizeInst();
        else if (this == ReservationMinUnusedSizeVcpu) onReservationMinUnusedSizeVcpu();
        else if (this == ReservationMinUnusedSizeInst) onReservationMinUnusedSizeInst();
        else if (this == ReservationMaxUtilization) onReservationMaxUtilization();
        else if (this == ReservationMinUtilization) onReservationMinUtilization();
        else if (this == ReservationAvgUtilizationVcpu) onReservationAvgUtilizationVcpu();
        else if (this == ReservationAvgUtilizationInst) onReservationAvgUtilizationInst();
        else if (this == ReservationTotalCount) onReservationTotalCount();
        else if (this == ReservationTotalEstimatedCost) onReservationTotalEstimatedCost();
        else if (this == ReservationAvgFutureSizeVcpu) onReservationAvgFutureSizeVcpu();
        else if (this == ReservationAvgFutureSizeInst) onReservationAvgFutureSizeInst();
        else if (this == ReservationMinFutureSizeVcpu) onReservationMinFutureSizeVcpu();
        else if (this == ReservationMinFutureSizeInst) onReservationMinFutureSizeInst();
        else if (this == ReservationMaxFutureSizeVcpu) onReservationMaxFutureSizeVcpu();
        else if (this == ReservationMaxFutureSizeInst) onReservationMaxFutureSizeInst();
        else if (this == ReservationAvgCommittedSizeVcpu) onReservationAvgCommittedSizeVcpu();
        else if (this == ReservationAvgCommittedSizeInst) onReservationAvgCommittedSizeInst();
        else if (this == ReservationMaxCommittedSizeVcpu) onReservationMaxCommittedSizeVcpu();
        else if (this == ReservationMaxCommittedSizeInst) onReservationMaxCommittedSizeInst();
        else if (this == ReservationMinCommittedSizeVcpu) onReservationMinCommittedSizeVcpu();
        else if (this == ReservationMinCommittedSizeInst) onReservationMinCommittedSizeInst();
        else if (this == ReservedTotalUsageHrsVcpu) onReservedTotalUsageHrsVcpu();
        else if (this == ReservedTotalUsageHrsInst) onReservedTotalUsageHrsInst();
        else if (this == ReservedTotalEstimatedCost) onReservedTotalEstimatedCost();
        else if (this == UnreservedTotalUsageHrsVcpu) onUnreservedTotalUsageHrsVcpu();
        else if (this == UnreservedTotalUsageHrsInst) onUnreservedTotalUsageHrsInst();
        else if (this == UnreservedTotalEstimatedCost) onUnreservedTotalEstimatedCost();
        else if (this == SpotTotalUsageHrsVcpu) onSpotTotalUsageHrsVcpu();
        else if (this == SpotTotalUsageHrsInst) onSpotTotalUsageHrsInst();
        else if (this == SpotTotalEstimatedCost) onSpotTotalEstimatedCost();
        else if (this == SpotAvgRunTimeBeforeInterruptionInst) onSpotAvgRunTimeBeforeInterruptionInst();
        else if (this == SpotMaxRunTimeBeforeInterruptionInst) onSpotMaxRunTimeBeforeInterruptionInst();
        else if (this == SpotMinRunTimeBeforeInterruptionInst) onSpotMinRunTimeBeforeInterruptionInst();
        else if (this == SpotTotalInterruptionsInst) onSpotTotalInterruptionsInst();
        else if (this == SpotTotalInterruptionsVcpu) onSpotTotalInterruptionsVcpu();
        else if (this == SpotTotalCountInst) onSpotTotalCountInst();
        else if (this == SpotTotalCountVcpu) onSpotTotalCountVcpu();
        else if (this == SpotInterruptionRateInst) onSpotInterruptionRateInst();
        else if (this == SpotInterruptionRateVcpu) onSpotInterruptionRateVcpu();
        else if (this == CapacityTotalRequestedVcpu) onCapacityTotalRequestedVcpu();
        else if (this == CapacityTotalFulfilledVcpu) onCapacityTotalFulfilledVcpu();
        else if (this == SpotCapacityTotalRequestedVcpu) onSpotCapacityTotalRequestedVcpu();
        else if (this == SpotCapacityTotalFulfilledVcpu) onSpotCapacityTotalFulfilledVcpu();
        else if (this == CapacityRequestFulfillmentRate) onCapacityRequestFulfillmentRate();
        else if (this == AvgInstAzCountPerRequestedVcpu) onAvgInstAzCountPerRequestedVcpu();
        else if (this == InstAzFulfillmentRate) onInstAzFulfillmentRate();
        else if (this == SpotCapacityRequestFulfillmentRate) onSpotCapacityRequestFulfillmentRate();
        else if (this == SpotAvgInstAzCountPerRequestedVcpu) onSpotAvgInstAzCountPerRequestedVcpu();
        else if (this == SpotInstAzFulfillmentRate) onSpotInstAzFulfillmentRate();
        else otherwise(Value);
    }
}
