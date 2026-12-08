using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamExternalResourceVerificationToken
{
    /// <summary>
    /// The ID of the token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamExternalResourceVerificationTokenId")]
    public string? IpamExternalResourceVerificationTokenId { get; init; }

    /// <summary>
    /// Token ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamExternalResourceVerificationTokenArn")]
    public string? IpamExternalResourceVerificationTokenArn { get; init; }

    /// <summary>
    /// The ID of the IPAM that created the token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamId")]
    public string? IpamId { get; init; }

    /// <summary>
    /// ARN of the IPAM that created the token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamArn")]
    public string? IpamArn { get; init; }

    /// <summary>
    /// Region of the IPAM that created the token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamRegion")]
    public string? IpamRegion { get; init; }

    /// <summary>
    /// Token value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TokenValue")]
    public string? TokenValue { get; init; }

    /// <summary>
    /// Token name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TokenName")]
    public string? TokenName { get; init; }

    /// <summary>
    /// Token expiration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotAfter")]
    public DateTimeOffset? NotAfter { get; init; }

    /// <summary>
    /// Token status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi? Status { get; init; }

    /// <summary>
    /// Token tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Token state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpamExternalResourceVerificationToken? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IpamExternalResourceVerificationTokenId.ValueEquals(other.IpamExternalResourceVerificationTokenId)
            && IpamExternalResourceVerificationTokenArn.ValueEquals(other.IpamExternalResourceVerificationTokenArn)
            && IpamId.ValueEquals(other.IpamId)
            && IpamArn.ValueEquals(other.IpamArn)
            && IpamRegion.ValueEquals(other.IpamRegion)
            && TokenValue.ValueEquals(other.TokenValue)
            && TokenName.ValueEquals(other.TokenName)
            && NotAfter.ValueEquals(other.NotAfter)
            && Status.ValueEquals(other.Status)
            && Tags.ValueEquals(other.Tags)
            && State.ValueEquals(other.State)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IpamExternalResourceVerificationTokenId);
        hash.AddValue(IpamExternalResourceVerificationTokenArn);
        hash.AddValue(IpamId);
        hash.AddValue(IpamArn);
        hash.AddValue(IpamRegion);
        hash.AddValue(TokenValue);
        hash.AddValue(TokenName);
        hash.AddValue(NotAfter);
        hash.AddValue(Status);
        hash.AddValue(Tags);
        hash.AddValue(State);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
