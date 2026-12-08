using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionCreateVpcRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateVpc";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The IPv4 network range for the VPC, in CIDR notation. For example, 10.0.0.0/16. We modify the specified CIDR block to its canonical form; for example, if you specify 100.68.0.18/18, we modify it to 100.68.0.0/18.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrBlock")]
    public string? CidrBlock { get; init; }

    /// <summary>
    /// The ID of an IPv6 address pool from which to allocate the IPv6 CIDR block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Pool")]
    public string? Ipv6Pool { get; init; }

    /// <summary>
    /// The IPv6 CIDR block from the IPv6 address pool. You must also specify Ipv6Pool in the request. To let Amazon choose the IPv6 CIDR block for you, omit this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6CidrBlock")]
    public string? Ipv6CidrBlock { get; init; }

    /// <summary>
    /// The ID of an IPv4 IPAM pool you want to use for allocating this VPC's CIDR. For more information, see What is IPAM? in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4IpamPoolId")]
    public string? Ipv4IpamPoolId { get; init; }

    /// <summary>
    /// The netmask length of the IPv4 CIDR you want to allocate to this VPC from an Amazon VPC IP Address Manager (IPAM) pool. For more information about IPAM, see What is IPAM? in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4NetmaskLength")]
    public int? Ipv4NetmaskLength { get; init; }

    /// <summary>
    /// The ID of an IPv6 IPAM pool which will be used to allocate this VPC an IPv6 CIDR. IPAM is a VPC feature that you can use to automate your IP address management workflows including assigning, tracking, troubleshooting, and auditing IP addresses across Amazon Web Services Regions and accounts throughout your Amazon Web Services Organization. For more information, see What is IPAM? in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6IpamPoolId")]
    public string? Ipv6IpamPoolId { get; init; }

    /// <summary>
    /// The netmask length of the IPv6 CIDR you want to allocate to this VPC from an Amazon VPC IP Address Manager (IPAM) pool. For more information about IPAM, see What is IPAM? in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6NetmaskLength")]
    public int? Ipv6NetmaskLength { get; init; }

    /// <summary>
    /// The name of the location from which we advertise the IPV6 CIDR block. Use this parameter to limit the address to this location. You must set AmazonProvidedIpv6CidrBlock to true to use this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6CidrBlockNetworkBorderGroup")]
    public string? Ipv6CidrBlockNetworkBorderGroup { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEncryptionControl")]
    public VpcEncryptionControlConfiguration? VpcEncryptionControl { get; init; }

    /// <summary>
    /// The tags to assign to the VPC.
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
    /// The tenancy options for instances launched into the VPC. For default, instances are launched with shared tenancy by default. You can launch instances with any tenancy into a shared tenancy VPC. For dedicated, instances are launched as dedicated tenancy instances by default. You can only launch instances with a tenancy of dedicated or host into a dedicated tenancy VPC. Important: The host value cannot be used with this parameter. Use the default or dedicated values only. Default: default
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTenancy")]
    public InstanceTenancyAmazonElasticComputeCloudVpcApi? InstanceTenancy { get; init; }

    /// <summary>
    /// Requests an Amazon-provided IPv6 CIDR block with a /56 prefix length for the VPC. You cannot specify the range of IP addresses, or the size of the CIDR block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmazonProvidedIpv6CidrBlock")]
    public bool? AmazonProvidedIpv6CidrBlock { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateVpcRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && CidrBlock.ValueEquals(other.CidrBlock)
            && Ipv6Pool.ValueEquals(other.Ipv6Pool)
            && Ipv6CidrBlock.ValueEquals(other.Ipv6CidrBlock)
            && Ipv4IpamPoolId.ValueEquals(other.Ipv4IpamPoolId)
            && Ipv4NetmaskLength.ValueEquals(other.Ipv4NetmaskLength)
            && Ipv6IpamPoolId.ValueEquals(other.Ipv6IpamPoolId)
            && Ipv6NetmaskLength.ValueEquals(other.Ipv6NetmaskLength)
            && Ipv6CidrBlockNetworkBorderGroup.ValueEquals(other.Ipv6CidrBlockNetworkBorderGroup)
            && VpcEncryptionControl.ValueEquals(other.VpcEncryptionControl)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && DryRun.ValueEquals(other.DryRun)
            && InstanceTenancy.ValueEquals(other.InstanceTenancy)
            && AmazonProvidedIpv6CidrBlock.ValueEquals(other.AmazonProvidedIpv6CidrBlock)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(CidrBlock);
        hash.AddValue(Ipv6Pool);
        hash.AddValue(Ipv6CidrBlock);
        hash.AddValue(Ipv4IpamPoolId);
        hash.AddValue(Ipv4NetmaskLength);
        hash.AddValue(Ipv6IpamPoolId);
        hash.AddValue(Ipv6NetmaskLength);
        hash.AddValue(Ipv6CidrBlockNetworkBorderGroup);
        hash.AddValue(VpcEncryptionControl);
        hash.AddValue(TagSpecifications);
        hash.AddValue(DryRun);
        hash.AddValue(InstanceTenancy);
        hash.AddValue(AmazonProvidedIpv6CidrBlock);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
