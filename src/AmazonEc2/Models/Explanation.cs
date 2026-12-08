using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record Explanation
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Acl")]
    public AnalysisComponent? Acl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AclRule")]
    public AnalysisAclRule? AclRule { get; init; }

    /// <summary>
    /// The IPv4 address, in CIDR notation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Address")]
    public string? Address { get; init; }

    /// <summary>
    /// The IPv4 addresses, in CIDR notation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Addresses")]
    public IReadOnlyList<string>? Addresses { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachedTo")]
    public AnalysisComponent? AttachedTo { get; init; }

    /// <summary>
    /// The Availability Zones.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    /// <summary>
    /// The IDs of the Availability Zones.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneIds")]
    public IReadOnlyList<string>? AvailabilityZoneIds { get; init; }

    /// <summary>
    /// The CIDR ranges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cidrs")]
    public IReadOnlyList<string>? Cidrs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Component")]
    public AnalysisComponent? Component { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerGateway")]
    public AnalysisComponent? CustomerGateway { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destination")]
    public AnalysisComponent? Destination { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationVpc")]
    public AnalysisComponent? DestinationVpc { get; init; }

    /// <summary>
    /// The direction. The following are the possible values: egress ingress
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Direction")]
    public string? Direction { get; init; }

    /// <summary>
    /// The explanation code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExplanationCode")]
    public string? ExplanationCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IngressRouteTable")]
    public AnalysisComponent? IngressRouteTable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InternetGateway")]
    public AnalysisComponent? InternetGateway { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoadBalancerArn")]
    public string? LoadBalancerArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassicLoadBalancerListener")]
    public AnalysisLoadBalancerListener? ClassicLoadBalancerListener { get; init; }

    /// <summary>
    /// The listener port of the load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoadBalancerListenerPort")]
    public int? LoadBalancerListenerPort { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoadBalancerTarget")]
    public AnalysisLoadBalancerTarget? LoadBalancerTarget { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoadBalancerTargetGroup")]
    public AnalysisComponent? LoadBalancerTargetGroup { get; init; }

    /// <summary>
    /// The target groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoadBalancerTargetGroups")]
    public IReadOnlyList<AnalysisComponent>? LoadBalancerTargetGroups { get; init; }

    /// <summary>
    /// The target port.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoadBalancerTargetPort")]
    public int? LoadBalancerTargetPort { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticLoadBalancerListener")]
    public AnalysisComponent? ElasticLoadBalancerListener { get; init; }

    /// <summary>
    /// The missing component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MissingComponent")]
    public string? MissingComponent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGateway")]
    public AnalysisComponent? NatGateway { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterface")]
    public AnalysisComponent? NetworkInterface { get; init; }

    /// <summary>
    /// The packet field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PacketField")]
    public string? PacketField { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcPeeringConnection")]
    public AnalysisComponent? VpcPeeringConnection { get; init; }

    /// <summary>
    /// The port.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// The port ranges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PortRanges")]
    public IReadOnlyList<PortRange>? PortRanges { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixList")]
    public AnalysisComponent? PrefixList { get; init; }

    /// <summary>
    /// The protocols.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocols")]
    public IReadOnlyList<string>? Protocols { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableRoute")]
    public AnalysisRouteTableRoute? RouteTableRoute { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTable")]
    public AnalysisComponent? RouteTable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroup")]
    public AnalysisComponent? SecurityGroup { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupRule")]
    public AnalysisSecurityGroupRule? SecurityGroupRule { get; init; }

    /// <summary>
    /// The security groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroups")]
    public IReadOnlyList<AnalysisComponent>? SecurityGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceVpc")]
    public AnalysisComponent? SourceVpc { get; init; }

    /// <summary>
    /// The state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subnet")]
    public AnalysisComponent? Subnet { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetRouteTable")]
    public AnalysisComponent? SubnetRouteTable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Vpc")]
    public AnalysisComponent? Vpc { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpoint")]
    public AnalysisComponent? VpcEndpoint { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpnConnection")]
    public AnalysisComponent? VpnConnection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpnGateway")]
    public AnalysisComponent? VpnGateway { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGateway")]
    public AnalysisComponent? TransitGateway { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayRouteTable")]
    public AnalysisComponent? TransitGatewayRouteTable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayRouteTableRoute")]
    public TransitGatewayRouteTableRoute? TransitGatewayRouteTableRoute { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayPolicyTable")]
    public AnalysisComponent? TransitGatewayPolicyTable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayPolicyTableEntry")]
    public AnalysisTransitGatewayPolicyTableEntry? TransitGatewayPolicyTableEntry { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayAttachment")]
    public AnalysisComponent? TransitGatewayAttachment { get; init; }

    /// <summary>
    /// The Amazon Web Services account for the component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComponentAccount")]
    public string? ComponentAccount { get; init; }

    /// <summary>
    /// The Region for the component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComponentRegion")]
    public string? ComponentRegion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallStatelessRule")]
    public FirewallStatelessRule? FirewallStatelessRule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallStatefulRule")]
    public FirewallStatefulRule? FirewallStatefulRule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Explanation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Acl.ValueEquals(other.Acl)
            && AclRule.ValueEquals(other.AclRule)
            && Address.ValueEquals(other.Address)
            && Addresses.ValueEquals(other.Addresses)
            && AttachedTo.ValueEquals(other.AttachedTo)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && AvailabilityZoneIds.ValueEquals(other.AvailabilityZoneIds)
            && Cidrs.ValueEquals(other.Cidrs)
            && Component.ValueEquals(other.Component)
            && CustomerGateway.ValueEquals(other.CustomerGateway)
            && Destination.ValueEquals(other.Destination)
            && DestinationVpc.ValueEquals(other.DestinationVpc)
            && Direction.ValueEquals(other.Direction)
            && ExplanationCode.ValueEquals(other.ExplanationCode)
            && IngressRouteTable.ValueEquals(other.IngressRouteTable)
            && InternetGateway.ValueEquals(other.InternetGateway)
            && LoadBalancerArn.ValueEquals(other.LoadBalancerArn)
            && ClassicLoadBalancerListener.ValueEquals(other.ClassicLoadBalancerListener)
            && LoadBalancerListenerPort.ValueEquals(other.LoadBalancerListenerPort)
            && LoadBalancerTarget.ValueEquals(other.LoadBalancerTarget)
            && LoadBalancerTargetGroup.ValueEquals(other.LoadBalancerTargetGroup)
            && LoadBalancerTargetGroups.ValueEquals(other.LoadBalancerTargetGroups)
            && LoadBalancerTargetPort.ValueEquals(other.LoadBalancerTargetPort)
            && ElasticLoadBalancerListener.ValueEquals(other.ElasticLoadBalancerListener)
            && MissingComponent.ValueEquals(other.MissingComponent)
            && NatGateway.ValueEquals(other.NatGateway)
            && NetworkInterface.ValueEquals(other.NetworkInterface)
            && PacketField.ValueEquals(other.PacketField)
            && VpcPeeringConnection.ValueEquals(other.VpcPeeringConnection)
            && Port.ValueEquals(other.Port)
            && PortRanges.ValueEquals(other.PortRanges)
            && PrefixList.ValueEquals(other.PrefixList)
            && Protocols.ValueEquals(other.Protocols)
            && RouteTableRoute.ValueEquals(other.RouteTableRoute)
            && RouteTable.ValueEquals(other.RouteTable)
            && SecurityGroup.ValueEquals(other.SecurityGroup)
            && SecurityGroupRule.ValueEquals(other.SecurityGroupRule)
            && SecurityGroups.ValueEquals(other.SecurityGroups)
            && SourceVpc.ValueEquals(other.SourceVpc)
            && State.ValueEquals(other.State)
            && Subnet.ValueEquals(other.Subnet)
            && SubnetRouteTable.ValueEquals(other.SubnetRouteTable)
            && Vpc.ValueEquals(other.Vpc)
            && VpcEndpoint.ValueEquals(other.VpcEndpoint)
            && VpnConnection.ValueEquals(other.VpnConnection)
            && VpnGateway.ValueEquals(other.VpnGateway)
            && TransitGateway.ValueEquals(other.TransitGateway)
            && TransitGatewayRouteTable.ValueEquals(other.TransitGatewayRouteTable)
            && TransitGatewayRouteTableRoute.ValueEquals(other.TransitGatewayRouteTableRoute)
            && TransitGatewayPolicyTable.ValueEquals(other.TransitGatewayPolicyTable)
            && TransitGatewayPolicyTableEntry.ValueEquals(other.TransitGatewayPolicyTableEntry)
            && TransitGatewayAttachment.ValueEquals(other.TransitGatewayAttachment)
            && ComponentAccount.ValueEquals(other.ComponentAccount)
            && ComponentRegion.ValueEquals(other.ComponentRegion)
            && FirewallStatelessRule.ValueEquals(other.FirewallStatelessRule)
            && FirewallStatefulRule.ValueEquals(other.FirewallStatefulRule)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Acl);
        hash.AddValue(AclRule);
        hash.AddValue(Address);
        hash.AddValue(Addresses);
        hash.AddValue(AttachedTo);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(AvailabilityZoneIds);
        hash.AddValue(Cidrs);
        hash.AddValue(Component);
        hash.AddValue(CustomerGateway);
        hash.AddValue(Destination);
        hash.AddValue(DestinationVpc);
        hash.AddValue(Direction);
        hash.AddValue(ExplanationCode);
        hash.AddValue(IngressRouteTable);
        hash.AddValue(InternetGateway);
        hash.AddValue(LoadBalancerArn);
        hash.AddValue(ClassicLoadBalancerListener);
        hash.AddValue(LoadBalancerListenerPort);
        hash.AddValue(LoadBalancerTarget);
        hash.AddValue(LoadBalancerTargetGroup);
        hash.AddValue(LoadBalancerTargetGroups);
        hash.AddValue(LoadBalancerTargetPort);
        hash.AddValue(ElasticLoadBalancerListener);
        hash.AddValue(MissingComponent);
        hash.AddValue(NatGateway);
        hash.AddValue(NetworkInterface);
        hash.AddValue(PacketField);
        hash.AddValue(VpcPeeringConnection);
        hash.AddValue(Port);
        hash.AddValue(PortRanges);
        hash.AddValue(PrefixList);
        hash.AddValue(Protocols);
        hash.AddValue(RouteTableRoute);
        hash.AddValue(RouteTable);
        hash.AddValue(SecurityGroup);
        hash.AddValue(SecurityGroupRule);
        hash.AddValue(SecurityGroups);
        hash.AddValue(SourceVpc);
        hash.AddValue(State);
        hash.AddValue(Subnet);
        hash.AddValue(SubnetRouteTable);
        hash.AddValue(Vpc);
        hash.AddValue(VpcEndpoint);
        hash.AddValue(VpnConnection);
        hash.AddValue(VpnGateway);
        hash.AddValue(TransitGateway);
        hash.AddValue(TransitGatewayRouteTable);
        hash.AddValue(TransitGatewayRouteTableRoute);
        hash.AddValue(TransitGatewayPolicyTable);
        hash.AddValue(TransitGatewayPolicyTableEntry);
        hash.AddValue(TransitGatewayAttachment);
        hash.AddValue(ComponentAccount);
        hash.AddValue(ComponentRegion);
        hash.AddValue(FirewallStatelessRule);
        hash.AddValue(FirewallStatefulRule);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
