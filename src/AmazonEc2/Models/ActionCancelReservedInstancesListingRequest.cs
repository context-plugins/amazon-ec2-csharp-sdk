using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCancelReservedInstancesListingRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CancelReservedInstancesListing";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the Reserved Instance listing.
    /// </summary>
    [JsonPropertyName("ReservedInstancesListingId")]
    public required string ReservedInstancesListingId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
