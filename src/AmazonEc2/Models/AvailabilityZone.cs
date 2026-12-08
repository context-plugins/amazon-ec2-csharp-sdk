using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record AvailabilityZone
{
    /// <summary>
    /// For Availability Zones, this parameter always has the value of opt-in-not-required. For Local Zones and Wavelength Zones, this parameter is the opt-in status. The possible values are opted-in and not-opted-in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OptInStatus")]
    public OptInStatus? OptInStatus { get; init; }

    /// <summary>
    /// Any messages about the Availability Zone, Local Zone, or Wavelength Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Messages")]
    public IReadOnlyList<AvailabilityZoneMessage>? Messages { get; init; }

    /// <summary>
    /// The name of the Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionName")]
    public string? RegionName { get; init; }

    /// <summary>
    /// The name of the Availability Zone, Local Zone, or Wavelength Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZoneName")]
    public string? ZoneName { get; init; }

    /// <summary>
    /// The ID of the Availability Zone, Local Zone, or Wavelength Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZoneId")]
    public string? ZoneId { get; init; }

    /// <summary>
    /// The name of the zone group. For example: Availability Zones - us-east-1-zg-1 Local Zones - us-west-2-lax-1 Wavelength Zones - us-east-1-wl1-bos-wlz-1
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupName")]
    public string? GroupName { get; init; }

    /// <summary>
    /// The name of the network border group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkBorderGroup")]
    public string? NetworkBorderGroup { get; init; }

    /// <summary>
    /// The type of zone. Valid values: availability-zone | local-zone | wavelength-zone
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZoneType")]
    public string? ZoneType { get; init; }

    /// <summary>
    /// The name of the zone that handles some of the Local Zone or Wavelength Zone control plane operations, such as API calls.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParentZoneName")]
    public string? ParentZoneName { get; init; }

    /// <summary>
    /// The ID of the zone that handles some of the Local Zone or Wavelength Zone control plane operations, such as API calls.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParentZoneId")]
    public string? ParentZoneId { get; init; }

    /// <summary>
    /// The long name of the Availability Zone group, Local Zone group, or Wavelength Zone group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupLongName")]
    public string? GroupLongName { get; init; }

    /// <summary>
    /// The geography information for the Availability Zone or Local Zone. The geography is returned as a list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Geography")]
    public IReadOnlyList<AvailabilityZoneGeography>? Geography { get; init; }

    /// <summary>
    /// The sub-geography information for the Availability Zone or Local Zone. The sub-geography is returned as a list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubGeography")]
    public IReadOnlyList<AvailabilityZoneSubGeography>? SubGeography { get; init; }

    /// <summary>
    /// The state of the Availability Zone, Local Zone, or Wavelength Zone. The possible values are available, unavailable, and constrained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAvailabilityZone? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AvailabilityZone? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OptInStatus.ValueEquals(other.OptInStatus)
            && Messages.ValueEquals(other.Messages)
            && RegionName.ValueEquals(other.RegionName)
            && ZoneName.ValueEquals(other.ZoneName)
            && ZoneId.ValueEquals(other.ZoneId)
            && GroupName.ValueEquals(other.GroupName)
            && NetworkBorderGroup.ValueEquals(other.NetworkBorderGroup)
            && ZoneType.ValueEquals(other.ZoneType)
            && ParentZoneName.ValueEquals(other.ParentZoneName)
            && ParentZoneId.ValueEquals(other.ParentZoneId)
            && GroupLongName.ValueEquals(other.GroupLongName)
            && Geography.ValueEquals(other.Geography)
            && SubGeography.ValueEquals(other.SubGeography)
            && State.ValueEquals(other.State)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OptInStatus);
        hash.AddValue(Messages);
        hash.AddValue(RegionName);
        hash.AddValue(ZoneName);
        hash.AddValue(ZoneId);
        hash.AddValue(GroupName);
        hash.AddValue(NetworkBorderGroup);
        hash.AddValue(ZoneType);
        hash.AddValue(ParentZoneName);
        hash.AddValue(ParentZoneId);
        hash.AddValue(GroupLongName);
        hash.AddValue(Geography);
        hash.AddValue(SubGeography);
        hash.AddValue(State);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
