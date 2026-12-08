using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionCreateVerifiedAccessEndpointRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateVerifiedAccessEndpoint";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the Verified Access group to associate the endpoint with.
    /// </summary>
    [JsonPropertyName("VerifiedAccessGroupId")]
    public required string VerifiedAccessGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of Verified Access endpoint to create.
    /// </summary>
    [JsonPropertyName("EndpointType")]
    public required EndpointType EndpointType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of attachment.
    /// </summary>
    [JsonPropertyName("AttachmentType")]
    public string AttachmentType { get; } = "vpc";

    /// <summary>
    /// The ARN of the public TLS/SSL certificate in Amazon Web Services Certificate Manager to associate with the endpoint. The CN in the certificate must match the DNS name your end users will use to reach your application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainCertificateArn")]
    public string? DomainCertificateArn { get; init; }

    /// <summary>
    /// The DNS name for users to reach your application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationDomain")]
    public string? ApplicationDomain { get; init; }

    /// <summary>
    /// A custom identifier that is prepended to the DNS name that is generated for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointDomainPrefix")]
    public string? EndpointDomainPrefix { get; init; }

    /// <summary>
    /// The IDs of the security groups to associate with the Verified Access endpoint. Required if AttachmentType is set to vpc.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoadBalancerOptions")]
    public CreateVerifiedAccessEndpointLoadBalancerOptions? LoadBalancerOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceOptions")]
    public CreateVerifiedAccessEndpointEniOptions? NetworkInterfaceOptions { get; init; }

    /// <summary>
    /// A description for the Verified Access endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Verified Access policy document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyDocument")]
    public string? PolicyDocument { get; init; }

    /// <summary>
    /// The tags to assign to the Verified Access endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// A unique, case-sensitive token that you provide to ensure idempotency of your modification request. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SseSpecification")]
    public VerifiedAccessSseSpecificationRequest? SseSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RdsOptions")]
    public CreateVerifiedAccessEndpointRdsOptions? RdsOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrOptions")]
    public CreateVerifiedAccessEndpointCidrOptions? CidrOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateVerifiedAccessEndpointRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && VerifiedAccessGroupId.ValueEquals(other.VerifiedAccessGroupId)
            && EndpointType.ValueEquals(other.EndpointType)
            && AttachmentType.ValueEquals(other.AttachmentType)
            && DomainCertificateArn.ValueEquals(other.DomainCertificateArn)
            && ApplicationDomain.ValueEquals(other.ApplicationDomain)
            && EndpointDomainPrefix.ValueEquals(other.EndpointDomainPrefix)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && LoadBalancerOptions.ValueEquals(other.LoadBalancerOptions)
            && NetworkInterfaceOptions.ValueEquals(other.NetworkInterfaceOptions)
            && Description.ValueEquals(other.Description)
            && PolicyDocument.ValueEquals(other.PolicyDocument)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && ClientToken.ValueEquals(other.ClientToken)
            && DryRun.ValueEquals(other.DryRun)
            && SseSpecification.ValueEquals(other.SseSpecification)
            && RdsOptions.ValueEquals(other.RdsOptions)
            && CidrOptions.ValueEquals(other.CidrOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(VerifiedAccessGroupId);
        hash.AddValue(EndpointType);
        hash.AddValue(AttachmentType);
        hash.AddValue(DomainCertificateArn);
        hash.AddValue(ApplicationDomain);
        hash.AddValue(EndpointDomainPrefix);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(LoadBalancerOptions);
        hash.AddValue(NetworkInterfaceOptions);
        hash.AddValue(Description);
        hash.AddValue(PolicyDocument);
        hash.AddValue(TagSpecifications);
        hash.AddValue(ClientToken);
        hash.AddValue(DryRun);
        hash.AddValue(SseSpecification);
        hash.AddValue(RdsOptions);
        hash.AddValue(CidrOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
