using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ImportImageTask
{
    /// <summary>
    /// The architecture of the virtual machine. Valid values: i386 | x86_64 | arm64
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Architecture")]
    public string? Architecture { get; init; }

    /// <summary>
    /// A description of the import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Indicates whether the image is encrypted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encrypted")]
    public bool? Encrypted { get; init; }

    /// <summary>
    /// The target hypervisor for the import task. Valid values: xen
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Hypervisor")]
    public string? Hypervisor { get; init; }

    /// <summary>
    /// The ID of the Amazon Machine Image (AMI) of the imported virtual machine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageId")]
    public string? ImageId { get; init; }

    /// <summary>
    /// The ID of the import image task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportTaskId")]
    public string? ImportTaskId { get; init; }

    /// <summary>
    /// The identifier for the KMS key that was used to create the encrypted image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// The license type of the virtual machine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LicenseType")]
    public string? LicenseType { get; init; }

    /// <summary>
    /// The description string for the import image task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Platform")]
    public string? Platform { get; init; }

    /// <summary>
    /// The percentage of progress of the import image task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Progress")]
    public string? Progress { get; init; }

    /// <summary>
    /// Information about the snapshots.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotDetails")]
    public IReadOnlyList<SnapshotDetail>? SnapshotDetails { get; init; }

    /// <summary>
    /// A brief status for the import image task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// A descriptive status message for the import image task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The tags for the import image task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ARNs of the license configurations that are associated with the import image task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LicenseSpecifications")]
    public IReadOnlyList<ImportImageLicenseConfigurationResponse>? LicenseSpecifications { get; init; }

    /// <summary>
    /// The usage operation value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsageOperation")]
    public string? UsageOperation { get; init; }

    /// <summary>
    /// The boot mode of the virtual machine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootMode")]
    public BootModeAmazonElasticComputeCloudOperationsApi? BootMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ImportImageTask? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Architecture.ValueEquals(other.Architecture)
            && Description.ValueEquals(other.Description)
            && Encrypted.ValueEquals(other.Encrypted)
            && Hypervisor.ValueEquals(other.Hypervisor)
            && ImageId.ValueEquals(other.ImageId)
            && ImportTaskId.ValueEquals(other.ImportTaskId)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && LicenseType.ValueEquals(other.LicenseType)
            && Platform.ValueEquals(other.Platform)
            && Progress.ValueEquals(other.Progress)
            && SnapshotDetails.ValueEquals(other.SnapshotDetails)
            && Status.ValueEquals(other.Status)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && Tags.ValueEquals(other.Tags)
            && LicenseSpecifications.ValueEquals(other.LicenseSpecifications)
            && UsageOperation.ValueEquals(other.UsageOperation)
            && BootMode.ValueEquals(other.BootMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Architecture);
        hash.AddValue(Description);
        hash.AddValue(Encrypted);
        hash.AddValue(Hypervisor);
        hash.AddValue(ImageId);
        hash.AddValue(ImportTaskId);
        hash.AddValue(KmsKeyId);
        hash.AddValue(LicenseType);
        hash.AddValue(Platform);
        hash.AddValue(Progress);
        hash.AddValue(SnapshotDetails);
        hash.AddValue(Status);
        hash.AddValue(StatusMessage);
        hash.AddValue(Tags);
        hash.AddValue(LicenseSpecifications);
        hash.AddValue(UsageOperation);
        hash.AddValue(BootMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
