using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayMulticastDomain
{
    /// <summary>
    /// The ID of the transit gateway multicast domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayMulticastDomainId")]
    public string? TransitGatewayMulticastDomainId { get; init; }

    /// <summary>
    /// The ID of the transit gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayId")]
    public string? TransitGatewayId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the transit gateway multicast domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayMulticastDomainArn")]
    public string? TransitGatewayMulticastDomainArn { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the transit gateway multicast domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Options")]
    public TransitGatewayMulticastDomainOptions? Options { get; init; }

    /// <summary>
    /// The state of the transit gateway multicast domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateTransitGatewayMulticastDomain? State { get; init; }

    /// <summary>
    /// The time the transit gateway multicast domain was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The tags for the transit gateway multicast domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransitGatewayMulticastDomain? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TransitGatewayMulticastDomainId.ValueEquals(other.TransitGatewayMulticastDomainId)
            && TransitGatewayId.ValueEquals(other.TransitGatewayId)
            && TransitGatewayMulticastDomainArn.ValueEquals(other.TransitGatewayMulticastDomainArn)
            && OwnerId.ValueEquals(other.OwnerId)
            && Options.ValueEquals(other.Options)
            && State.ValueEquals(other.State)
            && CreationTime.ValueEquals(other.CreationTime)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TransitGatewayMulticastDomainId);
        hash.AddValue(TransitGatewayId);
        hash.AddValue(TransitGatewayMulticastDomainArn);
        hash.AddValue(OwnerId);
        hash.AddValue(Options);
        hash.AddValue(State);
        hash.AddValue(CreationTime);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
