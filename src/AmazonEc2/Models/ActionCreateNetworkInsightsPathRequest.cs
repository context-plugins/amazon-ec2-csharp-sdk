using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionCreateNetworkInsightsPathRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateNetworkInsightsPath";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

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
    /// The ID or ARN of the source. If the resource is in another account, you must specify an ARN.
    /// </summary>
    [JsonPropertyName("Source")]
    public required string Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID or ARN of the destination. If the resource is in another account, you must specify an ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destination")]
    public string? Destination { get; init; }

    /// <summary>
    /// The protocol.
    /// </summary>
    [JsonPropertyName("Protocol")]
    public required ProtocolAmazonElasticComputeCloudNetworkInsightsPathApi Protocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The destination port.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPort")]
    public int? DestinationPort { get; init; }

    /// <summary>
    /// The tags to add to the path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the request. For more information, see How to ensure idempotency.
    /// </summary>
    [JsonPropertyName("ClientToken")]
    public required string ClientToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilterAtSource")]
    public PathRequestFilter? FilterAtSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilterAtDestination")]
    public PathRequestFilter? FilterAtDestination { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateNetworkInsightsPathRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && SourceIp.ValueEquals(other.SourceIp)
            && DestinationIp.ValueEquals(other.DestinationIp)
            && Source.ValueEquals(other.Source)
            && Destination.ValueEquals(other.Destination)
            && Protocol.ValueEquals(other.Protocol)
            && DestinationPort.ValueEquals(other.DestinationPort)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && DryRun.ValueEquals(other.DryRun)
            && ClientToken.ValueEquals(other.ClientToken)
            && FilterAtSource.ValueEquals(other.FilterAtSource)
            && FilterAtDestination.ValueEquals(other.FilterAtDestination)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(SourceIp);
        hash.AddValue(DestinationIp);
        hash.AddValue(Source);
        hash.AddValue(Destination);
        hash.AddValue(Protocol);
        hash.AddValue(DestinationPort);
        hash.AddValue(TagSpecifications);
        hash.AddValue(DryRun);
        hash.AddValue(ClientToken);
        hash.AddValue(FilterAtSource);
        hash.AddValue(FilterAtDestination);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
