using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ImageCriterionRequest
{
    /// <summary>
    /// The image providers whose images are allowed. Possible values: amazon: Allow AMIs created by Amazon or verified providers. aws-marketplace: Allow AMIs created by verified providers in the Amazon Web Services Marketplace. aws-backup-vault: Allow AMIs created by Amazon Web Services Backup. 12-digit account ID: Allow AMIs created by the specified accounts. One or more account IDs can be specified. none: Allow AMIs created by your own account only. When none is specified, no other values can be specified. Maximum: 200 values
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageProviders")]
    public IReadOnlyList<string>? ImageProviders { get; init; }

    /// <summary>
    /// The Amazon Web Services Marketplace product codes for allowed images. Length: 1-25 characters Valid characters: Letters (A–Z, a–z) and numbers (0–9) Maximum: 50 values
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MarketplaceProductCodes")]
    public IReadOnlyList<string>? MarketplaceProductCodes { get; init; }

    /// <summary>
    /// The names of allowed images. Names can include wildcards (? and *). Length: 1–128 characters. With ?, the minimum is 3 characters. Valid characters: Letters: A–Z, a–z Numbers: 0–9 Special characters: ( ) [ ] . / - ' @ _ * ? Spaces Maximum: 50 values
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageNames")]
    public IReadOnlyList<string>? ImageNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeprecationTimeCondition")]
    public DeprecationTimeConditionRequest? DeprecationTimeCondition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationDateCondition")]
    public CreationDateConditionRequest? CreationDateCondition { get; init; }

    /// <summary>
    /// The watermark criteria that an AMI must match to be allowed. An AMI is allowed if it carries at least one watermark that satisfies an ImageWatermarkFilter. A watermark satisfies a filter when all specified fields in the ImageWatermarkFilter match the corresponding values on the watermark of the AMI. Maximum: 50 values
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageWatermarks")]
    public IReadOnlyList<ImageWatermarkFilterRequest>? ImageWatermarks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanResultCondition")]
    public ScanResultConditionRequest? ScanResultCondition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ImageCriterionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ImageProviders.ValueEquals(other.ImageProviders)
            && MarketplaceProductCodes.ValueEquals(other.MarketplaceProductCodes)
            && ImageNames.ValueEquals(other.ImageNames)
            && DeprecationTimeCondition.ValueEquals(other.DeprecationTimeCondition)
            && CreationDateCondition.ValueEquals(other.CreationDateCondition)
            && ImageWatermarks.ValueEquals(other.ImageWatermarks)
            && ScanResultCondition.ValueEquals(other.ScanResultCondition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ImageProviders);
        hash.AddValue(MarketplaceProductCodes);
        hash.AddValue(ImageNames);
        hash.AddValue(DeprecationTimeCondition);
        hash.AddValue(CreationDateCondition);
        hash.AddValue(ImageWatermarks);
        hash.AddValue(ScanResultCondition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
