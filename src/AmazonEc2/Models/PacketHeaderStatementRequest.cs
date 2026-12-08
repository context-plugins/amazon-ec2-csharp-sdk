using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record PacketHeaderStatementRequest
{
    /// <summary>
    /// The source addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceAddresses")]
    public IReadOnlyList<string>? SourceAddresses { get; init; }

    /// <summary>
    /// The destination addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationAddresses")]
    public IReadOnlyList<string>? DestinationAddresses { get; init; }

    /// <summary>
    /// The source ports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourcePorts")]
    public IReadOnlyList<string>? SourcePorts { get; init; }

    /// <summary>
    /// The destination ports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPorts")]
    public IReadOnlyList<string>? DestinationPorts { get; init; }

    /// <summary>
    /// The source prefix lists.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourcePrefixLists")]
    public IReadOnlyList<string>? SourcePrefixLists { get; init; }

    /// <summary>
    /// The destination prefix lists.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPrefixLists")]
    public IReadOnlyList<string>? DestinationPrefixLists { get; init; }

    /// <summary>
    /// The protocols.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocols")]
    public IReadOnlyList<ProtocolAmazonElasticComputeCloudNetworkInsightsAccessScopeApi>? Protocols { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PacketHeaderStatementRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceAddresses.ValueEquals(other.SourceAddresses)
            && DestinationAddresses.ValueEquals(other.DestinationAddresses)
            && SourcePorts.ValueEquals(other.SourcePorts)
            && DestinationPorts.ValueEquals(other.DestinationPorts)
            && SourcePrefixLists.ValueEquals(other.SourcePrefixLists)
            && DestinationPrefixLists.ValueEquals(other.DestinationPrefixLists)
            && Protocols.ValueEquals(other.Protocols)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceAddresses);
        hash.AddValue(DestinationAddresses);
        hash.AddValue(SourcePorts);
        hash.AddValue(DestinationPorts);
        hash.AddValue(SourcePrefixLists);
        hash.AddValue(DestinationPrefixLists);
        hash.AddValue(Protocols);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
