using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionModifyReservedInstancesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyReservedInstances";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The IDs of the Reserved Instances to modify.
    /// </summary>
    [JsonPropertyName("ReservedInstancesIds")]
    public required IReadOnlyList<string> ReservedInstancesIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive token you provide to ensure idempotency of your modification request. For more information, see Ensuring Idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The configuration settings for the Reserved Instances to modify.
    /// </summary>
    [JsonPropertyName("TargetConfigurations")]
    public required IReadOnlyList<ReservedInstancesConfiguration> TargetConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyReservedInstancesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ReservedInstancesIds.ValueEquals(other.ReservedInstancesIds)
            && ClientToken.ValueEquals(other.ClientToken)
            && TargetConfigurations.ValueEquals(other.TargetConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(ReservedInstancesIds);
        hash.AddValue(ClientToken);
        hash.AddValue(TargetConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
