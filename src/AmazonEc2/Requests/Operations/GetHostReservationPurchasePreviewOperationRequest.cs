using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetHostReservationPurchasePreview operation.
/// </summary>
public sealed record GetHostReservationPurchasePreviewOperationRequest
{
    public required ActionGetHostReservationPurchasePreviewRequest Body { get; init; }
}
