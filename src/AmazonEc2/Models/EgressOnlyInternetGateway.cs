using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record EgressOnlyInternetGateway
{
    /// <summary>
    /// Information about the attachment of the egress-only internet gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attachments")]
    public IReadOnlyList<InternetGatewayAttachment>? Attachments { get; init; }

    /// <summary>
    /// The ID of the egress-only internet gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EgressOnlyInternetGatewayId")]
    public string? EgressOnlyInternetGatewayId { get; init; }

    /// <summary>
    /// The tags assigned to the egress-only internet gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EgressOnlyInternetGateway? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Attachments.ValueEquals(other.Attachments)
            && EgressOnlyInternetGatewayId.ValueEquals(other.EgressOnlyInternetGatewayId)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Attachments);
        hash.AddValue(EgressOnlyInternetGatewayId);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
