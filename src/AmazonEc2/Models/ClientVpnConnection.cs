using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ClientVpnConnection
{
    /// <summary>
    /// The ID of the Client VPN endpoint to which the client is connected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientVpnEndpointId")]
    public string? ClientVpnEndpointId { get; init; }

    /// <summary>
    /// The current date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timestamp")]
    public string? Timestamp { get; init; }

    /// <summary>
    /// The ID of the client connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionId")]
    public string? ConnectionId { get; init; }

    /// <summary>
    /// The username of the client who established the client connection. This information is only provided if Active Directory client authentication is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Username")]
    public string? Username { get; init; }

    /// <summary>
    /// The date and time the client connection was established.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionEstablishedTime")]
    public string? ConnectionEstablishedTime { get; init; }

    /// <summary>
    /// The number of bytes sent by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IngressBytes")]
    public string? IngressBytes { get; init; }

    /// <summary>
    /// The number of bytes received by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EgressBytes")]
    public string? EgressBytes { get; init; }

    /// <summary>
    /// The number of packets sent by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IngressPackets")]
    public string? IngressPackets { get; init; }

    /// <summary>
    /// The number of packets received by the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EgressPackets")]
    public string? EgressPackets { get; init; }

    /// <summary>
    /// The IP address of the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientIp")]
    public string? ClientIp { get; init; }

    /// <summary>
    /// The IPv6 address assigned to the client connection when using a dual-stack Client VPN endpoint. This field is only populated when the endpoint is configured for dual-stack addressing, and the client is using IPv6 for connectivity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientIpv6Address")]
    public string? ClientIpv6Address { get; init; }

    /// <summary>
    /// The common name associated with the client. This is either the name of the client certificate, or the Active Directory user name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CommonName")]
    public string? CommonName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public ClientVpnConnectionStatus? Status { get; init; }

    /// <summary>
    /// The date and time the client connection was terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionEndTime")]
    public string? ConnectionEndTime { get; init; }

    /// <summary>
    /// The statuses returned by the client connect handler for posture compliance, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PostureComplianceStatuses")]
    public IReadOnlyList<string>? PostureComplianceStatuses { get; init; }

    /// <summary>
    /// The date and time the authorization policy was last evaluated for the client connection, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthorizationPolicyLastEvaluatedTime")]
    public string? AuthorizationPolicyLastEvaluatedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClientVpnConnection? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientVpnEndpointId.ValueEquals(other.ClientVpnEndpointId)
            && Timestamp.ValueEquals(other.Timestamp)
            && ConnectionId.ValueEquals(other.ConnectionId)
            && Username.ValueEquals(other.Username)
            && ConnectionEstablishedTime.ValueEquals(other.ConnectionEstablishedTime)
            && IngressBytes.ValueEquals(other.IngressBytes)
            && EgressBytes.ValueEquals(other.EgressBytes)
            && IngressPackets.ValueEquals(other.IngressPackets)
            && EgressPackets.ValueEquals(other.EgressPackets)
            && ClientIp.ValueEquals(other.ClientIp)
            && ClientIpv6Address.ValueEquals(other.ClientIpv6Address)
            && CommonName.ValueEquals(other.CommonName)
            && Status.ValueEquals(other.Status)
            && ConnectionEndTime.ValueEquals(other.ConnectionEndTime)
            && PostureComplianceStatuses.ValueEquals(other.PostureComplianceStatuses)
            && AuthorizationPolicyLastEvaluatedTime.ValueEquals(other.AuthorizationPolicyLastEvaluatedTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientVpnEndpointId);
        hash.AddValue(Timestamp);
        hash.AddValue(ConnectionId);
        hash.AddValue(Username);
        hash.AddValue(ConnectionEstablishedTime);
        hash.AddValue(IngressBytes);
        hash.AddValue(EgressBytes);
        hash.AddValue(IngressPackets);
        hash.AddValue(EgressPackets);
        hash.AddValue(ClientIp);
        hash.AddValue(ClientIpv6Address);
        hash.AddValue(CommonName);
        hash.AddValue(Status);
        hash.AddValue(ConnectionEndTime);
        hash.AddValue(PostureComplianceStatuses);
        hash.AddValue(AuthorizationPolicyLastEvaluatedTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
