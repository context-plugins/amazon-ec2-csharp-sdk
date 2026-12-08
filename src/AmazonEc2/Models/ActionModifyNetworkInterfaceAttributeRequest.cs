using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionModifyNetworkInterfaceAttributeRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyNetworkInterfaceAttribute";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnaSrdSpecification")]
    public EnaSrdSpecification? EnaSrdSpecification { get; init; }

    /// <summary>
    /// If you’re modifying a network interface in a dual-stack or IPv6-only subnet, you have the option to assign a primary IPv6 IP address. A primary IPv6 address is an IPv6 GUA address associated with an ENI that you have enabled to use a primary IPv6 address. Use this option if the instance that this ENI will be attached to relies on its IPv6 address not changing. Amazon Web Services will automatically assign an IPv6 address associated with the ENI attached to your instance to be the primary IPv6 address. Once you enable an IPv6 GUA address to be a primary IPv6, you cannot disable it. When you ena
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnablePrimaryIpv6")]
    public bool? EnablePrimaryIpv6 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionTrackingSpecification")]
    public ConnectionTrackingSpecificationRequest? ConnectionTrackingSpecification { get; init; }

    /// <summary>
    /// Indicates whether to assign a public IPv4 address to a network interface. This option can be enabled for any network interface but will only apply to the primary network interface (eth0).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatePublicIpAddress")]
    public bool? AssociatePublicIpAddress { get; init; }

    /// <summary>
    /// A list of subnet IDs to associate with the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedSubnetIds")]
    public IReadOnlyList<string>? AssociatedSubnetIds { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the network interface.
    /// </summary>
    [JsonPropertyName("NetworkInterfaceId")]
    public required string NetworkInterfaceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public AttributeValue? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDestCheck")]
    public AttributeBooleanValue? SourceDestCheck { get; init; }

    /// <summary>
    /// Changes the security groups for the network interface. The new set of groups you specify replaces the current set. You must specify at least one group, even if it's just the default security group in the VPC. You must specify the ID of the security group, not the name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Groups")]
    public IReadOnlyList<string>? Groups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attachment")]
    public NetworkInterfaceAttachmentChanges? Attachment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyNetworkInterfaceAttributeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && EnaSrdSpecification.ValueEquals(other.EnaSrdSpecification)
            && EnablePrimaryIpv6.ValueEquals(other.EnablePrimaryIpv6)
            && ConnectionTrackingSpecification.ValueEquals(other.ConnectionTrackingSpecification)
            && AssociatePublicIpAddress.ValueEquals(other.AssociatePublicIpAddress)
            && AssociatedSubnetIds.ValueEquals(other.AssociatedSubnetIds)
            && DryRun.ValueEquals(other.DryRun)
            && NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && Description.ValueEquals(other.Description)
            && SourceDestCheck.ValueEquals(other.SourceDestCheck)
            && Groups.ValueEquals(other.Groups)
            && Attachment.ValueEquals(other.Attachment)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(EnaSrdSpecification);
        hash.AddValue(EnablePrimaryIpv6);
        hash.AddValue(ConnectionTrackingSpecification);
        hash.AddValue(AssociatePublicIpAddress);
        hash.AddValue(AssociatedSubnetIds);
        hash.AddValue(DryRun);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(Description);
        hash.AddValue(SourceDestCheck);
        hash.AddValue(Groups);
        hash.AddValue(Attachment);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
