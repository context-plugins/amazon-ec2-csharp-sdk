using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionDisassociateCapacityReservationBillingOwnerRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DisassociateCapacityReservationBillingOwner";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the Capacity Reservation.
    /// </summary>
    [JsonPropertyName("CapacityReservationId")]
    public required string CapacityReservationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the consumer account to which the request was sent.
    /// </summary>
    [JsonPropertyName("UnusedReservationBillingOwnerId")]
    public required string UnusedReservationBillingOwnerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
