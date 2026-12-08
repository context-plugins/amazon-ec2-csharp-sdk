using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ModifyVpcEndpointServicePermissionsResult
{
    /// <summary>
    /// Information about the added principals.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddedPrincipals")]
    public IReadOnlyList<AddedPrincipal>? AddedPrincipals { get; init; }

    /// <summary>
    /// Returns true if the request succeeds; otherwise, it returns an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnValue")]
    public bool? ReturnValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyVpcEndpointServicePermissionsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddedPrincipals.ValueEquals(other.AddedPrincipals)
            && ReturnValue.ValueEquals(other.ReturnValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddedPrincipals);
        hash.AddValue(ReturnValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
