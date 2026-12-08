using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionDisassociateIamInstanceProfileRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DisassociateIamInstanceProfile";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the IAM instance profile association.
    /// </summary>
    [JsonPropertyName("AssociationId")]
    public required string AssociationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
