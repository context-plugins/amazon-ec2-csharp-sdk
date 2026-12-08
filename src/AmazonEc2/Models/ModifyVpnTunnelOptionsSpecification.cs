using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ModifyVpnTunnelOptionsSpecification
{
    /// <summary>
    /// The range of inside IPv4 addresses for the tunnel. Any specified CIDR blocks must be unique across all VPN connections that use the same virtual private gateway. Constraints: A size /30 CIDR block from the 169.254.0.0/16 range. The following CIDR blocks are reserved and cannot be used: 169.254.0.0/30 169.254.1.0/30 169.254.2.0/30 169.254.3.0/30 169.254.4.0/30 169.254.5.0/30 169.254.169.252/30
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TunnelInsideCidr")]
    public string? TunnelInsideCidr { get; init; }

    /// <summary>
    /// The range of inside IPv6 addresses for the tunnel. Any specified CIDR blocks must be unique across all VPN connections that use the same transit gateway. Constraints: A size /126 CIDR block from the local fd00::/8 range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TunnelInsideIpv6Cidr")]
    public string? TunnelInsideIpv6Cidr { get; init; }

    /// <summary>
    /// The pre-shared key (PSK) to establish initial authentication between the virtual private gateway and the customer gateway. Constraints: Allowed characters are alphanumeric characters, periods (.), and underscores (_). Must be between 8 and 64 characters in length and cannot start with zero (0).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreSharedKey")]
    public string? PreSharedKey { get; init; }

    /// <summary>
    /// The lifetime for phase 1 of the IKE negotiation, in seconds. Constraints: A value between 900 and 28,800. Default: 28800
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase1LifetimeSeconds")]
    public int? Phase1LifetimeSeconds { get; init; }

    /// <summary>
    /// The lifetime for phase 2 of the IKE negotiation, in seconds. Constraints: A value between 900 and 3,600. The value must be less than the value for Phase1LifetimeSeconds. Default: 3600
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase2LifetimeSeconds")]
    public int? Phase2LifetimeSeconds { get; init; }

    /// <summary>
    /// The margin time, in seconds, before the phase 2 lifetime expires, during which the Amazon Web Services side of the VPN connection performs an IKE rekey. The exact time of the rekey is randomly selected based on the value for RekeyFuzzPercentage. Constraints: A value between 60 and half of Phase2LifetimeSeconds. Default: 270
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RekeyMarginTimeSeconds")]
    public int? RekeyMarginTimeSeconds { get; init; }

    /// <summary>
    /// The percentage of the rekey window (determined by RekeyMarginTimeSeconds) during which the rekey time is randomly selected. Constraints: A value between 0 and 100. Default: 100
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RekeyFuzzPercentage")]
    public int? RekeyFuzzPercentage { get; init; }

    /// <summary>
    /// The number of packets in an IKE replay window. Constraints: A value between 64 and 2048. Default: 1024
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplayWindowSize")]
    public int? ReplayWindowSize { get; init; }

    /// <summary>
    /// The number of seconds after which a DPD timeout occurs. A DPD timeout of 40 seconds means that the VPN endpoint will consider the peer dead 30 seconds after the first failed keep-alive. Constraints: A value greater than or equal to 30. Default: 40
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DPDTimeoutSeconds")]
    public int? DpdTimeoutSeconds { get; init; }

    /// <summary>
    /// The action to take after DPD timeout occurs. Specify restart to restart the IKE initiation. Specify clear to end the IKE session. Valid Values: clear | none | restart Default: clear
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DPDTimeoutAction")]
    public string? DpdTimeoutAction { get; init; }

    /// <summary>
    /// One or more encryption algorithms that are permitted for the VPN tunnel for phase 1 IKE negotiations. Valid values: AES128 | AES256 | AES128-GCM-16 | AES256-GCM-16
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase1EncryptionAlgorithms")]
    public IReadOnlyList<Phase1EncryptionAlgorithmsRequestListValue>? Phase1EncryptionAlgorithms { get; init; }

    /// <summary>
    /// One or more encryption algorithms that are permitted for the VPN tunnel for phase 2 IKE negotiations. Valid values: AES128 | AES256 | AES128-GCM-16 | AES256-GCM-16
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase2EncryptionAlgorithms")]
    public IReadOnlyList<Phase2EncryptionAlgorithmsRequestListValue>? Phase2EncryptionAlgorithms { get; init; }

    /// <summary>
    /// One or more integrity algorithms that are permitted for the VPN tunnel for phase 1 IKE negotiations. Valid values: SHA1 | SHA2-256 | SHA2-384 | SHA2-512
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase1IntegrityAlgorithms")]
    public IReadOnlyList<Phase1IntegrityAlgorithmsRequestListValue>? Phase1IntegrityAlgorithms { get; init; }

    /// <summary>
    /// One or more integrity algorithms that are permitted for the VPN tunnel for phase 2 IKE negotiations. Valid values: SHA1 | SHA2-256 | SHA2-384 | SHA2-512
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase2IntegrityAlgorithms")]
    public IReadOnlyList<Phase2IntegrityAlgorithmsRequestListValue>? Phase2IntegrityAlgorithms { get; init; }

    /// <summary>
    /// One or more Diffie-Hellman group numbers that are permitted for the VPN tunnel for phase 1 IKE negotiations. Valid values: 2 | 14 | 15 | 16 | 17 | 18 | 19 | 20 | 21 | 22 | 23 | 24
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase1DHGroupNumbers")]
    public IReadOnlyList<Phase1DhGroupNumbersRequestListValue>? Phase1DhGroupNumbers { get; init; }

    /// <summary>
    /// One or more Diffie-Hellman group numbers that are permitted for the VPN tunnel for phase 2 IKE negotiations. Valid values: 2 | 5 | 14 | 15 | 16 | 17 | 18 | 19 | 20 | 21 | 22 | 23 | 24
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase2DHGroupNumbers")]
    public IReadOnlyList<Phase2DhGroupNumbersRequestListValue>? Phase2DhGroupNumbers { get; init; }

    /// <summary>
    /// The IKE versions that are permitted for the VPN tunnel. Valid values: ikev1 | ikev2
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IKEVersions")]
    public IReadOnlyList<IkeVersionsRequestListValue>? IkeVersions { get; init; }

    /// <summary>
    /// The action to take when the establishing the tunnel for the VPN connection. By default, your customer gateway device must initiate the IKE negotiation and bring up the tunnel. Specify start for Amazon Web Services to initiate the IKE negotiation. Valid Values: add | start Default: add
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartupAction")]
    public string? StartupAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogOptions")]
    public VpnTunnelLogOptionsSpecification? LogOptions { get; init; }

    /// <summary>
    /// Turn on or off tunnel endpoint lifecycle control feature.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableTunnelLifecycleControl")]
    public bool? EnableTunnelLifecycleControl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyVpnTunnelOptionsSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TunnelInsideCidr.ValueEquals(other.TunnelInsideCidr)
            && TunnelInsideIpv6Cidr.ValueEquals(other.TunnelInsideIpv6Cidr)
            && PreSharedKey.ValueEquals(other.PreSharedKey)
            && Phase1LifetimeSeconds.ValueEquals(other.Phase1LifetimeSeconds)
            && Phase2LifetimeSeconds.ValueEquals(other.Phase2LifetimeSeconds)
            && RekeyMarginTimeSeconds.ValueEquals(other.RekeyMarginTimeSeconds)
            && RekeyFuzzPercentage.ValueEquals(other.RekeyFuzzPercentage)
            && ReplayWindowSize.ValueEquals(other.ReplayWindowSize)
            && DpdTimeoutSeconds.ValueEquals(other.DpdTimeoutSeconds)
            && DpdTimeoutAction.ValueEquals(other.DpdTimeoutAction)
            && Phase1EncryptionAlgorithms.ValueEquals(other.Phase1EncryptionAlgorithms)
            && Phase2EncryptionAlgorithms.ValueEquals(other.Phase2EncryptionAlgorithms)
            && Phase1IntegrityAlgorithms.ValueEquals(other.Phase1IntegrityAlgorithms)
            && Phase2IntegrityAlgorithms.ValueEquals(other.Phase2IntegrityAlgorithms)
            && Phase1DhGroupNumbers.ValueEquals(other.Phase1DhGroupNumbers)
            && Phase2DhGroupNumbers.ValueEquals(other.Phase2DhGroupNumbers)
            && IkeVersions.ValueEquals(other.IkeVersions)
            && StartupAction.ValueEquals(other.StartupAction)
            && LogOptions.ValueEquals(other.LogOptions)
            && EnableTunnelLifecycleControl.ValueEquals(other.EnableTunnelLifecycleControl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TunnelInsideCidr);
        hash.AddValue(TunnelInsideIpv6Cidr);
        hash.AddValue(PreSharedKey);
        hash.AddValue(Phase1LifetimeSeconds);
        hash.AddValue(Phase2LifetimeSeconds);
        hash.AddValue(RekeyMarginTimeSeconds);
        hash.AddValue(RekeyFuzzPercentage);
        hash.AddValue(ReplayWindowSize);
        hash.AddValue(DpdTimeoutSeconds);
        hash.AddValue(DpdTimeoutAction);
        hash.AddValue(Phase1EncryptionAlgorithms);
        hash.AddValue(Phase2EncryptionAlgorithms);
        hash.AddValue(Phase1IntegrityAlgorithms);
        hash.AddValue(Phase2IntegrityAlgorithms);
        hash.AddValue(Phase1DhGroupNumbers);
        hash.AddValue(Phase2DhGroupNumbers);
        hash.AddValue(IkeVersions);
        hash.AddValue(StartupAction);
        hash.AddValue(LogOptions);
        hash.AddValue(EnableTunnelLifecycleControl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
