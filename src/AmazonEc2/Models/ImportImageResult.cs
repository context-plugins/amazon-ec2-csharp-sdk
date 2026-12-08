using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ImportImageResult
{
    /// <summary>
    /// The architecture of the virtual machine.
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
    /// Indicates whether the AMI is encrypted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encrypted")]
    public bool? Encrypted { get; init; }

    /// <summary>
    /// The target hypervisor of the import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Hypervisor")]
    public string? Hypervisor { get; init; }

    /// <summary>
    /// The ID of the Amazon Machine Image (AMI) created by the import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageId")]
    public string? ImageId { get; init; }

    /// <summary>
    /// The task ID of the import image task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportTaskId")]
    public string? ImportTaskId { get; init; }

    /// <summary>
    /// The identifier for the symmetric KMS key that was used to create the encrypted AMI.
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
    /// The operating system of the virtual machine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Platform")]
    public string? Platform { get; init; }

    /// <summary>
    /// The progress of the task.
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
    /// A brief status of the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// A detailed status message of the import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The ARNs of the license configurations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LicenseSpecifications")]
    public IReadOnlyList<ImportImageLicenseConfigurationResponse>? LicenseSpecifications { get; init; }

    /// <summary>
    /// Any tags assigned to the import image task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The usage operation value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsageOperation")]
    public string? UsageOperation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ImportImageResult? other)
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
            && LicenseSpecifications.ValueEquals(other.LicenseSpecifications)
            && Tags.ValueEquals(other.Tags)
            && UsageOperation.ValueEquals(other.UsageOperation)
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
        hash.AddValue(LicenseSpecifications);
        hash.AddValue(Tags);
        hash.AddValue(UsageOperation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
