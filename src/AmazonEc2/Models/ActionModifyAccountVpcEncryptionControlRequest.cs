using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifyAccountVpcEncryptionControlRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyAccountVpcEncryptionControl";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The encryption mode for the account encryption control configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Mode")]
    public ModeVariantGpfqsh? Mode { get; init; }

    /// <summary>
    /// Specifies whether to exclude internet gateway resource from account-level encryption enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InternetGateway")]
    public InternetGatewayEnable? InternetGateway { get; init; }

    /// <summary>
    /// Specifies whether to exclude egress-only internet gateway resource from account-level encryption enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EgressOnlyInternetGateway")]
    public EgressOnlyInternetGatewayEnable? EgressOnlyInternetGateway { get; init; }

    /// <summary>
    /// Specifies whether to exclude NAT gateway resource from account-level encryption enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGateway")]
    public NatGatewayEnable? NatGateway { get; init; }

    /// <summary>
    /// Specifies whether to exclude virtual private gateway resource from account-level encryption enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VirtualPrivateGateway")]
    public VirtualPrivateGatewayEnable? VirtualPrivateGateway { get; init; }

    /// <summary>
    /// Specifies whether to exclude VPC peering connection resource from account-level encryption enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcPeering")]
    public VpcPeeringEnable? VpcPeering { get; init; }

    /// <summary>
    /// Specifies whether to exclude Lambda service from account-level encryption enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Lambda")]
    public LambdaEnable? Lambda { get; init; }

    /// <summary>
    /// Specifies whether to exclude VPC Lattice service from account-level encryption enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcLattice")]
    public VpcLatticeEnable? VpcLattice { get; init; }

    /// <summary>
    /// Specifies whether to exclude Elastic File System service from account-level encryption enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticFileSystem")]
    public ElasticFileSystemEnable? ElasticFileSystem { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
