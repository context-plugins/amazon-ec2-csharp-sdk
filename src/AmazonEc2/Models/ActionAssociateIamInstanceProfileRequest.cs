using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionAssociateIamInstanceProfileRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "AssociateIamInstanceProfile";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    [JsonPropertyName("IamInstanceProfile")]
    public required IamInstanceProfileSpecification IamInstanceProfile
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the instance.
    /// </summary>
    [JsonPropertyName("InstanceId")]
    public required string InstanceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
