using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCancelSpotFleetRequestsRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CancelSpotFleetRequests";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The IDs of the Spot Fleet requests. Constraint: You can specify up to 100 IDs in a single request.
    /// </summary>
    [JsonPropertyName("SpotFleetRequestIds")]
    public required IReadOnlyList<string> SpotFleetRequestIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether to terminate the associated instances when the Spot Fleet request is canceled. The default is to terminate the instances. To let the instances continue to run after the Spot Fleet request is canceled, specify no-terminate-instances.
    /// </summary>
    [JsonPropertyName("TerminateInstances")]
    public required bool TerminateInstances { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCancelSpotFleetRequestsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && SpotFleetRequestIds.ValueEquals(other.SpotFleetRequestIds)
            && TerminateInstances.ValueEquals(other.TerminateInstances)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(SpotFleetRequestIds);
        hash.AddValue(TerminateInstances);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
