using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AdditionalDetail
{
    /// <summary>
    /// The additional detail code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalDetailType")]
    public string? AdditionalDetailType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Component")]
    public AnalysisComponent? Component { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointService")]
    public AnalysisComponent? VpcEndpointService { get; init; }

    /// <summary>
    /// The rule options.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleOptions")]
    public IReadOnlyList<RuleOption>? RuleOptions { get; init; }

    /// <summary>
    /// The rule group type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleGroupTypePairs")]
    public IReadOnlyList<RuleGroupTypePair>? RuleGroupTypePairs { get; init; }

    /// <summary>
    /// The rule options.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleGroupRuleOptionsPairs")]
    public IReadOnlyList<RuleGroupRuleOptionsPair>? RuleGroupRuleOptionsPairs { get; init; }

    /// <summary>
    /// The name of the VPC endpoint service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceName")]
    public string? ServiceName { get; init; }

    /// <summary>
    /// The load balancers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoadBalancers")]
    public IReadOnlyList<AnalysisComponent>? LoadBalancers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AdditionalDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AdditionalDetailType.ValueEquals(other.AdditionalDetailType)
            && Component.ValueEquals(other.Component)
            && VpcEndpointService.ValueEquals(other.VpcEndpointService)
            && RuleOptions.ValueEquals(other.RuleOptions)
            && RuleGroupTypePairs.ValueEquals(other.RuleGroupTypePairs)
            && RuleGroupRuleOptionsPairs.ValueEquals(other.RuleGroupRuleOptionsPairs)
            && ServiceName.ValueEquals(other.ServiceName)
            && LoadBalancers.ValueEquals(other.LoadBalancers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AdditionalDetailType);
        hash.AddValue(Component);
        hash.AddValue(VpcEndpointService);
        hash.AddValue(RuleOptions);
        hash.AddValue(RuleGroupTypePairs);
        hash.AddValue(RuleGroupRuleOptionsPairs);
        hash.AddValue(ServiceName);
        hash.AddValue(LoadBalancers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
