using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCreateRouteRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateRoute";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of a prefix list used for the destination match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPrefixListId")]
    public string? DestinationPrefixListId { get; init; }

    /// <summary>
    /// The ID of a VPC endpoint. Supported for Gateway Load Balancer endpoints only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointId")]
    public string? VpcEndpointId { get; init; }

    /// <summary>
    /// The ID of a transit gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayId")]
    public string? TransitGatewayId { get; init; }

    /// <summary>
    /// The ID of the local gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayId")]
    public string? LocalGatewayId { get; init; }

    /// <summary>
    /// The ID of the carrier gateway. You can only use this option when the VPC contains a subnet which is associated with a Wavelength Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CarrierGatewayId")]
    public string? CarrierGatewayId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkArn")]
    public string? CoreNetworkArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the ODB network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OdbNetworkArn")]
    public string? OdbNetworkArn { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the route table for the route.
    /// </summary>
    [JsonPropertyName("RouteTableId")]
    public required string RouteTableId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IPv4 CIDR address block used for the destination match. Routing decisions are based on the most specific match. We modify the specified CIDR block to its canonical form; for example, if you specify 100.68.0.18/18, we modify it to 100.68.0.0/18.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationCidrBlock")]
    public string? DestinationCidrBlock { get; init; }

    /// <summary>
    /// The ID of an internet gateway or virtual private gateway attached to your VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GatewayId")]
    public string? GatewayId { get; init; }

    /// <summary>
    /// The IPv6 CIDR block used for the destination match. Routing decisions are based on the most specific match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationIpv6CidrBlock")]
    public string? DestinationIpv6CidrBlock { get; init; }

    /// <summary>
    /// [IPv6 traffic only] The ID of an egress-only internet gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EgressOnlyInternetGatewayId")]
    public string? EgressOnlyInternetGatewayId { get; init; }

    /// <summary>
    /// The ID of a NAT instance in your VPC. The operation fails if you specify an instance ID unless exactly one network interface is attached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The ID of a network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceId")]
    public string? NetworkInterfaceId { get; init; }

    /// <summary>
    /// The ID of a VPC peering connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcPeeringConnectionId")]
    public string? VpcPeeringConnectionId { get; init; }

    /// <summary>
    /// [IPv4 traffic only] The ID of a NAT gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewayId")]
    public string? NatGatewayId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
