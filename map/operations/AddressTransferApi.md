<!-- Generated file — do not edit; regenerated with the SDK. -->

# AddressTransferApi — operations

Accessor: `client.AddressTransferApi` · Source: `src/AmazonEc2/Api/AddressTransferApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptAddressTransfer

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptAddressTransfer(AcceptAddressTransferOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AcceptAddressTransferOperationRequest` | `src/AmazonEc2/Requests/AddressTransferApi/AcceptAddressTransferOperationRequest.cs` |
| `ActionAcceptAddressTransferRequest` | `src/AmazonEc2/Models/ActionAcceptAddressTransferRequest.cs` |

### DescribeAddressTransfers

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAddressTransfers(DescribeAddressTransfersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeAddressTransfersOperationRequest` | `src/AmazonEc2/Requests/AddressTransferApi/DescribeAddressTransfersOperationRequest.cs` |
| `ActionDescribeAddressTransfersRequest` | `src/AmazonEc2/Models/ActionDescribeAddressTransfersRequest.cs` |

### DisableAddressTransfer

- **Auth**: `options.Sigv4`
- **Signature**: `DisableAddressTransfer(DisableAddressTransferOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DisableAddressTransferOperationRequest` | `src/AmazonEc2/Requests/AddressTransferApi/DisableAddressTransferOperationRequest.cs` |
| `ActionDisableAddressTransferRequest` | `src/AmazonEc2/Models/ActionDisableAddressTransferRequest.cs` |

### EnableAddressTransfer

- **Auth**: `options.Sigv4`
- **Signature**: `EnableAddressTransfer(EnableAddressTransferOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `EnableAddressTransferOperationRequest` | `src/AmazonEc2/Requests/AddressTransferApi/EnableAddressTransferOperationRequest.cs` |
| `ActionEnableAddressTransferRequest` | `src/AmazonEc2/Models/ActionEnableAddressTransferRequest.cs` |

