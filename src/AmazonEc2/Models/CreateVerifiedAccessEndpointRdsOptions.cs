using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CreateVerifiedAccessEndpointRdsOptions
{
    /// <summary>
    /// The protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public ProtocolAmazonElasticComputeCloudVerifiedAccessEndpointApi? Protocol { get; init; }

    /// <summary>
    /// The port.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// The ARN of the RDS instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RdsDbInstanceArn")]
    public string? RdsDbInstanceArn { get; init; }

    /// <summary>
    /// The ARN of the DB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RdsDbClusterArn")]
    public string? RdsDbClusterArn { get; init; }

    /// <summary>
    /// The ARN of the RDS proxy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RdsDbProxyArn")]
    public string? RdsDbProxyArn { get; init; }

    /// <summary>
    /// The RDS endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RdsEndpoint")]
    public string? RdsEndpoint { get; init; }

    /// <summary>
    /// The IDs of the subnets. You can specify only one subnet per Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateVerifiedAccessEndpointRdsOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Protocol.ValueEquals(other.Protocol)
            && Port.ValueEquals(other.Port)
            && RdsDbInstanceArn.ValueEquals(other.RdsDbInstanceArn)
            && RdsDbClusterArn.ValueEquals(other.RdsDbClusterArn)
            && RdsDbProxyArn.ValueEquals(other.RdsDbProxyArn)
            && RdsEndpoint.ValueEquals(other.RdsEndpoint)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Protocol);
        hash.AddValue(Port);
        hash.AddValue(RdsDbInstanceArn);
        hash.AddValue(RdsDbClusterArn);
        hash.AddValue(RdsDbProxyArn);
        hash.AddValue(RdsEndpoint);
        hash.AddValue(SubnetIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
