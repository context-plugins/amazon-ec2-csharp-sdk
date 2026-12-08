using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record GetCapacityReservationUsageResult
{
    /// <summary>
    /// The token to use to retrieve the next page of results. This value is null when there are no more results to return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The ID of the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationId")]
    public string? CapacityReservationId { get; init; }

    /// <summary>
    /// The type of instance for which the Capacity Reservation reserves capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// The number of instances for which the Capacity Reservation reserves capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalInstanceCount")]
    public int? TotalInstanceCount { get; init; }

    /// <summary>
    /// The remaining capacity. Indicates the number of instances that can be launched in the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailableInstanceCount")]
    public int? AvailableInstanceCount { get; init; }

    /// <summary>
    /// The current state of the Capacity Reservation. A Capacity Reservation can be in one of the following states: active - The capacity is available for use. expired - The Capacity Reservation expired automatically at the date and time specified in your reservation request. The reserved capacity is no longer available for your use. cancelled - The Capacity Reservation was canceled. The reserved capacity is no longer available for your use. pending - The Capacity Reservation request was successful but the capacity provisioning is still pending. failed - The Capacity Reservation request has failed. A
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateActive? State { get; init; }

    /// <summary>
    /// Information about the Capacity Reservation usage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceUsages")]
    public IReadOnlyList<InstanceUsage>? InstanceUsages { get; init; }

    /// <summary>
    /// Indicates whether the Capacity Reservation is interruptible, meaning instances may be terminated when the owner reclaims capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Interruptible")]
    public bool? Interruptible { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterruptibleCapacityAllocation")]
    public InterruptibleCapacityAllocationAmazonElasticComputeCloudOperationsApi? InterruptibleCapacityAllocation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterruptionInfo")]
    public InterruptionInfo? InterruptionInfo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCapacityReservationUsageResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && CapacityReservationId.ValueEquals(other.CapacityReservationId)
            && InstanceType.ValueEquals(other.InstanceType)
            && TotalInstanceCount.ValueEquals(other.TotalInstanceCount)
            && AvailableInstanceCount.ValueEquals(other.AvailableInstanceCount)
            && State.ValueEquals(other.State)
            && InstanceUsages.ValueEquals(other.InstanceUsages)
            && Interruptible.ValueEquals(other.Interruptible)
            && InterruptibleCapacityAllocation.ValueEquals(other.InterruptibleCapacityAllocation)
            && InterruptionInfo.ValueEquals(other.InterruptionInfo)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(CapacityReservationId);
        hash.AddValue(InstanceType);
        hash.AddValue(TotalInstanceCount);
        hash.AddValue(AvailableInstanceCount);
        hash.AddValue(State);
        hash.AddValue(InstanceUsages);
        hash.AddValue(Interruptible);
        hash.AddValue(InterruptibleCapacityAllocation);
        hash.AddValue(InterruptionInfo);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
