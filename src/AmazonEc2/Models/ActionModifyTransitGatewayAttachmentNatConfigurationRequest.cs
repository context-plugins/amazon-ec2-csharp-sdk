using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifyTransitGatewayAttachmentNatConfigurationRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyTransitGatewayAttachmentNatConfiguration";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the transit gateway attachment.
    /// </summary>
    [JsonPropertyName("TransitGatewayAttachmentId")]
    public required string TransitGatewayAttachmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether to enable or disable NAT gateway support for the attachment. To enable NAT gateway support, the attachment must have at least one NAT gateway rule. You can't modify the NAT configuration while NAT gateway support is enabling or disabling. If you omit this parameter, the current value doesn't change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewaySupport")]
    public NatGatewaySupportEnable? NatGatewaySupport { get; init; }

    /// <summary>
    /// Specifies whether the transit gateway installs routes for the NAT CIDRs in the route tables to which the attachment propagates. For VPC attachments, the transit gateway always installs these routes. You can enable or disable this option only for Amazon Web Services Direct Connect gateway attachments and Site-to-Site VPN attachments that use dynamic routing. For these attachments, the default is enable. If you omit this parameter, the current value doesn't change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatSystemRouteSupport")]
    public NatSystemRouteSupportVariantBvlxgm? NatSystemRouteSupport { get; init; }

    /// <summary>
    /// The NAT gateway rules for the attachment. The rules that you specify replace all existing NAT gateway rules for the attachment. You can specify up to 50 rules for an attachment. If you omit this parameter, the existing rules don't change. To remove all rules, use ResetNatGatewayRules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewayRules")]
    public IReadOnlyList<TransitGatewayNatRuleRequest>? NatGatewayRules { get; init; }

    /// <summary>
    /// Specifies whether to remove all NAT gateway rules from the attachment. If you omit this parameter, the transit gateway doesn't remove any rules. You can't specify this parameter together with NatGatewayRules. Because you can't enable NAT gateway support without rules, also set NatGatewaySupport to disable in the same request if NAT gateway support is currently enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResetNatGatewayRules")]
    public bool? ResetNatGatewayRules { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyTransitGatewayAttachmentNatConfigurationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && TransitGatewayAttachmentId.ValueEquals(other.TransitGatewayAttachmentId)
            && NatGatewaySupport.ValueEquals(other.NatGatewaySupport)
            && NatSystemRouteSupport.ValueEquals(other.NatSystemRouteSupport)
            && NatGatewayRules.ValueEquals(other.NatGatewayRules)
            && ResetNatGatewayRules.ValueEquals(other.ResetNatGatewayRules)
            && DryRun.ValueEquals(other.DryRun)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(TransitGatewayAttachmentId);
        hash.AddValue(NatGatewaySupport);
        hash.AddValue(NatSystemRouteSupport);
        hash.AddValue(NatGatewayRules);
        hash.AddValue(ResetNatGatewayRules);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
