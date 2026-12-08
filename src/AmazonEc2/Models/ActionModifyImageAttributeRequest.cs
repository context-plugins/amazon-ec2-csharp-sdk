using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifyImageAttributeRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyImageAttribute";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The name of the attribute to modify. Valid values: description | imdsSupport | launchPermission
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attribute")]
    public string? Attribute { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public AttributeValue? Description { get; init; }

    /// <summary>
    /// The ID of the AMI.
    /// </summary>
    [JsonPropertyName("ImageId")]
    public required string ImageId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchPermission")]
    public LaunchPermissionModifications? LaunchPermission { get; init; }

    /// <summary>
    /// The operation type. This parameter can be used only when the Attribute parameter is launchPermission.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationType")]
    public OperationTypeAmazonElasticComputeCloudImageAttributeApi? OperationType { get; init; }

    /// <summary>
    /// Not supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductCodes")]
    public IReadOnlyList<string>? ProductCodes { get; init; }

    /// <summary>
    /// The user groups. This parameter can be used only when the Attribute parameter is launchPermission.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserGroups")]
    public IReadOnlyList<string>? UserGroups { get; init; }

    /// <summary>
    /// The Amazon Web Services account IDs. This parameter can be used only when the Attribute parameter is launchPermission.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserIds")]
    public IReadOnlyList<string>? UserIds { get; init; }

    /// <summary>
    /// The value of the attribute being modified. This parameter can be used only when the Attribute parameter is description or imdsSupport.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Value")]
    public string? Value { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an organization. This parameter can be used only when the Attribute parameter is launchPermission.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationArns")]
    public IReadOnlyList<string>? OrganizationArns { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an organizational unit (OU). This parameter can be used only when the Attribute parameter is launchPermission.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationalUnitArns")]
    public IReadOnlyList<string>? OrganizationalUnitArns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImdsSupport")]
    public AttributeValue? ImdsSupport { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyImageAttributeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && Attribute.ValueEquals(other.Attribute)
            && Description.ValueEquals(other.Description)
            && ImageId.ValueEquals(other.ImageId)
            && LaunchPermission.ValueEquals(other.LaunchPermission)
            && OperationType.ValueEquals(other.OperationType)
            && ProductCodes.ValueEquals(other.ProductCodes)
            && UserGroups.ValueEquals(other.UserGroups)
            && UserIds.ValueEquals(other.UserIds)
            && Value.ValueEquals(other.Value)
            && OrganizationArns.ValueEquals(other.OrganizationArns)
            && OrganizationalUnitArns.ValueEquals(other.OrganizationalUnitArns)
            && ImdsSupport.ValueEquals(other.ImdsSupport)
            && DryRun.ValueEquals(other.DryRun)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(Attribute);
        hash.AddValue(Description);
        hash.AddValue(ImageId);
        hash.AddValue(LaunchPermission);
        hash.AddValue(OperationType);
        hash.AddValue(ProductCodes);
        hash.AddValue(UserGroups);
        hash.AddValue(UserIds);
        hash.AddValue(Value);
        hash.AddValue(OrganizationArns);
        hash.AddValue(OrganizationalUnitArns);
        hash.AddValue(ImdsSupport);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
