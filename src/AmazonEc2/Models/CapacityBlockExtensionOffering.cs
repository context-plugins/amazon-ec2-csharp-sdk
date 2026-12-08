using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CapacityBlockExtensionOffering
{
    /// <summary>
    /// The ID of the Capacity Block extension offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlockExtensionOfferingId")]
    public string? CapacityBlockExtensionOfferingId { get; init; }

    /// <summary>
    /// The instance type of the Capacity Block that will be extended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// The number of instances in the Capacity Block extension offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCount")]
    public int? InstanceCount { get; init; }

    /// <summary>
    /// The Availability Zone of the Capacity Block that will be extended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The Availability Zone ID of the Capacity Block that will be extended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The start date of the Capacity Block that will be extended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// The date and time at which the Capacity Block extension will start. This date is also the same as the end date of the Capacity Block that will be extended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlockExtensionStartDate")]
    public DateTimeOffset? CapacityBlockExtensionStartDate { get; init; }

    /// <summary>
    /// The date and time at which the Capacity Block extension expires. When a Capacity Block expires, the reserved capacity is released and you can no longer launch instances into it. The Capacity Block's state changes to expired when it reaches its end date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlockExtensionEndDate")]
    public DateTimeOffset? CapacityBlockExtensionEndDate { get; init; }

    /// <summary>
    /// The amount of time of the Capacity Block extension offering in hours.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlockExtensionDurationHours")]
    public int? CapacityBlockExtensionDurationHours { get; init; }

    /// <summary>
    /// The total price of the Capacity Block extension offering, to be paid up front.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpfrontFee")]
    public string? UpfrontFee { get; init; }

    /// <summary>
    /// The currency of the payment for the Capacity Block extension offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrencyCode")]
    public string? CurrencyCode { get; init; }

    /// <summary>
    /// Indicates the tenancy of the Capacity Block extension offering. A Capacity Block can have one of the following tenancy settings: default - The Capacity Block is created on hardware that is shared with other Amazon Web Services accounts. dedicated - The Capacity Block is created on single-tenant hardware that is dedicated to a single Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tenancy")]
    public TenancyAmazonElasticComputeCloudOperationsApi? Tenancy { get; init; }

    /// <summary>
    /// The type of zone where the Capacity Block extension offering is available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZoneType")]
    public string? ZoneType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
