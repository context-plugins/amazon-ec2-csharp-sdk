using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCreateVpcEndpointServiceConfigurationRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateVpcEndpointServiceConfiguration";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// Indicates whether requests from service consumers to create an endpoint to your service must be accepted manually.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceptanceRequired")]
    public bool? AcceptanceRequired { get; init; }

    /// <summary>
    /// (Interface endpoint configuration) The private DNS name to assign to the VPC endpoint service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsName")]
    public string? PrivateDnsName { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the Network Load Balancers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkLoadBalancerArns")]
    public IReadOnlyList<string>? NetworkLoadBalancerArns { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the Gateway Load Balancers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GatewayLoadBalancerArns")]
    public IReadOnlyList<string>? GatewayLoadBalancerArns { get; init; }

    /// <summary>
    /// The supported IP address types. The possible values are ipv4 and ipv6.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedIpAddressTypes")]
    public IReadOnlyList<string>? SupportedIpAddressTypes { get; init; }

    /// <summary>
    /// The Regions from which service consumers can access the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedRegions")]
    public IReadOnlyList<string>? SupportedRegions { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the request. For more information, see How to ensure idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The tags to associate with the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateVpcEndpointServiceConfigurationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && AcceptanceRequired.ValueEquals(other.AcceptanceRequired)
            && PrivateDnsName.ValueEquals(other.PrivateDnsName)
            && NetworkLoadBalancerArns.ValueEquals(other.NetworkLoadBalancerArns)
            && GatewayLoadBalancerArns.ValueEquals(other.GatewayLoadBalancerArns)
            && SupportedIpAddressTypes.ValueEquals(other.SupportedIpAddressTypes)
            && SupportedRegions.ValueEquals(other.SupportedRegions)
            && ClientToken.ValueEquals(other.ClientToken)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(AcceptanceRequired);
        hash.AddValue(PrivateDnsName);
        hash.AddValue(NetworkLoadBalancerArns);
        hash.AddValue(GatewayLoadBalancerArns);
        hash.AddValue(SupportedIpAddressTypes);
        hash.AddValue(SupportedRegions);
        hash.AddValue(ClientToken);
        hash.AddValue(TagSpecifications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
