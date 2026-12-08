using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record VpcEncryptionControl
{
    /// <summary>
    /// The ID of the VPC associated with the encryption control configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The ID of the VPC Encryption Control configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEncryptionControlId")]
    public string? VpcEncryptionControlId { get; init; }

    /// <summary>
    /// The encryption mode for the VPC Encryption Control configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Mode")]
    public ModeVpcEncryptionControl? Mode { get; init; }

    /// <summary>
    /// The current state of the VPC Encryption Control configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateVpcEncryptionControl? State { get; init; }

    /// <summary>
    /// A message providing additional information about the encryption control state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateMessage")]
    public string? StateMessage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceExclusions")]
    public VpcEncryptionControlExclusions? ResourceExclusions { get; init; }

    /// <summary>
    /// The tags assigned to the VPC Encryption Control configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcEncryptionControl? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcId.ValueEquals(other.VpcId)
            && VpcEncryptionControlId.ValueEquals(other.VpcEncryptionControlId)
            && Mode.ValueEquals(other.Mode)
            && State.ValueEquals(other.State)
            && StateMessage.ValueEquals(other.StateMessage)
            && ResourceExclusions.ValueEquals(other.ResourceExclusions)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcId);
        hash.AddValue(VpcEncryptionControlId);
        hash.AddValue(Mode);
        hash.AddValue(State);
        hash.AddValue(StateMessage);
        hash.AddValue(ResourceExclusions);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
