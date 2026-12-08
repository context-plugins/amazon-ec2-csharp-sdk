using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record TunnelOption
{
    /// <summary>
    /// The external IP address of the VPN tunnel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutsideIpAddress")]
    public string? OutsideIpAddress { get; init; }

    /// <summary>
    /// The range of inside IPv4 addresses for the tunnel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TunnelInsideCidr")]
    public string? TunnelInsideCidr { get; init; }

    /// <summary>
    /// The range of inside IPv6 addresses for the tunnel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TunnelInsideIpv6Cidr")]
    public string? TunnelInsideIpv6Cidr { get; init; }

    /// <summary>
    /// The pre-shared key (PSK) to establish initial authentication between the virtual private gateway and the customer gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreSharedKey")]
    public string? PreSharedKey { get; init; }

    /// <summary>
    /// The lifetime for phase 1 of the IKE negotiation, in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase1LifetimeSeconds")]
    public int? Phase1LifetimeSeconds { get; init; }

    /// <summary>
    /// The lifetime for phase 2 of the IKE negotiation, in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase2LifetimeSeconds")]
    public int? Phase2LifetimeSeconds { get; init; }

    /// <summary>
    /// The margin time, in seconds, before the phase 2 lifetime expires, during which the Amazon Web Services side of the VPN connection performs an IKE rekey.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RekeyMarginTimeSeconds")]
    public int? RekeyMarginTimeSeconds { get; init; }

    /// <summary>
    /// The percentage of the rekey window determined by RekeyMarginTimeSeconds during which the rekey time is randomly selected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RekeyFuzzPercentage")]
    public int? RekeyFuzzPercentage { get; init; }

    /// <summary>
    /// The number of packets in an IKE replay window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplayWindowSize")]
    public int? ReplayWindowSize { get; init; }

    /// <summary>
    /// The number of seconds after which a DPD timeout occurs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DpdTimeoutSeconds")]
    public int? DpdTimeoutSeconds { get; init; }

    /// <summary>
    /// The action to take after a DPD timeout occurs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DpdTimeoutAction")]
    public string? DpdTimeoutAction { get; init; }

    /// <summary>
    /// The permitted encryption algorithms for the VPN tunnel for phase 1 IKE negotiations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase1EncryptionAlgorithms")]
    public IReadOnlyList<Phase1EncryptionAlgorithmsListValue>? Phase1EncryptionAlgorithms { get; init; }

    /// <summary>
    /// The permitted encryption algorithms for the VPN tunnel for phase 2 IKE negotiations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase2EncryptionAlgorithms")]
    public IReadOnlyList<Phase2EncryptionAlgorithmsListValue>? Phase2EncryptionAlgorithms { get; init; }

    /// <summary>
    /// The permitted integrity algorithms for the VPN tunnel for phase 1 IKE negotiations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase1IntegrityAlgorithms")]
    public IReadOnlyList<Phase1IntegrityAlgorithmsListValue>? Phase1IntegrityAlgorithms { get; init; }

    /// <summary>
    /// The permitted integrity algorithms for the VPN tunnel for phase 2 IKE negotiations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase2IntegrityAlgorithms")]
    public IReadOnlyList<Phase2IntegrityAlgorithmsListValue>? Phase2IntegrityAlgorithms { get; init; }

    /// <summary>
    /// The permitted Diffie-Hellman group numbers for the VPN tunnel for phase 1 IKE negotiations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase1DHGroupNumbers")]
    public IReadOnlyList<Phase1DhGroupNumbersListValue>? Phase1DhGroupNumbers { get; init; }

    /// <summary>
    /// The permitted Diffie-Hellman group numbers for the VPN tunnel for phase 2 IKE negotiations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase2DHGroupNumbers")]
    public IReadOnlyList<Phase2DhGroupNumbersListValue>? Phase2DhGroupNumbers { get; init; }

    /// <summary>
    /// The IKE versions that are permitted for the VPN tunnel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IkeVersions")]
    public IReadOnlyList<IkeVersionsListValue>? IkeVersions { get; init; }

    /// <summary>
    /// The action to take when the establishing the VPN tunnels for a VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartupAction")]
    public string? StartupAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogOptions")]
    public VpnTunnelLogOptions? LogOptions { get; init; }

    /// <summary>
    /// Status of tunnel endpoint lifecycle control feature.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableTunnelLifecycleControl")]
    public bool? EnableTunnelLifecycleControl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TunnelOption? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OutsideIpAddress.ValueEquals(other.OutsideIpAddress)
            && TunnelInsideCidr.ValueEquals(other.TunnelInsideCidr)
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
        hash.AddValue(OutsideIpAddress);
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
