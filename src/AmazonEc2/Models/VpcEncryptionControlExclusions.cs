using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VpcEncryptionControlExclusions
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InternetGateway")]
    public VpcEncryptionControlExclusion? InternetGateway { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EgressOnlyInternetGateway")]
    public VpcEncryptionControlExclusion? EgressOnlyInternetGateway { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGateway")]
    public VpcEncryptionControlExclusion? NatGateway { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VirtualPrivateGateway")]
    public VpcEncryptionControlExclusion? VirtualPrivateGateway { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcPeering")]
    public VpcEncryptionControlExclusion? VpcPeering { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Lambda")]
    public VpcEncryptionControlExclusion? Lambda { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcLattice")]
    public VpcEncryptionControlExclusion? VpcLattice { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticFileSystem")]
    public VpcEncryptionControlExclusion? ElasticFileSystem { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
