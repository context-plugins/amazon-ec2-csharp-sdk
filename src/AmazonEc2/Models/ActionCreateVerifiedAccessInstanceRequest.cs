using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCreateVerifiedAccessInstanceRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateVerifiedAccessInstance";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// A description for the Verified Access instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The tags to assign to the Verified Access instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// A unique, case-sensitive token that you provide to ensure idempotency of your modification request. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// Enable or disable support for Federal Information Processing Standards (FIPS) on the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FIPSEnabled")]
    public bool? FipsEnabled { get; init; }

    /// <summary>
    /// The custom subdomain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrEndpointsCustomSubDomain")]
    public string? CidrEndpointsCustomSubDomain { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateVerifiedAccessInstanceRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && Description.ValueEquals(other.Description)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && ClientToken.ValueEquals(other.ClientToken)
            && DryRun.ValueEquals(other.DryRun)
            && FipsEnabled.ValueEquals(other.FipsEnabled)
            && CidrEndpointsCustomSubDomain.ValueEquals(other.CidrEndpointsCustomSubDomain)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(Description);
        hash.AddValue(TagSpecifications);
        hash.AddValue(ClientToken);
        hash.AddValue(DryRun);
        hash.AddValue(FipsEnabled);
        hash.AddValue(CidrEndpointsCustomSubDomain);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
