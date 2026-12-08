using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record RouteServerEndpoint
{
    /// <summary>
    /// The ID of the route server associated with this endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteServerId")]
    public string? RouteServerId { get; init; }

    /// <summary>
    /// The unique identifier of the route server endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteServerEndpointId")]
    public string? RouteServerEndpointId { get; init; }

    /// <summary>
    /// The ID of the VPC containing the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The ID of the subnet to place the route server endpoint into.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The ID of the Elastic network interface for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EniId")]
    public string? EniId { get; init; }

    /// <summary>
    /// The IP address of the Elastic network interface for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EniAddress")]
    public string? EniAddress { get; init; }

    /// <summary>
    /// The current state of the route server endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudRouteServerEndpointApi? State { get; init; }

    /// <summary>
    /// The reason for any failure in endpoint creation or operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureReason")]
    public string? FailureReason { get; init; }

    /// <summary>
    /// Any tags assigned to the route server endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouteServerEndpoint? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RouteServerId.ValueEquals(other.RouteServerId)
            && RouteServerEndpointId.ValueEquals(other.RouteServerEndpointId)
            && VpcId.ValueEquals(other.VpcId)
            && SubnetId.ValueEquals(other.SubnetId)
            && EniId.ValueEquals(other.EniId)
            && EniAddress.ValueEquals(other.EniAddress)
            && State.ValueEquals(other.State)
            && FailureReason.ValueEquals(other.FailureReason)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RouteServerId);
        hash.AddValue(RouteServerEndpointId);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetId);
        hash.AddValue(EniId);
        hash.AddValue(EniAddress);
        hash.AddValue(State);
        hash.AddValue(FailureReason);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
