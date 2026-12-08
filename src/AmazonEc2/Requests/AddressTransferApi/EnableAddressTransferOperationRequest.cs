using AmazonEc2.Models;

namespace AmazonEc2.Requests.AddressTransferApi;

/// <summary>
/// The inputs of the EnableAddressTransfer operation.
/// </summary>
public sealed record EnableAddressTransferOperationRequest
{
    public required ActionEnableAddressTransferRequest Body { get; init; }
}
