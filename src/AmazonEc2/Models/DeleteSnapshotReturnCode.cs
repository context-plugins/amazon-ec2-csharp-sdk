using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record DeleteSnapshotReturnCode
{
    /// <summary>
    /// The ID of the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotId")]
    public string? SnapshotId { get; init; }

    /// <summary>
    /// The result code from the snapshot deletion attempt. Possible values: success - The snapshot was successfully deleted. skipped - The snapshot was not deleted because it's associated with other AMIs. missing-permissions - The snapshot was not deleted because the role lacks DeleteSnapshot permissions. For more information, see How Amazon EBS works with IAM. internal-error - The snapshot was not deleted due to a server error. client-error - The snapshot was not deleted due to a client configuration error. For details about an error, check the DeleteSnapshot event in the CloudTrail event history. F
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnCode")]
    public ReturnCode? ReturnCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
