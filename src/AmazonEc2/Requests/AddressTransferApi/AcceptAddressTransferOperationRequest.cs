using AmazonEc2.Models;

namespace AmazonEc2.Requests.AddressTransferApi;

/// <summary>
/// The inputs of the AcceptAddressTransfer operation.
/// </summary>
public sealed record AcceptAddressTransferOperationRequest
{
    public required ActionAcceptAddressTransferRequest Body { get; init; }
}
