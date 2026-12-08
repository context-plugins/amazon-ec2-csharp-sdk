using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ImportInstanceLaunchSpecification
{
    /// <summary>
    /// The architecture of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Architecture")]
    public ArchitectureImportInstanceLaunchSpecification? Architecture { get; init; }

    /// <summary>
    /// The security group names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupNames")]
    public IReadOnlyList<string>? GroupNames { get; init; }

    /// <summary>
    /// The security group IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupIds")]
    public IReadOnlyList<string>? GroupIds { get; init; }

    /// <summary>
    /// Reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalInfo")]
    public string? AdditionalInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserData")]
    public UserData? UserData { get; init; }

    /// <summary>
    /// The instance type. For more information about the instance types that you can import, see Instance Types in the VM Import/Export User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceTypeImportInstanceLaunchSpecification? InstanceType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Placement")]
    public Placement? Placement { get; init; }

    /// <summary>
    /// Indicates whether monitoring is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Monitoring")]
    public bool? Monitoring { get; init; }

    /// <summary>
    /// [EC2-VPC] The ID of the subnet in which to launch the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// Indicates whether an instance stops or terminates when you initiate shutdown from the instance (using the operating system command for system shutdown).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceInitiatedShutdownBehavior")]
    public InstanceInitiatedShutdownBehavior? InstanceInitiatedShutdownBehavior { get; init; }

    /// <summary>
    /// [EC2-VPC] An available IP address from the IP address range of the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddress")]
    public string? PrivateIpAddress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ImportInstanceLaunchSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Architecture.ValueEquals(other.Architecture)
            && GroupNames.ValueEquals(other.GroupNames)
            && GroupIds.ValueEquals(other.GroupIds)
            && AdditionalInfo.ValueEquals(other.AdditionalInfo)
            && UserData.ValueEquals(other.UserData)
            && InstanceType.ValueEquals(other.InstanceType)
            && Placement.ValueEquals(other.Placement)
            && Monitoring.ValueEquals(other.Monitoring)
            && SubnetId.ValueEquals(other.SubnetId)
            && InstanceInitiatedShutdownBehavior.ValueEquals(other.InstanceInitiatedShutdownBehavior)
            && PrivateIpAddress.ValueEquals(other.PrivateIpAddress)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Architecture);
        hash.AddValue(GroupNames);
        hash.AddValue(GroupIds);
        hash.AddValue(AdditionalInfo);
        hash.AddValue(UserData);
        hash.AddValue(InstanceType);
        hash.AddValue(Placement);
        hash.AddValue(Monitoring);
        hash.AddValue(SubnetId);
        hash.AddValue(InstanceInitiatedShutdownBehavior);
        hash.AddValue(PrivateIpAddress);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
