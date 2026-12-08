<!-- Generated file — do not edit; regenerated with the SDK. -->

# IpamByoasn — operations

Accessor: `client.IpamByoasn` · Source: `src/AmazonEc2/Api/IpamByoasn.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateIpamByoasn

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateIpamByoasn(AssociateIpamByoasnOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AssociateIpamByoasnOperationRequest` | `src/AmazonEc2/Requests/IpamByoasn/AssociateIpamByoasnOperationRequest.cs` |
| `ActionAssociateIpamByoasnRequest` | `src/AmazonEc2/Models/ActionAssociateIpamByoasnRequest.cs` |

### DescribeIpamByoasn

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIpamByoasn(DescribeIpamByoasnOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeIpamByoasnOperationRequest` | `src/AmazonEc2/Requests/IpamByoasn/DescribeIpamByoasnOperationRequest.cs` |
| `ActionDescribeIpamByoasnRequest` | `src/AmazonEc2/Models/ActionDescribeIpamByoasnRequest.cs` |

### DisassociateIpamByoasn

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateIpamByoasn(DisassociateIpamByoasnOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DisassociateIpamByoasnOperationRequest` | `src/AmazonEc2/Requests/IpamByoasn/DisassociateIpamByoasnOperationRequest.cs` |
| `ActionDisassociateIpamByoasnRequest` | `src/AmazonEc2/Models/ActionDisassociateIpamByoasnRequest.cs` |

