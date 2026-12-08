using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record AccountVpcEncryptionControlExclusions
{
    /// <summary>
    /// The exclusion configuration for internet gateway resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InternetGateway")]
    public InternetGatewayAmazonElasticComputeCloudOperationsApi? InternetGateway { get; init; }

    /// <summary>
    /// The exclusion configuration for egress-only internet gateway resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EgressOnlyInternetGateway")]
    public EgressOnlyInternetGatewayAmazonElasticComputeCloudOperationsApi? EgressOnlyInternetGateway { get; init; }

    /// <summary>
    /// The exclusion configuration for NAT gateway resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGateway")]
    public NatGatewayAmazonElasticComputeCloudOperationsApi? NatGateway { get; init; }

    /// <summary>
    /// The exclusion configuration for virtual private gateway resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VirtualPrivateGateway")]
    public VirtualPrivateGateway? VirtualPrivateGateway { get; init; }

    /// <summary>
    /// The exclusion configuration for VPC peering connection resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcPeering")]
    public VpcPeering? VpcPeering { get; init; }

    /// <summary>
    /// The exclusion configuration for Lambda service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Lambda")]
    public Lambda? Lambda { get; init; }

    /// <summary>
    /// The exclusion configuration for VPC Lattice service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcLattice")]
    public VpcLattice? VpcLattice { get; init; }

    /// <summary>
    /// The exclusion configuration for Elastic File System service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticFileSystem")]
    public ElasticFileSystem? ElasticFileSystem { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
