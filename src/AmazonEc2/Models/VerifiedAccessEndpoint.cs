using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record VerifiedAccessEndpoint
{
    /// <summary>
    /// The ID of the Amazon Web Services Verified Access instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerifiedAccessInstanceId")]
    public string? VerifiedAccessInstanceId { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services Verified Access group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerifiedAccessGroupId")]
    public string? VerifiedAccessGroupId { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services Verified Access endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerifiedAccessEndpointId")]
    public string? VerifiedAccessEndpointId { get; init; }

    /// <summary>
    /// The DNS name for users to reach your application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationDomain")]
    public string? ApplicationDomain { get; init; }

    /// <summary>
    /// The type of Amazon Web Services Verified Access endpoint. Incoming application requests will be sent to an IP address, load balancer or a network interface depending on the endpoint type specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointType")]
    public EndpointTypeVerifiedAccessEndpoint? EndpointType { get; init; }

    /// <summary>
    /// The type of attachment used to provide connectivity between the Amazon Web Services Verified Access endpoint and the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentType")]
    public AttachmentType? AttachmentType { get; init; }

    /// <summary>
    /// The ARN of a public TLS/SSL certificate imported into or created with ACM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainCertificateArn")]
    public string? DomainCertificateArn { get; init; }

    /// <summary>
    /// A DNS name that is generated for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointDomain")]
    public string? EndpointDomain { get; init; }

    /// <summary>
    /// Returned if endpoint has a device trust provider attached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceValidationDomain")]
    public string? DeviceValidationDomain { get; init; }

    /// <summary>
    /// The IDs of the security groups for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoadBalancerOptions")]
    public VerifiedAccessEndpointLoadBalancerOptions? LoadBalancerOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceOptions")]
    public VerifiedAccessEndpointEniOptions? NetworkInterfaceOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public VerifiedAccessEndpointStatus? Status { get; init; }

    /// <summary>
    /// A description for the Amazon Web Services Verified Access endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The creation time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public string? CreationTime { get; init; }

    /// <summary>
    /// The last updated time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedTime")]
    public string? LastUpdatedTime { get; init; }

    /// <summary>
    /// The deletion time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionTime")]
    public string? DeletionTime { get; init; }

    /// <summary>
    /// The tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SseSpecification")]
    public VerifiedAccessSseSpecificationResponse? SseSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RdsOptions")]
    public VerifiedAccessEndpointRdsOptions? RdsOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrOptions")]
    public VerifiedAccessEndpointCidrOptions? CidrOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VerifiedAccessEndpoint? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VerifiedAccessInstanceId.ValueEquals(other.VerifiedAccessInstanceId)
            && VerifiedAccessGroupId.ValueEquals(other.VerifiedAccessGroupId)
            && VerifiedAccessEndpointId.ValueEquals(other.VerifiedAccessEndpointId)
            && ApplicationDomain.ValueEquals(other.ApplicationDomain)
            && EndpointType.ValueEquals(other.EndpointType)
            && AttachmentType.ValueEquals(other.AttachmentType)
            && DomainCertificateArn.ValueEquals(other.DomainCertificateArn)
            && EndpointDomain.ValueEquals(other.EndpointDomain)
            && DeviceValidationDomain.ValueEquals(other.DeviceValidationDomain)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && LoadBalancerOptions.ValueEquals(other.LoadBalancerOptions)
            && NetworkInterfaceOptions.ValueEquals(other.NetworkInterfaceOptions)
            && Status.ValueEquals(other.Status)
            && Description.ValueEquals(other.Description)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && DeletionTime.ValueEquals(other.DeletionTime)
            && Tags.ValueEquals(other.Tags)
            && SseSpecification.ValueEquals(other.SseSpecification)
            && RdsOptions.ValueEquals(other.RdsOptions)
            && CidrOptions.ValueEquals(other.CidrOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VerifiedAccessInstanceId);
        hash.AddValue(VerifiedAccessGroupId);
        hash.AddValue(VerifiedAccessEndpointId);
        hash.AddValue(ApplicationDomain);
        hash.AddValue(EndpointType);
        hash.AddValue(AttachmentType);
        hash.AddValue(DomainCertificateArn);
        hash.AddValue(EndpointDomain);
        hash.AddValue(DeviceValidationDomain);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(LoadBalancerOptions);
        hash.AddValue(NetworkInterfaceOptions);
        hash.AddValue(Status);
        hash.AddValue(Description);
        hash.AddValue(CreationTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(DeletionTime);
        hash.AddValue(Tags);
        hash.AddValue(SseSpecification);
        hash.AddValue(RdsOptions);
        hash.AddValue(CidrOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
