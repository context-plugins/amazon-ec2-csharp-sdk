using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record AthenaIntegration
{
    /// <summary>
    /// The location in Amazon S3 to store the generated CloudFormation template.
    /// </summary>
    [JsonPropertyName("IntegrationResultS3DestinationArn")]
    public required string IntegrationResultS3DestinationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The schedule for adding new partitions to the table.
    /// </summary>
    [JsonPropertyName("PartitionLoadFrequency")]
    public required PartitionLoadFrequency PartitionLoadFrequency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The start date for the partition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartitionStartDate")]
    public DateTimeOffset? PartitionStartDate { get; init; }

    /// <summary>
    /// The end date for the partition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartitionEndDate")]
    public DateTimeOffset? PartitionEndDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
