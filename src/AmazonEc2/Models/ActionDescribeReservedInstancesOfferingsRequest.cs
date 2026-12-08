using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionDescribeReservedInstancesOfferingsRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeReservedInstancesOfferings";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The Availability Zone in which the Reserved Instance can be used. Either AvailabilityZone or AvailabilityZoneId can be specified, but not both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// Include Reserved Instance Marketplace offerings in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeMarketplace")]
    public bool? IncludeMarketplace { get; init; }

    /// <summary>
    /// The instance type that the reservation will cover (for example, m1.small). For more information, see Amazon EC2 instance types in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceTypeVariantNxayrn? InstanceType { get; init; }

    /// <summary>
    /// The maximum duration (in seconds) to filter when searching for offerings. Default: 94608000 (3 years)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxDuration")]
    public int? MaxDuration { get; init; }

    /// <summary>
    /// The maximum number of instances to filter when searching for offerings. Default: 20
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxInstanceCount")]
    public int? MaxInstanceCount { get; init; }

    /// <summary>
    /// The minimum duration (in seconds) to filter when searching for offerings. Default: 2592000 (1 month)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinDuration")]
    public int? MinDuration { get; init; }

    /// <summary>
    /// The offering class of the Reserved Instance. Can be standard or convertible.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OfferingClass")]
    public OfferingClass? OfferingClass { get; init; }

    /// <summary>
    /// The Reserved Instance product platform description. Instances that include (Amazon VPC) in the description are for use with Amazon VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductDescription")]
    public ProductDescription? ProductDescription { get; init; }

    /// <summary>
    /// One or more Reserved Instances offering IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedInstancesOfferingIds")]
    public IReadOnlyList<string>? ReservedInstancesOfferingIds { get; init; }

    /// <summary>
    /// The ID of the Availability Zone. Either AvailabilityZone or AvailabilityZoneId can be specified, but not both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// One or more filters. availability-zone - The Availability Zone where the Reserved Instance can be used. availability-zone-id - The ID of the Availability Zone where the Reserved Instance can be used. duration - The duration of the Reserved Instance (for example, one year or three years), in seconds (31536000 | 94608000). fixed-price - The purchase price of the Reserved Instance (for example, 9800.0). instance-type - The instance type that is covered by the reservation. marketplace - Set to true to show only Reserved Instance Marketplace offerings. When this filter is not used, which is the def
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Filters")]
    public IReadOnlyList<Filter>? Filters { get; init; }

    /// <summary>
    /// The tenancy of the instances covered by the reservation. A Reserved Instance with a tenancy of dedicated is applied to instances that run in a VPC on single-tenant hardware (i.e., Dedicated Instances). Important: The host value cannot be used with this parameter. Use the default or dedicated values only. Default: default
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTenancy")]
    public InstanceTenancyVariantVharjs? InstanceTenancy { get; init; }

    /// <summary>
    /// The Reserved Instance offering type. If you are using tools that predate the 2011-11-01 API version, you only have access to the Medium Utilization Reserved Instance offering type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OfferingType")]
    public OfferingType? OfferingType { get; init; }

    /// <summary>
    /// The token to retrieve the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return for the request in a single page. The remaining results of the initial request can be seen by sending another request with the returned NextToken value. The maximum is 100. Default: 100
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionDescribeReservedInstancesOfferingsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && IncludeMarketplace.ValueEquals(other.IncludeMarketplace)
            && InstanceType.ValueEquals(other.InstanceType)
            && MaxDuration.ValueEquals(other.MaxDuration)
            && MaxInstanceCount.ValueEquals(other.MaxInstanceCount)
            && MinDuration.ValueEquals(other.MinDuration)
            && OfferingClass.ValueEquals(other.OfferingClass)
            && ProductDescription.ValueEquals(other.ProductDescription)
            && ReservedInstancesOfferingIds.ValueEquals(other.ReservedInstancesOfferingIds)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && DryRun.ValueEquals(other.DryRun)
            && Filters.ValueEquals(other.Filters)
            && InstanceTenancy.ValueEquals(other.InstanceTenancy)
            && OfferingType.ValueEquals(other.OfferingType)
            && NextToken.ValueEquals(other.NextToken)
            && MaxResults.ValueEquals(other.MaxResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(IncludeMarketplace);
        hash.AddValue(InstanceType);
        hash.AddValue(MaxDuration);
        hash.AddValue(MaxInstanceCount);
        hash.AddValue(MinDuration);
        hash.AddValue(OfferingClass);
        hash.AddValue(ProductDescription);
        hash.AddValue(ReservedInstancesOfferingIds);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(DryRun);
        hash.AddValue(Filters);
        hash.AddValue(InstanceTenancy);
        hash.AddValue(OfferingType);
        hash.AddValue(NextToken);
        hash.AddValue(MaxResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
