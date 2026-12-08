using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record SecurityGroupRuleUpdate
{
    /// <summary>
    /// The ID of the security group rule.
    /// </summary>
    [JsonPropertyName("SecurityGroupRuleId")]
    public required string SecurityGroupRuleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupRule")]
    public SecurityGroupRuleRequest? SecurityGroupRule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
