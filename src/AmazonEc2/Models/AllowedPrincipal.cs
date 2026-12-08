using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record AllowedPrincipal
{
    /// <summary>
    /// The type of principal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrincipalType")]
    public PrincipalType? PrincipalType { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the principal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Principal")]
    public string? Principal { get; init; }

    /// <summary>
    /// The ID of the service permission.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServicePermissionId")]
    public string? ServicePermissionId { get; init; }

    /// <summary>
    /// The tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ID of the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceId")]
    public string? ServiceId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AllowedPrincipal? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PrincipalType.ValueEquals(other.PrincipalType)
            && Principal.ValueEquals(other.Principal)
            && ServicePermissionId.ValueEquals(other.ServicePermissionId)
            && Tags.ValueEquals(other.Tags)
            && ServiceId.ValueEquals(other.ServiceId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PrincipalType);
        hash.AddValue(Principal);
        hash.AddValue(ServicePermissionId);
        hash.AddValue(Tags);
        hash.AddValue(ServiceId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
