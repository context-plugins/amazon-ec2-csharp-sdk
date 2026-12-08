using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record FpgaImage
{
    /// <summary>
    /// The FPGA image identifier (AFI ID).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FpgaImageId")]
    public string? FpgaImageId { get; init; }

    /// <summary>
    /// The global FPGA image identifier (AGFI ID).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FpgaImageGlobalId")]
    public string? FpgaImageGlobalId { get; init; }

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
    /// The version of the Amazon Web Services Shell that was used to create the bitstream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShellVersion")]
    public string? ShellVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PciId")]
    public PciId? PciId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public FpgaImageState? State { get; init; }

    /// <summary>
    /// The date and time the AFI was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTime")]
    public DateTimeOffset? CreateTime { get; init; }

    /// <summary>
    /// The time of the most recent update to the AFI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateTime")]
    public DateTimeOffset? UpdateTime { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the AFI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The alias of the AFI owner. Possible values include self, amazon, and aws-marketplace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerAlias")]
    public string? OwnerAlias { get; init; }

    /// <summary>
    /// The product codes for the AFI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductCodes")]
    public IReadOnlyList<ProductCode>? ProductCodes { get; init; }

    /// <summary>
    /// Any tags assigned to the AFI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Indicates whether the AFI is public.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Public")]
    public bool? Public { get; init; }

    /// <summary>
    /// Indicates whether data retention support is enabled for the AFI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataRetentionSupport")]
    public bool? DataRetentionSupport { get; init; }

    /// <summary>
    /// The instance types supported by the AFI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTypes")]
    public IReadOnlyList<string>? InstanceTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FpgaImage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FpgaImageId.ValueEquals(other.FpgaImageId)
            && FpgaImageGlobalId.ValueEquals(other.FpgaImageGlobalId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ShellVersion.ValueEquals(other.ShellVersion)
            && PciId.ValueEquals(other.PciId)
            && State.ValueEquals(other.State)
            && CreateTime.ValueEquals(other.CreateTime)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && OwnerId.ValueEquals(other.OwnerId)
            && OwnerAlias.ValueEquals(other.OwnerAlias)
            && ProductCodes.ValueEquals(other.ProductCodes)
            && Tags.ValueEquals(other.Tags)
            && Public.ValueEquals(other.Public)
            && DataRetentionSupport.ValueEquals(other.DataRetentionSupport)
            && InstanceTypes.ValueEquals(other.InstanceTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FpgaImageId);
        hash.AddValue(FpgaImageGlobalId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(ShellVersion);
        hash.AddValue(PciId);
        hash.AddValue(State);
        hash.AddValue(CreateTime);
        hash.AddValue(UpdateTime);
        hash.AddValue(OwnerId);
        hash.AddValue(OwnerAlias);
        hash.AddValue(ProductCodes);
        hash.AddValue(Tags);
        hash.AddValue(Public);
        hash.AddValue(DataRetentionSupport);
        hash.AddValue(InstanceTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
