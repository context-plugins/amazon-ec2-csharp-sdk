using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VerifiedAccessInstanceOpenVpnClientConfiguration
{
    /// <summary>
    /// The base64-encoded Open VPN client configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Config")]
    public string? Config { get; init; }

    /// <summary>
    /// The routes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Routes")]
    public IReadOnlyList<VerifiedAccessInstanceOpenVpnClientConfigurationRoute>? Routes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VerifiedAccessInstanceOpenVpnClientConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Config.ValueEquals(other.Config)
            && Routes.ValueEquals(other.Routes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Config);
        hash.AddValue(Routes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
