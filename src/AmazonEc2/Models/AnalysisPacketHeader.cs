using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AnalysisPacketHeader
{
    /// <summary>
    /// The destination addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationAddresses")]
    public IReadOnlyList<string>? DestinationAddresses { get; init; }

    /// <summary>
    /// The destination port ranges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPortRanges")]
    public IReadOnlyList<PortRange>? DestinationPortRanges { get; init; }

    /// <summary>
    /// The protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public string? Protocol { get; init; }

    /// <summary>
    /// The source addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceAddresses")]
    public IReadOnlyList<string>? SourceAddresses { get; init; }

    /// <summary>
    /// The source port ranges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourcePortRanges")]
    public IReadOnlyList<PortRange>? SourcePortRanges { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnalysisPacketHeader? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DestinationAddresses.ValueEquals(other.DestinationAddresses)
            && DestinationPortRanges.ValueEquals(other.DestinationPortRanges)
            && Protocol.ValueEquals(other.Protocol)
            && SourceAddresses.ValueEquals(other.SourceAddresses)
            && SourcePortRanges.ValueEquals(other.SourcePortRanges)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DestinationAddresses);
        hash.AddValue(DestinationPortRanges);
        hash.AddValue(Protocol);
        hash.AddValue(SourceAddresses);
        hash.AddValue(SourcePortRanges);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
