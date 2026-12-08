using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record Host
{
    /// <summary>
    /// Whether auto-placement is on or off.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoPlacement")]
    public AutoPlacementHost? AutoPlacement { get; init; }

    /// <summary>
    /// The Availability Zone of the Dedicated Host.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailableCapacity")]
    public AvailableCapacity? AvailableCapacity { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the request. For more information, see Ensuring Idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The ID of the Dedicated Host.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostId")]
    public string? HostId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostProperties")]
    public HostProperties? HostProperties { get; init; }

    /// <summary>
    /// The reservation ID of the Dedicated Host. This returns a null response if the Dedicated Host doesn't have an associated reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostReservationId")]
    public string? HostReservationId { get; init; }

    /// <summary>
    /// The IDs and instance type that are currently running on the Dedicated Host.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Instances")]
    public IReadOnlyList<HostInstance>? Instances { get; init; }

    /// <summary>
    /// The Dedicated Host's state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateHost? State { get; init; }

    /// <summary>
    /// The time that the Dedicated Host was allocated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationTime")]
    public DateTimeOffset? AllocationTime { get; init; }

    /// <summary>
    /// The time that the Dedicated Host was released.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReleaseTime")]
    public DateTimeOffset? ReleaseTime { get; init; }

    /// <summary>
    /// Any tags assigned to the Dedicated Host.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Indicates whether host recovery is enabled or disabled for the Dedicated Host.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostRecovery")]
    public HostRecoveryHost? HostRecovery { get; init; }

    /// <summary>
    /// Indicates whether the Dedicated Host supports multiple instance types of the same instance family. If the value is on, the Dedicated Host supports multiple instance types in the instance family. If the value is off, the Dedicated Host supports a single instance type only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowsMultipleInstanceTypes")]
    public AllowsMultipleInstanceTypes? AllowsMultipleInstanceTypes { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the Dedicated Host.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The ID of the Availability Zone in which the Dedicated Host is allocated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// Indicates whether the Dedicated Host is in a host resource group. If memberOfServiceLinkedResourceGroup is true, the host is in a host resource group; otherwise, it is not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemberOfServiceLinkedResourceGroup")]
    public bool? MemberOfServiceLinkedResourceGroup { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon Web Services Outpost on which the Dedicated Host is allocated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// Indicates whether host maintenance is enabled or disabled for the Dedicated Host.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostMaintenance")]
    public HostMaintenanceHost? HostMaintenance { get; init; }

    /// <summary>
    /// The ID of the Outpost hardware asset on which the Dedicated Host is allocated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssetId")]
    public string? AssetId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CpuOptions")]
    public HostCpuOptions? CpuOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Host? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AutoPlacement.ValueEquals(other.AutoPlacement)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && AvailableCapacity.ValueEquals(other.AvailableCapacity)
            && ClientToken.ValueEquals(other.ClientToken)
            && HostId.ValueEquals(other.HostId)
            && HostProperties.ValueEquals(other.HostProperties)
            && HostReservationId.ValueEquals(other.HostReservationId)
            && Instances.ValueEquals(other.Instances)
            && State.ValueEquals(other.State)
            && AllocationTime.ValueEquals(other.AllocationTime)
            && ReleaseTime.ValueEquals(other.ReleaseTime)
            && Tags.ValueEquals(other.Tags)
            && HostRecovery.ValueEquals(other.HostRecovery)
            && AllowsMultipleInstanceTypes.ValueEquals(other.AllowsMultipleInstanceTypes)
            && OwnerId.ValueEquals(other.OwnerId)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && MemberOfServiceLinkedResourceGroup.ValueEquals(other.MemberOfServiceLinkedResourceGroup)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && HostMaintenance.ValueEquals(other.HostMaintenance)
            && AssetId.ValueEquals(other.AssetId)
            && CpuOptions.ValueEquals(other.CpuOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AutoPlacement);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(AvailableCapacity);
        hash.AddValue(ClientToken);
        hash.AddValue(HostId);
        hash.AddValue(HostProperties);
        hash.AddValue(HostReservationId);
        hash.AddValue(Instances);
        hash.AddValue(State);
        hash.AddValue(AllocationTime);
        hash.AddValue(ReleaseTime);
        hash.AddValue(Tags);
        hash.AddValue(HostRecovery);
        hash.AddValue(AllowsMultipleInstanceTypes);
        hash.AddValue(OwnerId);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(MemberOfServiceLinkedResourceGroup);
        hash.AddValue(OutpostArn);
        hash.AddValue(HostMaintenance);
        hash.AddValue(AssetId);
        hash.AddValue(CpuOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
