using AmazonEc2.Models;

namespace AmazonEc2.Requests.FpgaImageAttributeApi;

/// <summary>
/// The inputs of the ModifyFpgaImageAttribute operation.
/// </summary>
public sealed record ModifyFpgaImageAttributeOperationRequest
{
    public required ActionModifyFpgaImageAttributeRequest Body { get; init; }
}
