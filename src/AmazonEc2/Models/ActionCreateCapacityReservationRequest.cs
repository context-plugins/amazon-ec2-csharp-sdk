using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionCreateCapacityReservationRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateCapacityReservation";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the request. For more information, see Ensure Idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The instance type for which to reserve capacity. You can request future-dated Capacity Reservations for instance types in the C, M, R, I, T, and G instance families only. For more information, see Instance types in the Amazon EC2 User Guide.
    /// </summary>
    [JsonPropertyName("InstanceType")]
    public required string InstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of operating system for which to reserve capacity.
    /// </summary>
    [JsonPropertyName("InstancePlatform")]
    public required InstancePlatformVariantFjzewc InstancePlatform
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Availability Zone in which to create the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The ID of the Availability Zone in which to create the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// Indicates the tenancy of the Capacity Reservation. A Capacity Reservation can have one of the following tenancy settings: default - The Capacity Reservation is created on hardware that is shared with other Amazon Web Services accounts. dedicated - The Capacity Reservation is created on single-tenant hardware that is dedicated to a single Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tenancy")]
    public Tenancy? Tenancy { get; init; }

    /// <summary>
    /// The number of instances for which to reserve capacity. You can request future-dated Capacity Reservations for an instance count with a minimum of 32 vCPUs. For example, if you request a future-dated Capacity Reservation for m5.xlarge instances, you must request at least 8 instances (8 * m5.xlarge = 32 vCPUs). Valid range: 1 - 1000
    /// </summary>
    [JsonPropertyName("InstanceCount")]
    public required int InstanceCount { get; init; }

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
    /// The date and time at which the Capacity Reservation expires. When a Capacity Reservation expires, the reserved capacity is released and you can no longer launch instances into it. The Capacity Reservation's state changes to expired when it reaches its end date and time. You must provide an EndDate value if EndDateType is limited. Omit EndDate if EndDateType is unlimited. If the EndDateType is limited, the Capacity Reservation is cancelled within an hour from the specified time. For example, if you specify 5/31/2019, 13:30:55, the Capacity Reservation is guaranteed to end between 13:30:55 and 1
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// Indicates the way in which the Capacity Reservation ends. A Capacity Reservation can have one of the following end types: unlimited - The Capacity Reservation remains active until you explicitly cancel it. Do not provide an EndDate if the EndDateType is unlimited. limited - The Capacity Reservation expires automatically at a specified date and time. You must provide an EndDate value if the EndDateType value is limited.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateType")]
    public EndDateTypeVariantWkasrq? EndDateType { get; init; }

    /// <summary>
    /// Indicates the type of instance launches that the Capacity Reservation accepts. The options include: open - The Capacity Reservation automatically matches all instances that have matching attributes (instance type, platform, and Availability Zone). Instances that have matching attributes run in the Capacity Reservation automatically without specifying any additional parameters. targeted - The Capacity Reservation only accepts instances that have matching attributes (instance type, platform, and Availability Zone), and explicitly target the Capacity Reservation. This ensures that only permitted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceMatchCriteria")]
    public InstanceMatchCriteriaVariantAjwblb? InstanceMatchCriteria { get; init; }

    /// <summary>
    /// The tags to apply to the Capacity Reservation during launch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// Not supported for future-dated Capacity Reservations. The Amazon Resource Name (ARN) of the Outpost on which to create the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// Not supported for future-dated Capacity Reservations. The Amazon Resource Name (ARN) of the cluster placement group in which to create the Capacity Reservation. For more information, see Capacity Reservations for cluster placement groups in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlacementGroupArn")]
    public string? PlacementGroupArn { get; init; }

    /// <summary>
    /// Required for future-dated Capacity Reservations only. To create a Capacity Reservation for immediate use, omit this parameter. The date and time at which the future-dated Capacity Reservation should become available for use, in the ISO8601 format in the UTC time zone (YYYY-MM-DDThh:mm:ss.sssZ). You can request a future-dated Capacity Reservation between 5 and 120 days in advance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// Required for future-dated Capacity Reservations only. To create a Capacity Reservation for immediate use, omit this parameter. Specify a commitment duration, in seconds, for the future-dated Capacity Reservation. The commitment duration is a minimum duration for which you commit to having the future-dated Capacity Reservation in the active state in your account after it has been delivered. For more information, see Commitment duration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CommitmentDuration")]
    public int? CommitmentDuration { get; init; }

    /// <summary>
    /// Required for future-dated Capacity Reservations only. To create a Capacity Reservation for immediate use, omit this parameter. Indicates that the requested capacity will be delivered in addition to any running instances or reserved capacity that you have in your account at the requested date and time. The only supported value is incremental.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliveryPreference")]
    public DeliveryPreferenceVariantApisep? DeliveryPreference { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateCapacityReservationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ClientToken.ValueEquals(other.ClientToken)
            && InstanceType.ValueEquals(other.InstanceType)
            && InstancePlatform.ValueEquals(other.InstancePlatform)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && Tenancy.ValueEquals(other.Tenancy)
            && InstanceCount.ValueEquals(other.InstanceCount)
            && EbsOptimized.ValueEquals(other.EbsOptimized)
            && EphemeralStorage.ValueEquals(other.EphemeralStorage)
            && EndDate.ValueEquals(other.EndDate)
            && EndDateType.ValueEquals(other.EndDateType)
            && InstanceMatchCriteria.ValueEquals(other.InstanceMatchCriteria)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && DryRun.ValueEquals(other.DryRun)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && PlacementGroupArn.ValueEquals(other.PlacementGroupArn)
            && StartDate.ValueEquals(other.StartDate)
            && CommitmentDuration.ValueEquals(other.CommitmentDuration)
            && DeliveryPreference.ValueEquals(other.DeliveryPreference)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(ClientToken);
        hash.AddValue(InstanceType);
        hash.AddValue(InstancePlatform);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(Tenancy);
        hash.AddValue(InstanceCount);
        hash.AddValue(EbsOptimized);
        hash.AddValue(EphemeralStorage);
        hash.AddValue(EndDate);
        hash.AddValue(EndDateType);
        hash.AddValue(InstanceMatchCriteria);
        hash.AddValue(TagSpecifications);
        hash.AddValue(DryRun);
        hash.AddValue(OutpostArn);
        hash.AddValue(PlacementGroupArn);
        hash.AddValue(StartDate);
        hash.AddValue(CommitmentDuration);
        hash.AddValue(DeliveryPreference);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
