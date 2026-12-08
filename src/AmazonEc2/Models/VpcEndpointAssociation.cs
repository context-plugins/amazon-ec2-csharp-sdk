using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VpcEndpointAssociation
{
    /// <summary>
    /// The ID of the VPC endpoint association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The ID of the VPC endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointId")]
    public string? VpcEndpointId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the service network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceNetworkArn")]
    public string? ServiceNetworkArn { get; init; }

    /// <summary>
    /// The name of the service network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceNetworkName")]
    public string? ServiceNetworkName { get; init; }

    /// <summary>
    /// The connectivity status of the resources associated to a VPC endpoint. The resource is accessible if the associated resource configuration is AVAILABLE, otherwise the resource is inaccessible.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedResourceAccessibility")]
    public string? AssociatedResourceAccessibility { get; init; }

    /// <summary>
    /// A message related to why an VPC endpoint association failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureReason")]
    public string? FailureReason { get; init; }

    /// <summary>
    /// An error code related to why an VPC endpoint association failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureCode")]
    public string? FailureCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsEntry")]
    public DnsEntry? DnsEntry { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsEntry")]
    public DnsEntry? PrivateDnsEntry { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the associated resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedResourceArn")]
    public string? AssociatedResourceArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource configuration group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceConfigurationGroupArn")]
    public string? ResourceConfigurationGroupArn { get; init; }

    /// <summary>
    /// The tags to apply to the VPC endpoint association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcEndpointAssociation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && VpcEndpointId.ValueEquals(other.VpcEndpointId)
            && ServiceNetworkArn.ValueEquals(other.ServiceNetworkArn)
            && ServiceNetworkName.ValueEquals(other.ServiceNetworkName)
            && AssociatedResourceAccessibility.ValueEquals(other.AssociatedResourceAccessibility)
            && FailureReason.ValueEquals(other.FailureReason)
            && FailureCode.ValueEquals(other.FailureCode)
            && DnsEntry.ValueEquals(other.DnsEntry)
            && PrivateDnsEntry.ValueEquals(other.PrivateDnsEntry)
            && AssociatedResourceArn.ValueEquals(other.AssociatedResourceArn)
            && ResourceConfigurationGroupArn.ValueEquals(other.ResourceConfigurationGroupArn)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(VpcEndpointId);
        hash.AddValue(ServiceNetworkArn);
        hash.AddValue(ServiceNetworkName);
        hash.AddValue(AssociatedResourceAccessibility);
        hash.AddValue(FailureReason);
        hash.AddValue(FailureCode);
        hash.AddValue(DnsEntry);
        hash.AddValue(PrivateDnsEntry);
        hash.AddValue(AssociatedResourceArn);
        hash.AddValue(ResourceConfigurationGroupArn);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
