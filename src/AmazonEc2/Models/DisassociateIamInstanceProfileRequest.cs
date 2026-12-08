using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DisassociateIamInstanceProfileRequest
{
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
