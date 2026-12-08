using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record FpgaImageAttribute
{
    /// <summary>
    /// The ID of the AFI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FpgaImageId")]
    public string? FpgaImageId { get; init; }

    /// <summary>
    /// The name of the AFI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the AFI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The load permissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoadPermissions")]
    public IReadOnlyList<LoadPermission>? LoadPermissions { get; init; }

    /// <summary>
    /// The product codes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductCodes")]
    public IReadOnlyList<ProductCode>? ProductCodes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FpgaImageAttribute? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FpgaImageId.ValueEquals(other.FpgaImageId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && LoadPermissions.ValueEquals(other.LoadPermissions)
            && ProductCodes.ValueEquals(other.ProductCodes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FpgaImageId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(LoadPermissions);
        hash.AddValue(ProductCodes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
