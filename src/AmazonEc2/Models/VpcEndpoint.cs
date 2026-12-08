using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record VpcEndpoint
{
    /// <summary>
    /// The ID of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointId")]
    public string? VpcEndpointId { get; init; }

    /// <summary>
    /// The type of endpoint. For more information about the types of VPC endpoints, see VPC endpoints in the Amazon Web Services PrivateLink User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointType")]
    public VpcEndpointTypeVpcEndpoint? VpcEndpointType { get; init; }

    /// <summary>
    /// The ID of the VPC to which the endpoint is associated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The name of the service to which the endpoint is associated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceName")]
    public string? ServiceName { get; init; }

    /// <summary>
    /// The state of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudVpcEndpointApi? State { get; init; }

    /// <summary>
    /// The policy document associated with the endpoint, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyDocument")]
    public string? PolicyDocument { get; init; }

    /// <summary>
    /// (Gateway endpoint) The IDs of the route tables associated with the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableIds")]
    public IReadOnlyList<string>? RouteTableIds { get; init; }

    /// <summary>
    /// (Interface, Gateway Load Balancer endpoints, Resource, ServiceNetwork, and Tunnel endpoints only) The subnets for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// (Interface, Resource, ServiceNetwork, and Tunnel endpoints only) Information about the security groups that are associated with the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Groups")]
    public IReadOnlyList<SecurityGroupIdentifier>? Groups { get; init; }

    /// <summary>
    /// The IP address type for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddressType")]
    public IpAddressTypeAmazonElasticComputeCloudVpcEndpointApi? IpAddressType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsOptions")]
    public DnsOptions? DnsOptions { get; init; }

    /// <summary>
    /// (Interface endpoint) Indicates whether the VPC is associated with a private hosted zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsEnabled")]
    public bool? PrivateDnsEnabled { get; init; }

    /// <summary>
    /// Indicates whether the endpoint is being managed by its service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequesterManaged")]
    public bool? RequesterManaged { get; init; }

    /// <summary>
    /// (Interface, Gateway Load Balancer endpoints, Resource, ServiceNetwork, and Tunnel endpoints only) The network interfaces for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceIds")]
    public IReadOnlyList<string>? NetworkInterfaceIds { get; init; }

    /// <summary>
    /// (Interface endpoint) The DNS entries for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsEntries")]
    public IReadOnlyList<DnsEntry>? DnsEntries { get; init; }

    /// <summary>
    /// The date and time that the endpoint was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTimestamp")]
    public DateTimeOffset? CreationTimestamp { get; init; }

    /// <summary>
    /// The tags assigned to the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastError")]
    public LastError? LastError { get; init; }

    /// <summary>
    /// Array of IPv4 prefixes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4Prefixes")]
    public IReadOnlyList<SubnetIpPrefixes>? Ipv4Prefixes { get; init; }

    /// <summary>
    /// Array of IPv6 prefixes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Prefixes")]
    public IReadOnlyList<SubnetIpPrefixes>? Ipv6Prefixes { get; init; }

    /// <summary>
    /// Reason for the failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureReason")]
    public string? FailureReason { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the service network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceNetworkArn")]
    public string? ServiceNetworkArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceConfigurationArn")]
    public string? ResourceConfigurationArn { get; init; }

    /// <summary>
    /// The Region where the service is hosted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceRegion")]
    public string? ServiceRegion { get; init; }

    /// <summary>
    /// The payer responsibility settings for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PayerResponsibilities")]
    public IReadOnlyList<PayerResponsibilityEntry>? PayerResponsibilities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcEndpoint? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcEndpointId.ValueEquals(other.VpcEndpointId)
            && VpcEndpointType.ValueEquals(other.VpcEndpointType)
            && VpcId.ValueEquals(other.VpcId)
            && ServiceName.ValueEquals(other.ServiceName)
            && State.ValueEquals(other.State)
            && PolicyDocument.ValueEquals(other.PolicyDocument)
            && RouteTableIds.ValueEquals(other.RouteTableIds)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && Groups.ValueEquals(other.Groups)
            && IpAddressType.ValueEquals(other.IpAddressType)
            && DnsOptions.ValueEquals(other.DnsOptions)
            && PrivateDnsEnabled.ValueEquals(other.PrivateDnsEnabled)
            && RequesterManaged.ValueEquals(other.RequesterManaged)
            && NetworkInterfaceIds.ValueEquals(other.NetworkInterfaceIds)
            && DnsEntries.ValueEquals(other.DnsEntries)
            && CreationTimestamp.ValueEquals(other.CreationTimestamp)
            && Tags.ValueEquals(other.Tags)
            && OwnerId.ValueEquals(other.OwnerId)
            && LastError.ValueEquals(other.LastError)
            && Ipv4Prefixes.ValueEquals(other.Ipv4Prefixes)
            && Ipv6Prefixes.ValueEquals(other.Ipv6Prefixes)
            && FailureReason.ValueEquals(other.FailureReason)
            && ServiceNetworkArn.ValueEquals(other.ServiceNetworkArn)
            && ResourceConfigurationArn.ValueEquals(other.ResourceConfigurationArn)
            && ServiceRegion.ValueEquals(other.ServiceRegion)
            && PayerResponsibilities.ValueEquals(other.PayerResponsibilities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcEndpointId);
        hash.AddValue(VpcEndpointType);
        hash.AddValue(VpcId);
        hash.AddValue(ServiceName);
        hash.AddValue(State);
        hash.AddValue(PolicyDocument);
        hash.AddValue(RouteTableIds);
        hash.AddValue(SubnetIds);
        hash.AddValue(Groups);
        hash.AddValue(IpAddressType);
        hash.AddValue(DnsOptions);
        hash.AddValue(PrivateDnsEnabled);
        hash.AddValue(RequesterManaged);
        hash.AddValue(NetworkInterfaceIds);
        hash.AddValue(DnsEntries);
        hash.AddValue(CreationTimestamp);
        hash.AddValue(Tags);
        hash.AddValue(OwnerId);
        hash.AddValue(LastError);
        hash.AddValue(Ipv4Prefixes);
        hash.AddValue(Ipv6Prefixes);
        hash.AddValue(FailureReason);
        hash.AddValue(ServiceNetworkArn);
        hash.AddValue(ResourceConfigurationArn);
        hash.AddValue(ServiceRegion);
        hash.AddValue(PayerResponsibilities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
