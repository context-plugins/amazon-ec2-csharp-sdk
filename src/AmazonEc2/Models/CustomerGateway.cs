using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CustomerGateway
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for the customer gateway certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateArn")]
    public string? CertificateArn { get; init; }

    /// <summary>
    /// The name of customer gateway device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceName")]
    public string? DeviceName { get; init; }

    /// <summary>
    /// Any tags assigned to the customer gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The customer gateway device's Border Gateway Protocol (BGP) Autonomous System Number (ASN). Valid values: 2,147,483,648 to 4,294,967,295
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BgpAsnExtended")]
    public string? BgpAsnExtended { get; init; }

    /// <summary>
    /// The ID of the customer gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerGatewayId")]
    public string? CustomerGatewayId { get; init; }

    /// <summary>
    /// The current state of the customer gateway (pending | available | deleting | deleted).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// The type of VPN connection the customer gateway supports (ipsec.1).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// The IP address for the customer gateway device's outside interface. The address must be static. If OutsideIpAddressType in your VPN connection options is set to PrivateIpv4, you can use an RFC6598 or RFC1918 private IPv4 address. If OutsideIpAddressType is set to PublicIpv4, you can use a public IPv4 address. If OutsideIpAddressType is set to Ipv6, you can use a public IPv6 address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddress")]
    public string? IpAddress { get; init; }

    /// <summary>
    /// The customer gateway device's Border Gateway Protocol (BGP) Autonomous System Number (ASN). Valid values: 1 to 2,147,483,647
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BgpAsn")]
    public string? BgpAsn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomerGateway? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CertificateArn.ValueEquals(other.CertificateArn)
            && DeviceName.ValueEquals(other.DeviceName)
            && Tags.ValueEquals(other.Tags)
            && BgpAsnExtended.ValueEquals(other.BgpAsnExtended)
            && CustomerGatewayId.ValueEquals(other.CustomerGatewayId)
            && State.ValueEquals(other.State)
            && Type.ValueEquals(other.Type)
            && IpAddress.ValueEquals(other.IpAddress)
            && BgpAsn.ValueEquals(other.BgpAsn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CertificateArn);
        hash.AddValue(DeviceName);
        hash.AddValue(Tags);
        hash.AddValue(BgpAsnExtended);
        hash.AddValue(CustomerGatewayId);
        hash.AddValue(State);
        hash.AddValue(Type);
        hash.AddValue(IpAddress);
        hash.AddValue(BgpAsn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
