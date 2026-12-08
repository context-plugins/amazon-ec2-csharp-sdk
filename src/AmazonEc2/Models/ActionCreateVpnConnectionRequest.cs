using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCreateVpnConnectionRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateVpnConnection";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the customer gateway.
    /// </summary>
    [JsonPropertyName("CustomerGatewayId")]
    public required string CustomerGatewayId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of VPN connection (ipsec.1).
    /// </summary>
    [JsonPropertyName("Type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the virtual private gateway. If you specify a virtual private gateway, you cannot specify a transit gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpnGatewayId")]
    public string? VpnGatewayId { get; init; }

    /// <summary>
    /// The ID of the transit gateway. If you specify a transit gateway, you cannot specify a virtual private gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayId")]
    public string? TransitGatewayId { get; init; }

    /// <summary>
    /// The ID of the VPN concentrator to associate with the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpnConcentratorId")]
    public string? VpnConcentratorId { get; init; }

    /// <summary>
    /// The tags to apply to the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// Specifies the storage mode for the pre-shared key (PSK). Valid values are Standard" (stored in the Site-to-Site VPN service) or SecretsManager (stored in Amazon Web Services Secrets Manager).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreSharedKeyStorage")]
    public string? PreSharedKeyStorage { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Options")]
    public VpnConnectionOptionsSpecification? Options { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateVpnConnectionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && CustomerGatewayId.ValueEquals(other.CustomerGatewayId)
            && Type.ValueEquals(other.Type)
            && VpnGatewayId.ValueEquals(other.VpnGatewayId)
            && TransitGatewayId.ValueEquals(other.TransitGatewayId)
            && VpnConcentratorId.ValueEquals(other.VpnConcentratorId)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && PreSharedKeyStorage.ValueEquals(other.PreSharedKeyStorage)
            && DryRun.ValueEquals(other.DryRun)
            && Options.ValueEquals(other.Options)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(CustomerGatewayId);
        hash.AddValue(Type);
        hash.AddValue(VpnGatewayId);
        hash.AddValue(TransitGatewayId);
        hash.AddValue(VpnConcentratorId);
        hash.AddValue(TagSpecifications);
        hash.AddValue(PreSharedKeyStorage);
        hash.AddValue(DryRun);
        hash.AddValue(Options);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
