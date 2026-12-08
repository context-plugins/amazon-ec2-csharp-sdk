using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record GetSerialConsoleAccessStatusResult
{
    /// <summary>
    /// If true, access to the EC2 serial console of all instances is enabled for your account. If false, access to the EC2 serial console of all instances is disabled for your account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SerialConsoleAccessEnabled")]
    public bool? SerialConsoleAccessEnabled { get; init; }

    /// <summary>
    /// The entity that manages access to the serial console. Possible values include: account - Access is managed by the account. declarative-policy - Access is managed by a declarative policy and can't be modified by the account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedBy")]
    public ManagedByGetSerialConsoleAccessStatusResult? ManagedBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
