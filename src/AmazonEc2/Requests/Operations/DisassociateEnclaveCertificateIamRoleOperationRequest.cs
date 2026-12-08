using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateEnclaveCertificateIamRole operation.
/// </summary>
public sealed record DisassociateEnclaveCertificateIamRoleOperationRequest
{
    public required ActionDisassociateEnclaveCertificateIamRoleRequest Body { get; init; }
}
