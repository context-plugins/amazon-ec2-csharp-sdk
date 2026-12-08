using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CidrAuthorizationContext
{
    /// <summary>
    /// The plain-text authorization message for the prefix and account.
    /// </summary>
    [JsonPropertyName("Message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The signed authorization message for the prefix and account.
    /// </summary>
    [JsonPropertyName("Signature")]
    public required string Signature
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
