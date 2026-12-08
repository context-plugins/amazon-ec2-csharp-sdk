using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ModifyVpcEndpointPayerResponsibilityResult
{
    /// <summary>
    /// The ID of the VPC endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointId")]
    public string? VpcEndpointId { get; init; }

    /// <summary>
    /// The payer responsibility settings for the VPC endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PayerResponsibilities")]
    public IReadOnlyList<PayerResponsibilityEntry>? PayerResponsibilities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyVpcEndpointPayerResponsibilityResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcEndpointId.ValueEquals(other.VpcEndpointId)
            && PayerResponsibilities.ValueEquals(other.PayerResponsibilities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcEndpointId);
        hash.AddValue(PayerResponsibilities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
