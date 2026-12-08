using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record SubnetCidrReservation
{
    /// <summary>
    /// The ID of the subnet CIDR reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetCidrReservationId")]
    public string? SubnetCidrReservationId { get; init; }

    /// <summary>
    /// The ID of the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The CIDR that has been reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cidr")]
    public string? Cidr { get; init; }

    /// <summary>
    /// The type of reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationType")]
    public ReservationTypeSubnetCidrReservation? ReservationType { get; init; }

    /// <summary>
    /// The ID of the account that owns the subnet CIDR reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The description assigned to the subnet CIDR reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The tags assigned to the subnet CIDR reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SubnetCidrReservation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubnetCidrReservationId.ValueEquals(other.SubnetCidrReservationId)
            && SubnetId.ValueEquals(other.SubnetId)
            && Cidr.ValueEquals(other.Cidr)
            && ReservationType.ValueEquals(other.ReservationType)
            && OwnerId.ValueEquals(other.OwnerId)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubnetCidrReservationId);
        hash.AddValue(SubnetId);
        hash.AddValue(Cidr);
        hash.AddValue(ReservationType);
        hash.AddValue(OwnerId);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
