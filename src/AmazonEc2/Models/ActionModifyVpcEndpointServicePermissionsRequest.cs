using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionModifyVpcEndpointServicePermissionsRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyVpcEndpointServicePermissions";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the service.
    /// </summary>
    [JsonPropertyName("ServiceId")]
    public required string ServiceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Names (ARN) of the principals. Permissions are granted to the principals in this list. To grant permissions to all principals, specify an asterisk (*).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddAllowedPrincipals")]
    public IReadOnlyList<string>? AddAllowedPrincipals { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARN) of the principals. Permissions are revoked for principals in this list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveAllowedPrincipals")]
    public IReadOnlyList<string>? RemoveAllowedPrincipals { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyVpcEndpointServicePermissionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && ServiceId.ValueEquals(other.ServiceId)
            && AddAllowedPrincipals.ValueEquals(other.AddAllowedPrincipals)
            && RemoveAllowedPrincipals.ValueEquals(other.RemoveAllowedPrincipals)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(ServiceId);
        hash.AddValue(AddAllowedPrincipals);
        hash.AddValue(RemoveAllowedPrincipals);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
