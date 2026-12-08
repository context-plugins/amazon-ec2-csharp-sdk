using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record KeyPair
{
    /// <summary>
    /// The ID of the key pair.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyPairId")]
    public string? KeyPairId { get; init; }

    /// <summary>
    /// Any tags applied to the key pair.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The name of the key pair.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyName")]
    public string? KeyName { get; init; }

    /// <summary>
    /// For RSA key pairs, the key fingerprint is the SHA-1 digest of the DER encoded private key. For ED25519 key pairs, the key fingerprint is the base64-encoded SHA-256 digest, which is the default for OpenSSH, starting with OpenSSH 6.8.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyFingerprint")]
    public string? KeyFingerprint { get; init; }

    /// <summary>
    /// An unencrypted PEM encoded RSA or ED25519 private key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyMaterial")]
    public string? KeyMaterial { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KeyPair? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyPairId.ValueEquals(other.KeyPairId)
            && Tags.ValueEquals(other.Tags)
            && KeyName.ValueEquals(other.KeyName)
            && KeyFingerprint.ValueEquals(other.KeyFingerprint)
            && KeyMaterial.ValueEquals(other.KeyMaterial)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyPairId);
        hash.AddValue(Tags);
        hash.AddValue(KeyName);
        hash.AddValue(KeyFingerprint);
        hash.AddValue(KeyMaterial);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
