using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionModifyVpcEndpointServiceConfigurationRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyVpcEndpointServiceConfiguration";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the service.
    /// </summary>
    [JsonPropertyName("ServiceId")]
    public required string ServiceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// (Interface endpoint configuration) The private DNS name to assign to the endpoint service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsName")]
    public string? PrivateDnsName { get; init; }

    /// <summary>
    /// (Interface endpoint configuration) Removes the private DNS name of the endpoint service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemovePrivateDnsName")]
    public bool? RemovePrivateDnsName { get; init; }

    /// <summary>
    /// Indicates whether requests to create an endpoint to the service must be accepted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceptanceRequired")]
    public bool? AcceptanceRequired { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of Network Load Balancers to add to the service configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddNetworkLoadBalancerArns")]
    public IReadOnlyList<string>? AddNetworkLoadBalancerArns { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of Network Load Balancers to remove from the service configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveNetworkLoadBalancerArns")]
    public IReadOnlyList<string>? RemoveNetworkLoadBalancerArns { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of Gateway Load Balancers to add to the service configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddGatewayLoadBalancerArns")]
    public IReadOnlyList<string>? AddGatewayLoadBalancerArns { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of Gateway Load Balancers to remove from the service configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveGatewayLoadBalancerArns")]
    public IReadOnlyList<string>? RemoveGatewayLoadBalancerArns { get; init; }

    /// <summary>
    /// The IP address types to add to the service configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddSupportedIpAddressTypes")]
    public IReadOnlyList<string>? AddSupportedIpAddressTypes { get; init; }

    /// <summary>
    /// The IP address types to remove from the service configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveSupportedIpAddressTypes")]
    public IReadOnlyList<string>? RemoveSupportedIpAddressTypes { get; init; }

    /// <summary>
    /// The supported Regions to add to the service configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddSupportedRegions")]
    public IReadOnlyList<string>? AddSupportedRegions { get; init; }

    /// <summary>
    /// The supported Regions to remove from the service configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveSupportedRegions")]
    public IReadOnlyList<string>? RemoveSupportedRegions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyVpcEndpointServiceConfigurationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && ServiceId.ValueEquals(other.ServiceId)
            && PrivateDnsName.ValueEquals(other.PrivateDnsName)
            && RemovePrivateDnsName.ValueEquals(other.RemovePrivateDnsName)
            && AcceptanceRequired.ValueEquals(other.AcceptanceRequired)
            && AddNetworkLoadBalancerArns.ValueEquals(other.AddNetworkLoadBalancerArns)
            && RemoveNetworkLoadBalancerArns.ValueEquals(other.RemoveNetworkLoadBalancerArns)
            && AddGatewayLoadBalancerArns.ValueEquals(other.AddGatewayLoadBalancerArns)
            && RemoveGatewayLoadBalancerArns.ValueEquals(other.RemoveGatewayLoadBalancerArns)
            && AddSupportedIpAddressTypes.ValueEquals(other.AddSupportedIpAddressTypes)
            && RemoveSupportedIpAddressTypes.ValueEquals(other.RemoveSupportedIpAddressTypes)
            && AddSupportedRegions.ValueEquals(other.AddSupportedRegions)
            && RemoveSupportedRegions.ValueEquals(other.RemoveSupportedRegions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(ServiceId);
        hash.AddValue(PrivateDnsName);
        hash.AddValue(RemovePrivateDnsName);
        hash.AddValue(AcceptanceRequired);
        hash.AddValue(AddNetworkLoadBalancerArns);
        hash.AddValue(RemoveNetworkLoadBalancerArns);
        hash.AddValue(AddGatewayLoadBalancerArns);
        hash.AddValue(RemoveGatewayLoadBalancerArns);
        hash.AddValue(AddSupportedIpAddressTypes);
        hash.AddValue(RemoveSupportedIpAddressTypes);
        hash.AddValue(AddSupportedRegions);
        hash.AddValue(RemoveSupportedRegions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
