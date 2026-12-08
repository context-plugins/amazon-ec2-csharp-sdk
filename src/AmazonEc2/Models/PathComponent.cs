using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record PathComponent
{
    /// <summary>
    /// The sequence number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SequenceNumber")]
    public int? SequenceNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AclRule")]
    public AnalysisAclRule? AclRule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachedTo")]
    public AnalysisComponent? AttachedTo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Component")]
    public AnalysisComponent? Component { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationVpc")]
    public AnalysisComponent? DestinationVpc { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutboundHeader")]
    public AnalysisPacketHeader? OutboundHeader { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InboundHeader")]
    public AnalysisPacketHeader? InboundHeader { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableRoute")]
    public AnalysisRouteTableRoute? RouteTableRoute { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupRule")]
    public AnalysisSecurityGroupRule? SecurityGroupRule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceVpc")]
    public AnalysisComponent? SourceVpc { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subnet")]
    public AnalysisComponent? Subnet { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Vpc")]
    public AnalysisComponent? Vpc { get; init; }

    /// <summary>
    /// The additional details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalDetails")]
    public IReadOnlyList<AdditionalDetail>? AdditionalDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGateway")]
    public AnalysisComponent? TransitGateway { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayRouteTableRoute")]
    public TransitGatewayRouteTableRoute? TransitGatewayRouteTableRoute { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayPolicyTableEntry")]
    public AnalysisTransitGatewayPolicyTableEntry? TransitGatewayPolicyTableEntry { get; init; }

    /// <summary>
    /// The explanation codes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Explanations")]
    public IReadOnlyList<Explanation>? Explanations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticLoadBalancerListener")]
    public AnalysisComponent? ElasticLoadBalancerListener { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallStatelessRule")]
    public FirewallStatelessRule? FirewallStatelessRule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallStatefulRule")]
    public FirewallStatefulRule? FirewallStatefulRule { get; init; }

    /// <summary>
    /// The name of the VPC endpoint service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceName")]
    public string? ServiceName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PathComponent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SequenceNumber.ValueEquals(other.SequenceNumber)
            && AclRule.ValueEquals(other.AclRule)
            && AttachedTo.ValueEquals(other.AttachedTo)
            && Component.ValueEquals(other.Component)
            && DestinationVpc.ValueEquals(other.DestinationVpc)
            && OutboundHeader.ValueEquals(other.OutboundHeader)
            && InboundHeader.ValueEquals(other.InboundHeader)
            && RouteTableRoute.ValueEquals(other.RouteTableRoute)
            && SecurityGroupRule.ValueEquals(other.SecurityGroupRule)
            && SourceVpc.ValueEquals(other.SourceVpc)
            && Subnet.ValueEquals(other.Subnet)
            && Vpc.ValueEquals(other.Vpc)
            && AdditionalDetails.ValueEquals(other.AdditionalDetails)
            && TransitGateway.ValueEquals(other.TransitGateway)
            && TransitGatewayRouteTableRoute.ValueEquals(other.TransitGatewayRouteTableRoute)
            && TransitGatewayPolicyTableEntry.ValueEquals(other.TransitGatewayPolicyTableEntry)
            && Explanations.ValueEquals(other.Explanations)
            && ElasticLoadBalancerListener.ValueEquals(other.ElasticLoadBalancerListener)
            && FirewallStatelessRule.ValueEquals(other.FirewallStatelessRule)
            && FirewallStatefulRule.ValueEquals(other.FirewallStatefulRule)
            && ServiceName.ValueEquals(other.ServiceName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SequenceNumber);
        hash.AddValue(AclRule);
        hash.AddValue(AttachedTo);
        hash.AddValue(Component);
        hash.AddValue(DestinationVpc);
        hash.AddValue(OutboundHeader);
        hash.AddValue(InboundHeader);
        hash.AddValue(RouteTableRoute);
        hash.AddValue(SecurityGroupRule);
        hash.AddValue(SourceVpc);
        hash.AddValue(Subnet);
        hash.AddValue(Vpc);
        hash.AddValue(AdditionalDetails);
        hash.AddValue(TransitGateway);
        hash.AddValue(TransitGatewayRouteTableRoute);
        hash.AddValue(TransitGatewayPolicyTableEntry);
        hash.AddValue(Explanations);
        hash.AddValue(ElasticLoadBalancerListener);
        hash.AddValue(FirewallStatelessRule);
        hash.AddValue(FirewallStatefulRule);
        hash.AddValue(ServiceName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
