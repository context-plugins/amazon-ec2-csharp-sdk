using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionCreateInstanceExportTaskRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateInstanceExportTask";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The tags to apply to the export instance task during creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// A description for the conversion task or the resource being exported. The maximum length is 255 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ID of the instance.
    /// </summary>
    [JsonPropertyName("InstanceId")]
    public required string InstanceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The target virtualization environment.
    /// </summary>
    [JsonPropertyName("TargetEnvironment")]
    public required TargetEnvironment TargetEnvironment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("ExportToS3Task")]
    public required ExportToS3TaskSpecification ExportToS3Task
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateInstanceExportTaskRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && Description.ValueEquals(other.Description)
            && InstanceId.ValueEquals(other.InstanceId)
            && TargetEnvironment.ValueEquals(other.TargetEnvironment)
            && ExportToS3Task.ValueEquals(other.ExportToS3Task)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(TagSpecifications);
        hash.AddValue(Description);
        hash.AddValue(InstanceId);
        hash.AddValue(TargetEnvironment);
        hash.AddValue(ExportToS3Task);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
