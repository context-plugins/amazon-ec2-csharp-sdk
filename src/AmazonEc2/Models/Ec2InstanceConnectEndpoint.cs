using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record Ec2InstanceConnectEndpoint
{
    /// <summary>
    /// The ID of the Amazon Web Services account that created the EC2 Instance Connect Endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The ID of the EC2 Instance Connect Endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceConnectEndpointId")]
    public string? InstanceConnectEndpointId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the EC2 Instance Connect Endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceConnectEndpointArn")]
    public string? InstanceConnectEndpointArn { get; init; }

    /// <summary>
    /// The current state of the EC2 Instance Connect Endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudInstanceConnectEndpointApi? State { get; init; }

    /// <summary>
    /// The message for the current state of the EC2 Instance Connect Endpoint. Can include a failure message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateMessage")]
    public string? StateMessage { get; init; }

    /// <summary>
    /// The DNS name of the EC2 Instance Connect Endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsName")]
    public string? DnsName { get; init; }

    /// <summary>
    /// The Federal Information Processing Standards (FIPS) compliant DNS name of the EC2 Instance Connect Endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FipsDnsName")]
    public string? FipsDnsName { get; init; }

    /// <summary>
    /// The ID of the elastic network interface that Amazon EC2 automatically created when creating the EC2 Instance Connect Endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceIds")]
    public IReadOnlyList<string>? NetworkInterfaceIds { get; init; }

    /// <summary>
    /// The ID of the VPC in which the EC2 Instance Connect Endpoint was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The Availability Zone of the EC2 Instance Connect Endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The date and time that the EC2 Instance Connect Endpoint was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The ID of the subnet in which the EC2 Instance Connect Endpoint was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// Indicates whether your client's IP address is preserved as the source when you connect to a resource. The following are the possible values. true - Use the IP address of the client. Your instance must have an IPv4 address. false - Use the IP address of the network interface. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreserveClientIp")]
    public bool? PreserveClientIp { get; init; }

    /// <summary>
    /// The security groups associated with the endpoint. If you didn't specify a security group, the default security group for your VPC is associated with the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// The tags assigned to the EC2 Instance Connect Endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The IP address type of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddressType")]
    public IpAddressTypeEc2InstanceConnectEndpoint? IpAddressType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicDnsNames")]
    public InstanceConnectEndpointPublicDnsNames? PublicDnsNames { get; init; }

    /// <summary>
    /// The ID of the Availability Zone of the EC2 Instance Connect Endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Ec2InstanceConnectEndpoint? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwnerId.ValueEquals(other.OwnerId)
            && InstanceConnectEndpointId.ValueEquals(other.InstanceConnectEndpointId)
            && InstanceConnectEndpointArn.ValueEquals(other.InstanceConnectEndpointArn)
            && State.ValueEquals(other.State)
            && StateMessage.ValueEquals(other.StateMessage)
            && DnsName.ValueEquals(other.DnsName)
            && FipsDnsName.ValueEquals(other.FipsDnsName)
            && NetworkInterfaceIds.ValueEquals(other.NetworkInterfaceIds)
            && VpcId.ValueEquals(other.VpcId)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && SubnetId.ValueEquals(other.SubnetId)
            && PreserveClientIp.ValueEquals(other.PreserveClientIp)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && Tags.ValueEquals(other.Tags)
            && IpAddressType.ValueEquals(other.IpAddressType)
            && PublicDnsNames.ValueEquals(other.PublicDnsNames)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwnerId);
        hash.AddValue(InstanceConnectEndpointId);
        hash.AddValue(InstanceConnectEndpointArn);
        hash.AddValue(State);
        hash.AddValue(StateMessage);
        hash.AddValue(DnsName);
        hash.AddValue(FipsDnsName);
        hash.AddValue(NetworkInterfaceIds);
        hash.AddValue(VpcId);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(CreatedAt);
        hash.AddValue(SubnetId);
        hash.AddValue(PreserveClientIp);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(Tags);
        hash.AddValue(IpAddressType);
        hash.AddValue(PublicDnsNames);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
