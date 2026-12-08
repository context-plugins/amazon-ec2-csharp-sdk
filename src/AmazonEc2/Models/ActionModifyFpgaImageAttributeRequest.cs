using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifyFpgaImageAttributeRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyFpgaImageAttribute";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the AFI.
    /// </summary>
    [JsonPropertyName("FpgaImageId")]
    public required string FpgaImageId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attribute")]
    public AttributeVariantNefrlf? Attribute { get; init; }

    /// <summary>
    /// The operation type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationType")]
    public OperationType? OperationType { get; init; }

    /// <summary>
    /// The Amazon Web Services account IDs. This parameter is valid only when modifying the loadPermission attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserIds")]
    public IReadOnlyList<string>? UserIds { get; init; }

    /// <summary>
    /// The user groups. This parameter is valid only when modifying the loadPermission attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserGroups")]
    public IReadOnlyList<string>? UserGroups { get; init; }

    /// <summary>
    /// The product codes. After you add a product code to an AFI, it can't be removed. This parameter is valid only when modifying the productCodes attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductCodes")]
    public IReadOnlyList<string>? ProductCodes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoadPermission")]
    public LoadPermissionModifications? LoadPermission { get; init; }

    /// <summary>
    /// A description for the AFI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A name for the AFI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyFpgaImageAttributeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && FpgaImageId.ValueEquals(other.FpgaImageId)
            && Attribute.ValueEquals(other.Attribute)
            && OperationType.ValueEquals(other.OperationType)
            && UserIds.ValueEquals(other.UserIds)
            && UserGroups.ValueEquals(other.UserGroups)
            && ProductCodes.ValueEquals(other.ProductCodes)
            && LoadPermission.ValueEquals(other.LoadPermission)
            && Description.ValueEquals(other.Description)
            && Name.ValueEquals(other.Name)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(FpgaImageId);
        hash.AddValue(Attribute);
        hash.AddValue(OperationType);
        hash.AddValue(UserIds);
        hash.AddValue(UserGroups);
        hash.AddValue(ProductCodes);
        hash.AddValue(LoadPermission);
        hash.AddValue(Description);
        hash.AddValue(Name);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
