using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCreateTransitGatewayConnectPeerRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateTransitGatewayConnectPeer";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the Connect attachment.
    /// </summary>
    [JsonPropertyName("TransitGatewayAttachmentId")]
    public required string TransitGatewayAttachmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The peer IP address (GRE outer IP address) on the transit gateway side of the Connect peer, which must be specified from a transit gateway CIDR block. If not specified, Amazon automatically assigns the first available IP address from the transit gateway CIDR block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayAddress")]
    public string? TransitGatewayAddress { get; init; }

    /// <summary>
    /// The peer IP address (GRE outer IP address) on the appliance side of the Connect peer.
    /// </summary>
    [JsonPropertyName("PeerAddress")]
    public required string PeerAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BgpOptions")]
    public TransitGatewayConnectRequestBgpOptions? BgpOptions { get; init; }

    /// <summary>
    /// The range of inside IP addresses that are used for BGP peering. You must specify a size /29 IPv4 CIDR block from the 169.254.0.0/16 range. The first address from the range must be configured on the appliance as the BGP IP address. You can also optionally specify a size /125 IPv6 CIDR block from the fd00::/8 range.
    /// </summary>
    [JsonPropertyName("InsideCidrBlocks")]
    public required IReadOnlyList<string> InsideCidrBlocks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags to apply to the Connect peer.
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateTransitGatewayConnectPeerRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && TransitGatewayAttachmentId.ValueEquals(other.TransitGatewayAttachmentId)
            && TransitGatewayAddress.ValueEquals(other.TransitGatewayAddress)
            && PeerAddress.ValueEquals(other.PeerAddress)
            && BgpOptions.ValueEquals(other.BgpOptions)
            && InsideCidrBlocks.ValueEquals(other.InsideCidrBlocks)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && DryRun.ValueEquals(other.DryRun)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(TransitGatewayAttachmentId);
        hash.AddValue(TransitGatewayAddress);
        hash.AddValue(PeerAddress);
        hash.AddValue(BgpOptions);
        hash.AddValue(InsideCidrBlocks);
        hash.AddValue(TagSpecifications);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
