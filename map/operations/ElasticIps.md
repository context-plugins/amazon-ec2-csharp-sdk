<!-- Generated file — do not edit; regenerated with the SDK. -->

# ElasticIps — operations

Accessor: `client.ElasticIps` · Source: `src/AmazonEc2/Api/ElasticIps.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AllocateAddress

- **Auth**: `options.Sigv4`
- **Signature**: `AllocateAddress(AllocateAddressOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AllocateAddressOperationRequest` | `src/AmazonEc2/Requests/ElasticIps/AllocateAddressOperationRequest.cs` |
| `ActionAllocateAddressRequest` | `src/AmazonEc2/Models/ActionAllocateAddressRequest.cs` |

### AssociateAddress

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateAddress(AssociateAddressOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AssociateAddressOperationRequest` | `src/AmazonEc2/Requests/ElasticIps/AssociateAddressOperationRequest.cs` |
| `ActionAssociateAddressRequest` | `src/AmazonEc2/Models/ActionAssociateAddressRequest.cs` |

### ReleaseAddress

- **Auth**: `options.Sigv4`
- **Signature**: `ReleaseAddress(ReleaseAddressOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ReleaseAddressOperationRequest` | `src/AmazonEc2/Requests/ElasticIps/ReleaseAddressOperationRequest.cs` |
| `ActionReleaseAddressRequest` | `src/AmazonEc2/Models/ActionReleaseAddressRequest.cs` |

