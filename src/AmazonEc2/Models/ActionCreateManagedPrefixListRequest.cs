using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCreateManagedPrefixListRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateManagedPrefixList";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// A name for the prefix list. Constraints: Up to 255 characters in length. The name cannot start with com.amazonaws.
    /// </summary>
    [JsonPropertyName("PrefixListName")]
    public required string PrefixListName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One or more entries for the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Entries")]
    public IReadOnlyList<AddPrefixListEntry>? Entries { get; init; }

    /// <summary>
    /// The maximum number of entries for the prefix list.
    /// </summary>
    [JsonPropertyName("MaxEntries")]
    public required int MaxEntries { get; init; }

    /// <summary>
    /// The tags to apply to the prefix list during creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// The IP address type. Valid Values: IPv4 | IPv6
    /// </summary>
    [JsonPropertyName("AddressFamily")]
    public required string AddressFamily
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unique, case-sensitive identifier you provide to ensure the idempotency of the request. For more information, see Ensuring idempotency. Constraints: Up to 255 UTF-8 characters in length.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateManagedPrefixListRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && PrefixListName.ValueEquals(other.PrefixListName)
            && Entries.ValueEquals(other.Entries)
            && MaxEntries.ValueEquals(other.MaxEntries)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && AddressFamily.ValueEquals(other.AddressFamily)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(PrefixListName);
        hash.AddValue(Entries);
        hash.AddValue(MaxEntries);
        hash.AddValue(TagSpecifications);
        hash.AddValue(AddressFamily);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
