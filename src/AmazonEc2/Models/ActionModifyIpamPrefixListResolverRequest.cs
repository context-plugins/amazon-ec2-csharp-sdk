using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionModifyIpamPrefixListResolverRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyIpamPrefixListResolver";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// A check for whether you have the required permissions for the action without actually making the request and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the IPAM prefix list resolver to modify.
    /// </summary>
    [JsonPropertyName("IpamPrefixListResolverId")]
    public required string IpamPrefixListResolverId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A new description for the IPAM prefix list resolver.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The updated CIDR selection rules for the resolver. These rules replace the existing rules entirely.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rules")]
    public IReadOnlyList<IpamPrefixListResolverRuleRequest>? Rules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyIpamPrefixListResolverRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && IpamPrefixListResolverId.ValueEquals(other.IpamPrefixListResolverId)
            && Description.ValueEquals(other.Description)
            && Rules.ValueEquals(other.Rules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(IpamPrefixListResolverId);
        hash.AddValue(Description);
        hash.AddValue(Rules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
