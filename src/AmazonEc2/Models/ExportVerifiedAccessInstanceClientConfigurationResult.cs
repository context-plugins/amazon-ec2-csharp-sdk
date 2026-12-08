using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ExportVerifiedAccessInstanceClientConfigurationResult
{
    /// <summary>
    /// The version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Version")]
    public string? Version { get; init; }

    /// <summary>
    /// The ID of the Verified Access instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerifiedAccessInstanceId")]
    public string? VerifiedAccessInstanceId { get; init; }

    /// <summary>
    /// The Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Region")]
    public string? Region { get; init; }

    /// <summary>
    /// The device trust providers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceTrustProviders")]
    public IReadOnlyList<DeviceTrustProvider>? DeviceTrustProviders { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserTrustProvider")]
    public VerifiedAccessInstanceUserTrustProviderClientConfiguration? UserTrustProvider { get; init; }

    /// <summary>
    /// The Open VPN configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpenVpnConfigurations")]
    public IReadOnlyList<VerifiedAccessInstanceOpenVpnClientConfiguration>? OpenVpnConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExportVerifiedAccessInstanceClientConfigurationResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Version.ValueEquals(other.Version)
            && VerifiedAccessInstanceId.ValueEquals(other.VerifiedAccessInstanceId)
            && Region.ValueEquals(other.Region)
            && DeviceTrustProviders.ValueEquals(other.DeviceTrustProviders)
            && UserTrustProvider.ValueEquals(other.UserTrustProvider)
            && OpenVpnConfigurations.ValueEquals(other.OpenVpnConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Version);
        hash.AddValue(VerifiedAccessInstanceId);
        hash.AddValue(Region);
        hash.AddValue(DeviceTrustProviders);
        hash.AddValue(UserTrustProvider);
        hash.AddValue(OpenVpnConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
