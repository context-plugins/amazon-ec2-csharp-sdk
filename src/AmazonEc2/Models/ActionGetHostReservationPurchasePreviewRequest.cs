using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionGetHostReservationPurchasePreviewRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "GetHostReservationPurchasePreview";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The IDs of the Dedicated Hosts with which the reservation is associated.
    /// </summary>
    [JsonPropertyName("HostIdSet")]
    public required IReadOnlyList<string> HostIdSet
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The offering ID of the reservation.
    /// </summary>
    [JsonPropertyName("OfferingId")]
    public required string OfferingId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionGetHostReservationPurchasePreviewRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && HostIdSet.ValueEquals(other.HostIdSet)
            && OfferingId.ValueEquals(other.OfferingId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(HostIdSet);
        hash.AddValue(OfferingId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
