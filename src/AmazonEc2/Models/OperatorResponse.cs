using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record OperatorResponse
{
    /// <summary>
    /// If true, the resource is managed by a service provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Managed")]
    public bool? Managed { get; init; }

    /// <summary>
    /// If managed is true, then the principal is returned. The principal is the service provider that manages the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Principal")]
    public string? Principal { get; init; }

    /// <summary>
    /// If true, the resource is hidden by default based on the managed resource visibility settings for the account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HiddenByDefault")]
    public bool? HiddenByDefault { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
