using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionDeleteNetworkAclEntryRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DeleteNetworkAclEntry";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the network ACL.
    /// </summary>
    [JsonPropertyName("NetworkAclId")]
    public required string NetworkAclId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The rule number of the entry to delete.
    /// </summary>
    [JsonPropertyName("RuleNumber")]
    public required int RuleNumber { get; init; }

    /// <summary>
    /// Indicates whether the rule is an egress rule.
    /// </summary>
    [JsonPropertyName("Egress")]
    public required bool Egress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
