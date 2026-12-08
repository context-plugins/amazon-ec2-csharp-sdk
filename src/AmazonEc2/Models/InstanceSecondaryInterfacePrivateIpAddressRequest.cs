using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record InstanceSecondaryInterfacePrivateIpAddressRequest
{
    /// <summary>
    /// The private IPv4 address.
    /// </summary>
    [JsonPropertyName("PrivateIpAddress")]
    public required string PrivateIpAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
