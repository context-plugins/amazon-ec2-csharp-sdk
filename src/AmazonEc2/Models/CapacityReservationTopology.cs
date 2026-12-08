using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CapacityReservationTopology
{
    /// <summary>
    /// The ID of the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationId")]
    public string? CapacityReservationId { get; init; }

    /// <summary>
    /// The ID of the Capacity Block. This parameter is only supported for UltraServer instances and identifies instances within the UltraServer domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlockId")]
    public string? CapacityBlockId { get; init; }

    /// <summary>
    /// The current state of the Capacity Reservation. For the list of possible states, see DescribeCapacityReservations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// The instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// The name of the placement group that the Capacity Reservation is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupName")]
    public string? GroupName { get; init; }

    /// <summary>
    /// The network nodes. The nodes are hashed based on your account. Capacity Reservations from different accounts running under the same server will return a different hashed list of strings. The value is null or empty if: The instance type is not supported. The Capacity Reservation is in a state other than active or pending.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkNodes")]
    public IReadOnlyList<string>? NetworkNodes { get; init; }

    /// <summary>
    /// The ID of the Availability Zone or Local Zone that the Capacity Reservation is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The name of the Availability Zone or Local Zone that the Capacity Reservation is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CapacityReservationTopology? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapacityReservationId.ValueEquals(other.CapacityReservationId)
            && CapacityBlockId.ValueEquals(other.CapacityBlockId)
            && State.ValueEquals(other.State)
            && InstanceType.ValueEquals(other.InstanceType)
            && GroupName.ValueEquals(other.GroupName)
            && NetworkNodes.ValueEquals(other.NetworkNodes)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapacityReservationId);
        hash.AddValue(CapacityBlockId);
        hash.AddValue(State);
        hash.AddValue(InstanceType);
        hash.AddValue(GroupName);
        hash.AddValue(NetworkNodes);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
