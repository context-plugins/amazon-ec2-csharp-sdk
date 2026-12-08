using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifyVpcEndpointRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyVpcEndpoint";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the endpoint.
    /// </summary>
    [JsonPropertyName("VpcEndpointId")]
    public required string VpcEndpointId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// (Gateway endpoint) Specify true to reset the policy document to the default policy. The default policy allows full access to the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResetPolicy")]
    public bool? ResetPolicy { get; init; }

    /// <summary>
    /// (Interface and gateway endpoints) A policy to attach to the endpoint that controls access to the service. The policy must be in valid JSON format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyDocument")]
    public string? PolicyDocument { get; init; }

    /// <summary>
    /// (Gateway endpoint) The IDs of the route tables to associate with the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddRouteTableIds")]
    public IReadOnlyList<string>? AddRouteTableIds { get; init; }

    /// <summary>
    /// (Gateway endpoint) The IDs of the route tables to disassociate from the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveRouteTableIds")]
    public IReadOnlyList<string>? RemoveRouteTableIds { get; init; }

    /// <summary>
    /// (Interface and Gateway Load Balancer endpoints) The IDs of the subnets in which to serve the endpoint. For a Gateway Load Balancer endpoint, you can specify only one subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddSubnetIds")]
    public IReadOnlyList<string>? AddSubnetIds { get; init; }

    /// <summary>
    /// (Interface endpoint) The IDs of the subnets from which to remove the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveSubnetIds")]
    public IReadOnlyList<string>? RemoveSubnetIds { get; init; }

    /// <summary>
    /// (Interface endpoint) The IDs of the security groups to associate with the endpoint network interfaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddSecurityGroupIds")]
    public IReadOnlyList<string>? AddSecurityGroupIds { get; init; }

    /// <summary>
    /// (Interface endpoint) The IDs of the security groups to disassociate from the endpoint network interfaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveSecurityGroupIds")]
    public IReadOnlyList<string>? RemoveSecurityGroupIds { get; init; }

    /// <summary>
    /// The IP address type for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddressType")]
    public IpAddressTypeAmazonElasticComputeCloudVpcEndpointApi? IpAddressType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsOptions")]
    public DnsOptionsSpecification? DnsOptions { get; init; }

    /// <summary>
    /// (Interface endpoint) Indicates whether a private hosted zone is associated with the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsEnabled")]
    public bool? PrivateDnsEnabled { get; init; }

    /// <summary>
    /// The subnet configurations for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetConfigurations")]
    public IReadOnlyList<SubnetConfiguration>? SubnetConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyVpcEndpointRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && VpcEndpointId.ValueEquals(other.VpcEndpointId)
            && ResetPolicy.ValueEquals(other.ResetPolicy)
            && PolicyDocument.ValueEquals(other.PolicyDocument)
            && AddRouteTableIds.ValueEquals(other.AddRouteTableIds)
            && RemoveRouteTableIds.ValueEquals(other.RemoveRouteTableIds)
            && AddSubnetIds.ValueEquals(other.AddSubnetIds)
            && RemoveSubnetIds.ValueEquals(other.RemoveSubnetIds)
            && AddSecurityGroupIds.ValueEquals(other.AddSecurityGroupIds)
            && RemoveSecurityGroupIds.ValueEquals(other.RemoveSecurityGroupIds)
            && IpAddressType.ValueEquals(other.IpAddressType)
            && DnsOptions.ValueEquals(other.DnsOptions)
            && PrivateDnsEnabled.ValueEquals(other.PrivateDnsEnabled)
            && SubnetConfigurations.ValueEquals(other.SubnetConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(VpcEndpointId);
        hash.AddValue(ResetPolicy);
        hash.AddValue(PolicyDocument);
        hash.AddValue(AddRouteTableIds);
        hash.AddValue(RemoveRouteTableIds);
        hash.AddValue(AddSubnetIds);
        hash.AddValue(RemoveSubnetIds);
        hash.AddValue(AddSecurityGroupIds);
        hash.AddValue(RemoveSecurityGroupIds);
        hash.AddValue(IpAddressType);
        hash.AddValue(DnsOptions);
        hash.AddValue(PrivateDnsEnabled);
        hash.AddValue(SubnetConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
