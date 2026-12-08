using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VpcPeeringConnection
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccepterVpcInfo")]
    public VpcPeeringConnectionVpcInfo? AccepterVpcInfo { get; init; }

    /// <summary>
    /// The time that an unaccepted VPC peering connection will expire.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationTime")]
    public DateTimeOffset? ExpirationTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequesterVpcInfo")]
    public VpcPeeringConnectionVpcInfo? RequesterVpcInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public VpcPeeringConnectionStateReason? Status { get; init; }

    /// <summary>
    /// Any tags assigned to the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ID of the VPC peering connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcPeeringConnectionId")]
    public string? VpcPeeringConnectionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcPeeringConnection? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccepterVpcInfo.ValueEquals(other.AccepterVpcInfo)
            && ExpirationTime.ValueEquals(other.ExpirationTime)
            && RequesterVpcInfo.ValueEquals(other.RequesterVpcInfo)
            && Status.ValueEquals(other.Status)
            && Tags.ValueEquals(other.Tags)
            && VpcPeeringConnectionId.ValueEquals(other.VpcPeeringConnectionId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccepterVpcInfo);
        hash.AddValue(ExpirationTime);
        hash.AddValue(RequesterVpcInfo);
        hash.AddValue(Status);
        hash.AddValue(Tags);
        hash.AddValue(VpcPeeringConnectionId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
