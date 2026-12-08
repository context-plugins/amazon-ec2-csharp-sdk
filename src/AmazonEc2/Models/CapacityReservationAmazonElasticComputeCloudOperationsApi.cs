using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CapacityReservationAmazonElasticComputeCloudOperationsApi
{
    /// <summary>
    /// The ID of the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationId")]
    public string? CapacityReservationId { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationArn")]
    public string? CapacityReservationArn { get; init; }

    /// <summary>
    /// The ID of the Availability Zone in which the capacity is reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The type of instance for which the Capacity Reservation reserves capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// The type of operating system for which the Capacity Reservation reserves capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstancePlatform")]
    public InstancePlatform? InstancePlatform { get; init; }

    /// <summary>
    /// The Availability Zone in which the capacity is reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// Indicates the tenancy of the Capacity Reservation. A Capacity Reservation can have one of the following tenancy settings: default - The Capacity Reservation is created on hardware that is shared with other Amazon Web Services accounts. dedicated - The Capacity Reservation is created on single-tenant hardware that is dedicated to a single Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tenancy")]
    public TenancyCapacityReservation? Tenancy { get; init; }

    /// <summary>
    /// The total number of instances for which the Capacity Reservation reserves capacity.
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
    /// Indicates whether the Capacity Reservation supports EBS-optimized instances. This optimization provides dedicated throughput to Amazon EBS and an optimized configuration stack to provide optimal I/O performance. This optimization isn't available with all instance types. Additional usage charges apply when using an EBS- optimized instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimized")]
    public bool? EbsOptimized { get; init; }

    /// <summary>
    /// Deprecated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EphemeralStorage")]
    public bool? EphemeralStorage { get; init; }

    /// <summary>
    /// The current state of the Capacity Reservation. A Capacity Reservation can be in one of the following states: active - The capacity is available for use. expired - The Capacity Reservation expired automatically at the date and time specified in your reservation request. The reserved capacity is no longer available for your use. cancelled - The Capacity Reservation was canceled. The reserved capacity is no longer available for your use. pending - The Capacity Reservation request was successful but the capacity provisioning is still pending. failed - The Capacity Reservation request has failed. A
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateActive? State { get; init; }

    /// <summary>
    /// The date and time the Capacity Reservation was started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// The date and time the Capacity Reservation expires. When a Capacity Reservation expires, the reserved capacity is released and you can no longer launch instances into it. The Capacity Reservation's state changes to expired when it reaches its end date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// Indicates the way in which the Capacity Reservation ends. A Capacity Reservation can have one of the following end types: unlimited - The Capacity Reservation remains active until you explicitly cancel it. limited - The Capacity Reservation expires automatically at a specified date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateType")]
    public EndDateType? EndDateType { get; init; }

    /// <summary>
    /// Indicates the type of instance launches that the Capacity Reservation accepts. The options include: open - The Capacity Reservation accepts all instances that have matching attributes (instance type, platform, and Availability Zone). Instances that have matching attributes launch into the Capacity Reservation automatically without specifying any additional parameters. targeted - The Capacity Reservation only accepts instances that have matching attributes (instance type, platform, and Availability Zone), and explicitly target the Capacity Reservation. This ensures that only permitted instances
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceMatchCriteria")]
    public InstanceMatchCriteria? InstanceMatchCriteria { get; init; }

    /// <summary>
    /// The date and time the Capacity Reservation was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// Any tags assigned to the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Outpost on which the Capacity Reservation was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// The ID of the Capacity Reservation Fleet to which the Capacity Reservation belongs. Only valid for Capacity Reservations that were created by a Capacity Reservation Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationFleetId")]
    public string? CapacityReservationFleetId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster placement group in which the Capacity Reservation was created. For more information, see Capacity Reservations for cluster placement groups in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlacementGroupArn")]
    public string? PlacementGroupArn { get; init; }

    /// <summary>
    /// Information about instance capacity usage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityAllocations")]
    public IReadOnlyList<CapacityAllocation>? CapacityAllocations { get; init; }

    /// <summary>
    /// The type of Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationType")]
    public ReservationTypeCapacityReservation? ReservationType { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account to which billing of the unused capacity of the Capacity Reservation is assigned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnusedReservationBillingOwnerId")]
    public string? UnusedReservationBillingOwnerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CommitmentInfo")]
    public CapacityReservationCommitmentInfo? CommitmentInfo { get; init; }

    /// <summary>
    /// The delivery method for a future-dated Capacity Reservation. incremental indicates that the requested capacity is delivered in addition to any running instances and reserved capacity that you have in your account at the requested date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliveryPreference")]
    public DeliveryPreference? DeliveryPreference { get; init; }

    /// <summary>
    /// The ID of the Capacity Block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlockId")]
    public string? CapacityBlockId { get; init; }

    /// <summary>
    /// Indicates whether this Capacity Reservation is interruptible, meaning instances may be terminated when the owner reclaims capacity.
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

    /// <summary>
    /// The status of the most recent modification to the Capacity Reservation. A Capacity Reservation can have one of the following adjustment statuses: requested - The modification was requested and is being processed. applied - The modification was applied to the Capacity Reservation. rejected - The modification was not applied and the Capacity Reservation keeps its existing configuration. This field is not returned if the Capacity Reservation has never been modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdjustmentStatus")]
    public AdjustmentStatus? AdjustmentStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdjustmentDetails")]
    public CapacityReservationAdjustmentDetails? AdjustmentDetails { get; init; }

    /// <summary>
    /// The start date that you originally requested for the Capacity Reservation, in the ISO8601 format in the UTC time zone (YYYY-MM-DDThh:mm:ss.sssZ). This value doesn't change when you push out the start date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OriginalStartDate")]
    public DateTimeOffset? OriginalStartDate { get; init; }

    /// <summary>
    /// The zero-size preference configured for the interruptible Capacity Reservation. A value of retain keeps the interruptible Capacity Reservation active at zero capacity when you reduce its allocation to zero. A value of default cancels the interruptible Capacity Reservation when you reduce its allocation to zero.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZeroSizePreference")]
    public ZeroSizePreferenceCapacityReservation? ZeroSizePreference { get; init; }

    /// <summary>
    /// Only supported for UltraServers. Indicates whether you can launch instances into the Capacity Reservation. A Capacity Reservation can have the following launch statuses: launchable - You can launch instances into the Capacity Reservation. unlaunchable - You can't launch instances into the Capacity Reservation. For example, the Capacity Reservation is not active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchStatus")]
    public LaunchStatus? LaunchStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CapacityReservationAmazonElasticComputeCloudOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapacityReservationId.ValueEquals(other.CapacityReservationId)
            && OwnerId.ValueEquals(other.OwnerId)
            && CapacityReservationArn.ValueEquals(other.CapacityReservationArn)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && InstanceType.ValueEquals(other.InstanceType)
            && InstancePlatform.ValueEquals(other.InstancePlatform)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && Tenancy.ValueEquals(other.Tenancy)
            && TotalInstanceCount.ValueEquals(other.TotalInstanceCount)
            && AvailableInstanceCount.ValueEquals(other.AvailableInstanceCount)
            && EbsOptimized.ValueEquals(other.EbsOptimized)
            && EphemeralStorage.ValueEquals(other.EphemeralStorage)
            && State.ValueEquals(other.State)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && EndDateType.ValueEquals(other.EndDateType)
            && InstanceMatchCriteria.ValueEquals(other.InstanceMatchCriteria)
            && CreateDate.ValueEquals(other.CreateDate)
            && Tags.ValueEquals(other.Tags)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && CapacityReservationFleetId.ValueEquals(other.CapacityReservationFleetId)
            && PlacementGroupArn.ValueEquals(other.PlacementGroupArn)
            && CapacityAllocations.ValueEquals(other.CapacityAllocations)
            && ReservationType.ValueEquals(other.ReservationType)
            && UnusedReservationBillingOwnerId.ValueEquals(other.UnusedReservationBillingOwnerId)
            && CommitmentInfo.ValueEquals(other.CommitmentInfo)
            && DeliveryPreference.ValueEquals(other.DeliveryPreference)
            && CapacityBlockId.ValueEquals(other.CapacityBlockId)
            && Interruptible.ValueEquals(other.Interruptible)
            && InterruptibleCapacityAllocation.ValueEquals(other.InterruptibleCapacityAllocation)
            && InterruptionInfo.ValueEquals(other.InterruptionInfo)
            && AdjustmentStatus.ValueEquals(other.AdjustmentStatus)
            && AdjustmentDetails.ValueEquals(other.AdjustmentDetails)
            && OriginalStartDate.ValueEquals(other.OriginalStartDate)
            && ZeroSizePreference.ValueEquals(other.ZeroSizePreference)
            && LaunchStatus.ValueEquals(other.LaunchStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapacityReservationId);
        hash.AddValue(OwnerId);
        hash.AddValue(CapacityReservationArn);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(InstanceType);
        hash.AddValue(InstancePlatform);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(Tenancy);
        hash.AddValue(TotalInstanceCount);
        hash.AddValue(AvailableInstanceCount);
        hash.AddValue(EbsOptimized);
        hash.AddValue(EphemeralStorage);
        hash.AddValue(State);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(EndDateType);
        hash.AddValue(InstanceMatchCriteria);
        hash.AddValue(CreateDate);
        hash.AddValue(Tags);
        hash.AddValue(OutpostArn);
        hash.AddValue(CapacityReservationFleetId);
        hash.AddValue(PlacementGroupArn);
        hash.AddValue(CapacityAllocations);
        hash.AddValue(ReservationType);
        hash.AddValue(UnusedReservationBillingOwnerId);
        hash.AddValue(CommitmentInfo);
        hash.AddValue(DeliveryPreference);
        hash.AddValue(CapacityBlockId);
        hash.AddValue(Interruptible);
        hash.AddValue(InterruptibleCapacityAllocation);
        hash.AddValue(InterruptionInfo);
        hash.AddValue(AdjustmentStatus);
        hash.AddValue(AdjustmentDetails);
        hash.AddValue(OriginalStartDate);
        hash.AddValue(ZeroSizePreference);
        hash.AddValue(LaunchStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
