using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record AddressTransfer
{
    /// <summary>
    /// The Elastic IP address being transferred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicIp")]
    public string? PublicIp { get; init; }

    /// <summary>
    /// The allocation ID of an Elastic IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationId")]
    public string? AllocationId { get; init; }

    /// <summary>
    /// The ID of the account that you want to transfer the Elastic IP address to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransferAccountId")]
    public string? TransferAccountId { get; init; }

    /// <summary>
    /// The timestamp when the Elastic IP address transfer expired. When the source account starts the transfer, the transfer account has seven hours to allocate the Elastic IP address to complete the transfer, or the Elastic IP address will return to its original owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransferOfferExpirationTimestamp")]
    public DateTimeOffset? TransferOfferExpirationTimestamp { get; init; }

    /// <summary>
    /// The timestamp when the Elastic IP address transfer was accepted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransferOfferAcceptedTimestamp")]
    public DateTimeOffset? TransferOfferAcceptedTimestamp { get; init; }

    /// <summary>
    /// The Elastic IP address transfer status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddressTransferStatus")]
    public AddressTransferStatus? AddressTransferStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
