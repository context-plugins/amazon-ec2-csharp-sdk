using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifyTrafficMirrorFilterNetworkServicesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyTrafficMirrorFilterNetworkServices";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the Traffic Mirror filter.
    /// </summary>
    [JsonPropertyName("TrafficMirrorFilterId")]
    public required string TrafficMirrorFilterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The network service, for example Amazon DNS, that you want to mirror.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddNetworkServices")]
    public IReadOnlyList<AddNetworkService>? AddNetworkServices { get; init; }

    /// <summary>
    /// The network service, for example Amazon DNS, that you no longer want to mirror.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveNetworkServices")]
    public IReadOnlyList<RemoveNetworkService>? RemoveNetworkServices { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyTrafficMirrorFilterNetworkServicesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && TrafficMirrorFilterId.ValueEquals(other.TrafficMirrorFilterId)
            && AddNetworkServices.ValueEquals(other.AddNetworkServices)
            && RemoveNetworkServices.ValueEquals(other.RemoveNetworkServices)
            && DryRun.ValueEquals(other.DryRun)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(TrafficMirrorFilterId);
        hash.AddValue(AddNetworkServices);
        hash.AddValue(RemoveNetworkServices);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
