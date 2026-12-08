using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record TerminateClientVpnConnectionsResult
{
    /// <summary>
    /// The ID of the Client VPN endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientVpnEndpointId")]
    public string? ClientVpnEndpointId { get; init; }

    /// <summary>
    /// The user who established the terminated client connections.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Username")]
    public string? Username { get; init; }

    /// <summary>
    /// The current state of the client connections.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionStatuses")]
    public IReadOnlyList<TerminateConnectionStatus>? ConnectionStatuses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TerminateClientVpnConnectionsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientVpnEndpointId.ValueEquals(other.ClientVpnEndpointId)
            && Username.ValueEquals(other.Username)
            && ConnectionStatuses.ValueEquals(other.ConnectionStatuses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientVpnEndpointId);
        hash.AddValue(Username);
        hash.AddValue(ConnectionStatuses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
