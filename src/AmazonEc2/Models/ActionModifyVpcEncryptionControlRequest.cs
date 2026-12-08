using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifyVpcEncryptionControlRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyVpcEncryptionControl";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the VPC Encryption Control resource to modify.
    /// </summary>
    [JsonPropertyName("VpcEncryptionControlId")]
    public required string VpcEncryptionControlId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The encryption mode for the VPC Encryption Control configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Mode")]
    public ModeVpcEncryptionControl? Mode { get; init; }

    /// <summary>
    /// Specifies whether to exclude internet gateway traffic from encryption enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InternetGatewayExclusion")]
    public InternetGatewayExclusion? InternetGatewayExclusion { get; init; }

    /// <summary>
    /// Specifies whether to exclude egress-only internet gateway traffic from encryption enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EgressOnlyInternetGatewayExclusion")]
    public EgressOnlyInternetGatewayExclusion? EgressOnlyInternetGatewayExclusion { get; init; }

    /// <summary>
    /// Specifies whether to exclude NAT gateway traffic from encryption enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewayExclusion")]
    public NatGatewayExclusion? NatGatewayExclusion { get; init; }

    /// <summary>
    /// Specifies whether to exclude virtual private gateway traffic from encryption enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VirtualPrivateGatewayExclusion")]
    public VirtualPrivateGatewayExclusion? VirtualPrivateGatewayExclusion { get; init; }

    /// <summary>
    /// Specifies whether to exclude VPC peering connection traffic from encryption enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcPeeringExclusion")]
    public VpcPeeringExclusion? VpcPeeringExclusion { get; init; }

    /// <summary>
    /// Specifies whether to exclude Lambda function traffic from encryption enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LambdaExclusion")]
    public LambdaExclusion? LambdaExclusion { get; init; }

    /// <summary>
    /// Specifies whether to exclude VPC Lattice traffic from encryption enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcLatticeExclusion")]
    public VpcLatticeExclusion? VpcLatticeExclusion { get; init; }

    /// <summary>
    /// Specifies whether to exclude Elastic File System traffic from encryption enforcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticFileSystemExclusion")]
    public ElasticFileSystemExclusion? ElasticFileSystemExclusion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
