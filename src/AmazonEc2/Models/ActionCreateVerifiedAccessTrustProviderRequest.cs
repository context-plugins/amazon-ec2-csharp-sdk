using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionCreateVerifiedAccessTrustProviderRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateVerifiedAccessTrustProvider";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The type of trust provider.
    /// </summary>
    [JsonPropertyName("TrustProviderType")]
    public required TrustProviderTypeVariantRzojql TrustProviderType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of user-based trust provider. This parameter is required when the provider type is user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserTrustProviderType")]
    public UserTrustProviderTypeVariantUbzhqm? UserTrustProviderType { get; init; }

    /// <summary>
    /// The type of device-based trust provider. This parameter is required when the provider type is device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceTrustProviderType")]
    public DeviceTrustProviderTypeVariantQbnwoa? DeviceTrustProviderType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OidcOptions")]
    public CreateVerifiedAccessTrustProviderOidcOptions? OidcOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceOptions")]
    public CreateVerifiedAccessTrustProviderDeviceOptions? DeviceOptions { get; init; }

    /// <summary>
    /// The identifier to be used when working with policy rules.
    /// </summary>
    [JsonPropertyName("PolicyReferenceName")]
    public required string PolicyReferenceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the Verified Access trust provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The tags to assign to the Verified Access trust provider.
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SseSpecification")]
    public VerifiedAccessSseSpecificationRequest? SseSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NativeApplicationOidcOptions")]
    public CreateVerifiedAccessNativeApplicationOidcOptions? NativeApplicationOidcOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateVerifiedAccessTrustProviderRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && TrustProviderType.ValueEquals(other.TrustProviderType)
            && UserTrustProviderType.ValueEquals(other.UserTrustProviderType)
            && DeviceTrustProviderType.ValueEquals(other.DeviceTrustProviderType)
            && OidcOptions.ValueEquals(other.OidcOptions)
            && DeviceOptions.ValueEquals(other.DeviceOptions)
            && PolicyReferenceName.ValueEquals(other.PolicyReferenceName)
            && Description.ValueEquals(other.Description)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && ClientToken.ValueEquals(other.ClientToken)
            && DryRun.ValueEquals(other.DryRun)
            && SseSpecification.ValueEquals(other.SseSpecification)
            && NativeApplicationOidcOptions.ValueEquals(other.NativeApplicationOidcOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(TrustProviderType);
        hash.AddValue(UserTrustProviderType);
        hash.AddValue(DeviceTrustProviderType);
        hash.AddValue(OidcOptions);
        hash.AddValue(DeviceOptions);
        hash.AddValue(PolicyReferenceName);
        hash.AddValue(Description);
        hash.AddValue(TagSpecifications);
        hash.AddValue(ClientToken);
        hash.AddValue(DryRun);
        hash.AddValue(SseSpecification);
        hash.AddValue(NativeApplicationOidcOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
