using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCreateVpcPeeringConnectionRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateVpcPeeringConnection";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The Region code for the accepter VPC, if the accepter VPC is located in a Region other than the Region in which you make the request. Default: The Region in which you make the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerRegion")]
    public string? PeerRegion { get; init; }

    /// <summary>
    /// The tags to assign to the peering connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the requester VPC. You must specify this parameter in the request.
    /// </summary>
    [JsonPropertyName("VpcId")]
    public required string VpcId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the VPC with which you are creating the VPC peering connection. You must specify this parameter in the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerVpcId")]
    public string? PeerVpcId { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID of the owner of the accepter VPC. Default: Your Amazon Web Services account ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerOwnerId")]
    public string? PeerOwnerId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateVpcPeeringConnectionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && PeerRegion.ValueEquals(other.PeerRegion)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && DryRun.ValueEquals(other.DryRun)
            && VpcId.ValueEquals(other.VpcId)
            && PeerVpcId.ValueEquals(other.PeerVpcId)
            && PeerOwnerId.ValueEquals(other.PeerOwnerId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(PeerRegion);
        hash.AddValue(TagSpecifications);
        hash.AddValue(DryRun);
        hash.AddValue(VpcId);
        hash.AddValue(PeerVpcId);
        hash.AddValue(PeerOwnerId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
