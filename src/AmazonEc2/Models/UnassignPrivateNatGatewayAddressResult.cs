using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record UnassignPrivateNatGatewayAddressResult
{
    /// <summary>
    /// The ID of the NAT gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewayId")]
    public string? NatGatewayId { get; init; }

    /// <summary>
    /// Information about the NAT gateway IP addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewayAddresses")]
    public IReadOnlyList<NatGatewayAddressAmazonElasticComputeCloudOperationsApi>? NatGatewayAddresses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UnassignPrivateNatGatewayAddressResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NatGatewayId.ValueEquals(other.NatGatewayId)
            && NatGatewayAddresses.ValueEquals(other.NatGatewayAddresses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NatGatewayId);
        hash.AddValue(NatGatewayAddresses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
