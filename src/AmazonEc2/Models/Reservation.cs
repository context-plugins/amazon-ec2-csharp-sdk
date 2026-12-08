using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record Reservation
{
    /// <summary>
    /// The ID of the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationId")]
    public string? ReservationId { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The ID of the requester that launched the instances on your behalf (for example, Amazon Web Services Management Console or Auto Scaling).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequesterId")]
    public string? RequesterId { get; init; }

    /// <summary>
    /// Not supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Groups")]
    public IReadOnlyList<GroupIdentifier>? Groups { get; init; }

    /// <summary>
    /// The instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Instances")]
    public IReadOnlyList<Instance>? Instances { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Reservation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReservationId.ValueEquals(other.ReservationId)
            && OwnerId.ValueEquals(other.OwnerId)
            && RequesterId.ValueEquals(other.RequesterId)
            && Groups.ValueEquals(other.Groups)
            && Instances.ValueEquals(other.Instances)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReservationId);
        hash.AddValue(OwnerId);
        hash.AddValue(RequesterId);
        hash.AddValue(Groups);
        hash.AddValue(Instances);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
