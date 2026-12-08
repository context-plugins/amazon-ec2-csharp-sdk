using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CreateFlowLogsResult
{
    /// <summary>
    /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The IDs of the flow logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowLogIds")]
    public IReadOnlyList<string>? FlowLogIds { get; init; }

    /// <summary>
    /// Information about the flow logs that could not be created successfully.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unsuccessful")]
    public IReadOnlyList<UnsuccessfulItem>? Unsuccessful { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateFlowLogsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && FlowLogIds.ValueEquals(other.FlowLogIds)
            && Unsuccessful.ValueEquals(other.Unsuccessful)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(FlowLogIds);
        hash.AddValue(Unsuccessful);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
