using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record VpcEndpointConnection
{
    /// <summary>
    /// The ID of the service to which the endpoint is connected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceId")]
    public string? ServiceId { get; init; }

    /// <summary>
    /// The ID of the VPC endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointId")]
    public string? VpcEndpointId { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the VPC endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointOwner")]
    public string? VpcEndpointOwner { get; init; }

    /// <summary>
    /// The state of the VPC endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointState")]
    public VpcEndpointState? VpcEndpointState { get; init; }

    /// <summary>
    /// The date and time that the VPC endpoint was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTimestamp")]
    public DateTimeOffset? CreationTimestamp { get; init; }

    /// <summary>
    /// The DNS entries for the VPC endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsEntries")]
    public IReadOnlyList<DnsEntry>? DnsEntries { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the network load balancers for the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkLoadBalancerArns")]
    public IReadOnlyList<string>? NetworkLoadBalancerArns { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the Gateway Load Balancers for the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GatewayLoadBalancerArns")]
    public IReadOnlyList<string>? GatewayLoadBalancerArns { get; init; }

    /// <summary>
    /// The IP address type for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddressType")]
    public IpAddressTypeAmazonElasticComputeCloudVpcEndpointApi? IpAddressType { get; init; }

    /// <summary>
    /// The ID of the VPC endpoint connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointConnectionId")]
    public string? VpcEndpointConnectionId { get; init; }

    /// <summary>
    /// The tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The Region of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointRegion")]
    public string? VpcEndpointRegion { get; init; }

    /// <summary>
    /// The payer responsibility settings for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PayerResponsibilities")]
    public IReadOnlyList<PayerResponsibilityEntry>? PayerResponsibilities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcEndpointConnection? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceId.ValueEquals(other.ServiceId)
            && VpcEndpointId.ValueEquals(other.VpcEndpointId)
            && VpcEndpointOwner.ValueEquals(other.VpcEndpointOwner)
            && VpcEndpointState.ValueEquals(other.VpcEndpointState)
            && CreationTimestamp.ValueEquals(other.CreationTimestamp)
            && DnsEntries.ValueEquals(other.DnsEntries)
            && NetworkLoadBalancerArns.ValueEquals(other.NetworkLoadBalancerArns)
            && GatewayLoadBalancerArns.ValueEquals(other.GatewayLoadBalancerArns)
            && IpAddressType.ValueEquals(other.IpAddressType)
            && VpcEndpointConnectionId.ValueEquals(other.VpcEndpointConnectionId)
            && Tags.ValueEquals(other.Tags)
            && VpcEndpointRegion.ValueEquals(other.VpcEndpointRegion)
            && PayerResponsibilities.ValueEquals(other.PayerResponsibilities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceId);
        hash.AddValue(VpcEndpointId);
        hash.AddValue(VpcEndpointOwner);
        hash.AddValue(VpcEndpointState);
        hash.AddValue(CreationTimestamp);
        hash.AddValue(DnsEntries);
        hash.AddValue(NetworkLoadBalancerArns);
        hash.AddValue(GatewayLoadBalancerArns);
        hash.AddValue(IpAddressType);
        hash.AddValue(VpcEndpointConnectionId);
        hash.AddValue(Tags);
        hash.AddValue(VpcEndpointRegion);
        hash.AddValue(PayerResponsibilities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
