using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionCreateMacSystemIntegrityProtectionModificationTaskRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateMacSystemIntegrityProtectionModificationTask";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the request. For more information, see Ensuring Idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the Amazon EC2 Mac instance.
    /// </summary>
    [JsonPropertyName("InstanceId")]
    public required string InstanceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// [Apple silicon Mac instances only] Specifies the following credentials: Internal disk administrative user Username - Only the default administrative user (aws-managed-user) is supported and it is used by default. You can't specify a different administrative user. Password - If you did not change the default password for aws-managed-user, specify the default password, which is blank. Otherwise, specify your password. Amazon EBS root volume administrative user Username - If you did not change the default administrative user, specify ec2-user. Otherwise, specify the username for your administrati
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MacCredentials")]
    public string? MacCredentials { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MacSystemIntegrityProtectionConfiguration")]
    public MacSystemIntegrityProtectionConfigurationRequest? MacSystemIntegrityProtectionConfiguration { get; init; }

    /// <summary>
    /// Specifies the overall SIP status for the instance. To enable all SIP settings, specify enabled. To disable all SIP settings, specify disabled.
    /// </summary>
    [JsonPropertyName("MacSystemIntegrityProtectionStatus")]
    public required MacSystemIntegrityProtectionStatus MacSystemIntegrityProtectionStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies tags to apply to the SIP modification task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateMacSystemIntegrityProtectionModificationTaskRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ClientToken.ValueEquals(other.ClientToken)
            && DryRun.ValueEquals(other.DryRun)
            && InstanceId.ValueEquals(other.InstanceId)
            && MacCredentials.ValueEquals(other.MacCredentials)
            && MacSystemIntegrityProtectionConfiguration.ValueEquals(other.MacSystemIntegrityProtectionConfiguration)
            && MacSystemIntegrityProtectionStatus.ValueEquals(other.MacSystemIntegrityProtectionStatus)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(ClientToken);
        hash.AddValue(DryRun);
        hash.AddValue(InstanceId);
        hash.AddValue(MacCredentials);
        hash.AddValue(MacSystemIntegrityProtectionConfiguration);
        hash.AddValue(MacSystemIntegrityProtectionStatus);
        hash.AddValue(TagSpecifications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
