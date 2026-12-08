using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CapacityBlock
{
    /// <summary>
    /// The ID of the Capacity Block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlockId")]
    public string? CapacityBlockId { get; init; }

    /// <summary>
    /// The EC2 UltraServer type of the Capacity Block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UltraserverType")]
    public string? UltraserverType { get; init; }

    /// <summary>
    /// The Availability Zone of the Capacity Block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The Availability Zone ID of the Capacity Block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The ID of the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationIds")]
    public IReadOnlyList<string>? CapacityReservationIds { get; init; }

    /// <summary>
    /// The date and time at which the Capacity Block was started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// The date and time at which the Capacity Block expires. When a Capacity Block expires, all instances in the Capacity Block are terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// The date and time at which the Capacity Block was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// The state of the Capacity Block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateCapacityBlock? State { get; init; }

    /// <summary>
    /// The tags assigned to the Capacity Block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CapacityBlock? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapacityBlockId.ValueEquals(other.CapacityBlockId)
            && UltraserverType.ValueEquals(other.UltraserverType)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && CapacityReservationIds.ValueEquals(other.CapacityReservationIds)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && CreateDate.ValueEquals(other.CreateDate)
            && State.ValueEquals(other.State)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapacityBlockId);
        hash.AddValue(UltraserverType);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(CapacityReservationIds);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(CreateDate);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
