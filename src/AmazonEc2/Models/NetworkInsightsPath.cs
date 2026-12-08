using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record NetworkInsightsPath
{
    /// <summary>
    /// The ID of the path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsPathId")]
    public string? NetworkInsightsPathId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsPathArn")]
    public string? NetworkInsightsPathArn { get; init; }

    /// <summary>
    /// The time stamp when the path was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedDate")]
    public DateTimeOffset? CreatedDate { get; init; }

    /// <summary>
    /// The ID of the source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Source")]
    public string? Source { get; init; }

    /// <summary>
    /// The ID of the destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destination")]
    public string? Destination { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceArn")]
    public string? SourceArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationArn")]
    public string? DestinationArn { get; init; }

    /// <summary>
    /// The IP address of the source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceIp")]
    public string? SourceIp { get; init; }

    /// <summary>
    /// The IP address of the destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationIp")]
    public string? DestinationIp { get; init; }

    /// <summary>
    /// The protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public ProtocolAmazonElasticComputeCloudNetworkInsightsPathApi? Protocol { get; init; }

    /// <summary>
    /// The destination port.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPort")]
    public int? DestinationPort { get; init; }

    /// <summary>
    /// The tags associated with the path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilterAtSource")]
    public PathFilter? FilterAtSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilterAtDestination")]
    public PathFilter? FilterAtDestination { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkInsightsPath? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkInsightsPathId.ValueEquals(other.NetworkInsightsPathId)
            && NetworkInsightsPathArn.ValueEquals(other.NetworkInsightsPathArn)
            && CreatedDate.ValueEquals(other.CreatedDate)
            && Source.ValueEquals(other.Source)
            && Destination.ValueEquals(other.Destination)
            && SourceArn.ValueEquals(other.SourceArn)
            && DestinationArn.ValueEquals(other.DestinationArn)
            && SourceIp.ValueEquals(other.SourceIp)
            && DestinationIp.ValueEquals(other.DestinationIp)
            && Protocol.ValueEquals(other.Protocol)
            && DestinationPort.ValueEquals(other.DestinationPort)
            && Tags.ValueEquals(other.Tags)
            && FilterAtSource.ValueEquals(other.FilterAtSource)
            && FilterAtDestination.ValueEquals(other.FilterAtDestination)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkInsightsPathId);
        hash.AddValue(NetworkInsightsPathArn);
        hash.AddValue(CreatedDate);
        hash.AddValue(Source);
        hash.AddValue(Destination);
        hash.AddValue(SourceArn);
        hash.AddValue(DestinationArn);
        hash.AddValue(SourceIp);
        hash.AddValue(DestinationIp);
        hash.AddValue(Protocol);
        hash.AddValue(DestinationPort);
        hash.AddValue(Tags);
        hash.AddValue(FilterAtSource);
        hash.AddValue(FilterAtDestination);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
