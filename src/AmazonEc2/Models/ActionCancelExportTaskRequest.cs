using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCancelExportTaskRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CancelExportTask";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the export task. This is the ID returned by the CreateInstanceExportTask and ExportImage operations.
    /// </summary>
    [JsonPropertyName("ExportTaskId")]
    public required string ExportTaskId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
