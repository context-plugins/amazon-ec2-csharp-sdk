using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionEnableIpamInternetRegistryAssociationRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "EnableIpamInternetRegistryAssociation";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the operation, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the IPAM internet registry association to enable.
    /// </summary>
    [JsonPropertyName("IpamInternetRegistryAssociationId")]
    public required string IpamInternetRegistryAssociationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The RPKI version to use from the Parent Response XML.
    /// </summary>
    [JsonPropertyName("RpkiVersion")]
    public required string RpkiVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The RPKI service URI for the publication point from the Parent Response XML.
    /// </summary>
    [JsonPropertyName("ServiceUri")]
    public required string ServiceUri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The child handle for the BPKI certificate hierarchy from the Parent Response XML.
    /// </summary>
    [JsonPropertyName("ChildHandle")]
    public required string ChildHandle
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The parent handle for the BPKI certificate hierarchy from the Parent Response XML.
    /// </summary>
    [JsonPropertyName("ParentHandle")]
    public required string ParentHandle
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The parent BPKI Trust Anchor certificate in PEM format from the Parent Response XML.
    /// </summary>
    [JsonPropertyName("ParentBpkiTa")]
    public required string ParentBpkiTa
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the operation completes no more than one time. If this token matches a previous request, the operation ignores the request, but does not return an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
