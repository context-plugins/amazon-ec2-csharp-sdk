using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionAttachNetworkInterfaceRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "AttachNetworkInterface";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The index of the network card. Some instance types support multiple network cards. The primary network interface must be assigned to network card index 0. The default is network card index 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkCardIndex")]
    public int? NetworkCardIndex { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnaSrdSpecification")]
    public EnaSrdSpecification? EnaSrdSpecification { get; init; }

    /// <summary>
    /// The number of ENA queues to be created with the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnaQueueCount")]
    public int? EnaQueueCount { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the network interface.
    /// </summary>
    [JsonPropertyName("NetworkInterfaceId")]
    public required string NetworkInterfaceId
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

    /// <summary>
    /// The index of the device for the network interface attachment.
    /// </summary>
    [JsonPropertyName("DeviceIndex")]
    public required int DeviceIndex { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
