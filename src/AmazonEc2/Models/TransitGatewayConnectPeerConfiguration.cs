using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayConnectPeerConfiguration
{
    /// <summary>
    /// The Connect peer IP address on the transit gateway side of the tunnel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayAddress")]
    public string? TransitGatewayAddress { get; init; }

    /// <summary>
    /// The Connect peer IP address on the appliance side of the tunnel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerAddress")]
    public string? PeerAddress { get; init; }

    /// <summary>
    /// The range of interior BGP peer IP addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InsideCidrBlocks")]
    public IReadOnlyList<string>? InsideCidrBlocks { get; init; }

    /// <summary>
    /// The tunnel protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public ProtocolAmazonElasticComputeCloudTransitGatewayConnectApi? Protocol { get; init; }

    /// <summary>
    /// The BGP configuration details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BgpConfigurations")]
    public IReadOnlyList<TransitGatewayAttachmentBgpConfiguration>? BgpConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransitGatewayConnectPeerConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TransitGatewayAddress.ValueEquals(other.TransitGatewayAddress)
            && PeerAddress.ValueEquals(other.PeerAddress)
            && InsideCidrBlocks.ValueEquals(other.InsideCidrBlocks)
            && Protocol.ValueEquals(other.Protocol)
            && BgpConfigurations.ValueEquals(other.BgpConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TransitGatewayAddress);
        hash.AddValue(PeerAddress);
        hash.AddValue(InsideCidrBlocks);
        hash.AddValue(Protocol);
        hash.AddValue(BgpConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
