using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamPolicy
{
    /// <summary>
    /// The account ID that owns the IPAM policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The ID of the IPAM policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPolicyId")]
    public string? IpamPolicyId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IPAM policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPolicyArn")]
    public string? IpamPolicyArn { get; init; }

    /// <summary>
    /// The Region of the IPAM policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPolicyRegion")]
    public string? IpamPolicyRegion { get; init; }

    /// <summary>
    /// The state of the IPAM policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudIpamPolicyApi? State { get; init; }

    /// <summary>
    /// A message about the state of the IPAM policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateMessage")]
    public string? StateMessage { get; init; }

    /// <summary>
    /// The tags assigned to the IPAM policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ID of the IPAM this policy belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamId")]
    public string? IpamId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpamPolicy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwnerId.ValueEquals(other.OwnerId)
            && IpamPolicyId.ValueEquals(other.IpamPolicyId)
            && IpamPolicyArn.ValueEquals(other.IpamPolicyArn)
            && IpamPolicyRegion.ValueEquals(other.IpamPolicyRegion)
            && State.ValueEquals(other.State)
            && StateMessage.ValueEquals(other.StateMessage)
            && Tags.ValueEquals(other.Tags)
            && IpamId.ValueEquals(other.IpamId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwnerId);
        hash.AddValue(IpamPolicyId);
        hash.AddValue(IpamPolicyArn);
        hash.AddValue(IpamPolicyRegion);
        hash.AddValue(State);
        hash.AddValue(StateMessage);
        hash.AddValue(Tags);
        hash.AddValue(IpamId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
