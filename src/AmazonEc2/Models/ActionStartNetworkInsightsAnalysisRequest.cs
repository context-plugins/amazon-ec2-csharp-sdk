using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionStartNetworkInsightsAnalysisRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "StartNetworkInsightsAnalysis";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the path.
    /// </summary>
    [JsonPropertyName("NetworkInsightsPathId")]
    public required string NetworkInsightsPathId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The member accounts that contain resources that the path can traverse.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalAccounts")]
    public IReadOnlyList<string>? AdditionalAccounts { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARN) of the resources that the path must traverse.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilterInArns")]
    public IReadOnlyList<string>? FilterInArns { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARN) of the resources that the path will ignore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilterOutArns")]
    public IReadOnlyList<string>? FilterOutArns { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The tags to apply.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the request. For more information, see How to ensure idempotency.
    /// </summary>
    [JsonPropertyName("ClientToken")]
    public required string ClientToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionStartNetworkInsightsAnalysisRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && NetworkInsightsPathId.ValueEquals(other.NetworkInsightsPathId)
            && AdditionalAccounts.ValueEquals(other.AdditionalAccounts)
            && FilterInArns.ValueEquals(other.FilterInArns)
            && FilterOutArns.ValueEquals(other.FilterOutArns)
            && DryRun.ValueEquals(other.DryRun)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(NetworkInsightsPathId);
        hash.AddValue(AdditionalAccounts);
        hash.AddValue(FilterInArns);
        hash.AddValue(FilterOutArns);
        hash.AddValue(DryRun);
        hash.AddValue(TagSpecifications);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
