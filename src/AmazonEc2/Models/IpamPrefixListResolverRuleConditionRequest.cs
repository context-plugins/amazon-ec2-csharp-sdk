using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamPrefixListResolverRuleConditionRequest
{
    /// <summary>
    /// The operation to perform when evaluating this condition.
    /// </summary>
    [JsonPropertyName("Operation")]
    public required Operation Operation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the IPAM pool to match against. This condition selects CIDRs that belong to the specified IPAM pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPoolId")]
    public string? IpamPoolId { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services resource to match against. This condition selects CIDRs associated with the specified resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceId")]
    public string? ResourceId { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID that owns the resources to match against. This condition selects CIDRs from resources owned by the specified account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceOwner")]
    public string? ResourceOwner { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where the resources are located. This condition selects CIDRs from resources in the specified Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceRegion")]
    public string? ResourceRegion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTag")]
    public RequestIpamResourceTag? ResourceTag { get; init; }

    /// <summary>
    /// A CIDR block to match against. This condition selects CIDRs that fall within or match the specified CIDR range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cidr")]
    public string? Cidr { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
