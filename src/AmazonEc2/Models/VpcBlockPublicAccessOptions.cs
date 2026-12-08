using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record VpcBlockPublicAccessOptions
{
    /// <summary>
    /// An Amazon Web Services account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwsAccountId")]
    public string? AwsAccountId { get; init; }

    /// <summary>
    /// An Amazon Web Services Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwsRegion")]
    public string? AwsRegion { get; init; }

    /// <summary>
    /// The current state of VPC BPA.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateVpcBlockPublicAccessOptions? State { get; init; }

    /// <summary>
    /// The current mode of VPC BPA. off: VPC BPA is not enabled and traffic is allowed to and from internet gateways and egress-only internet gateways in this Region. block-bidirectional: Block all traffic to and from internet gateways and egress-only internet gateways in this Region (except for excluded VPCs and subnets). block-ingress: Block all internet traffic to the VPCs in this Region (except for VPCs or subnets which are excluded). Only traffic to and from NAT gateways and egress-only internet gateways is allowed because these gateways only allow outbound connections to be established.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InternetGatewayBlockMode")]
    public InternetGatewayBlockModeVpcBlockPublicAccessOptions? InternetGatewayBlockMode { get; init; }

    /// <summary>
    /// The reason for the current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// The last time the VPC BPA mode was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdateTimestamp")]
    public DateTimeOffset? LastUpdateTimestamp { get; init; }

    /// <summary>
    /// The entity that manages the state of VPC BPA. Possible values include: account - The state is managed by the account. declarative-policy - The state is managed by a declarative policy and can't be modified by the account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedBy")]
    public ManagedByVpcBlockPublicAccessOptions? ManagedBy { get; init; }

    /// <summary>
    /// Determines if exclusions are allowed. If you have enabled VPC BPA at the Organization level, exclusions may be not-allowed. Otherwise, they are allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExclusionsAllowed")]
    public ExclusionsAllowed? ExclusionsAllowed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
