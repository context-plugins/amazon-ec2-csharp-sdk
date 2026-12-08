<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifiedAccessEndpointApi — operations

Accessor: `client.VerifiedAccessEndpointApi` · Source: `src/AmazonEc2/Api/VerifiedAccessEndpointApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVerifiedAccessEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVerifiedAccessEndpoint(CreateVerifiedAccessEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateVerifiedAccessEndpointOperationRequest` | `src/AmazonEc2/Requests/VerifiedAccessEndpointApi/CreateVerifiedAccessEndpointOperationRequest.cs` |
| `ActionCreateVerifiedAccessEndpointRequest` | `src/AmazonEc2/Models/ActionCreateVerifiedAccessEndpointRequest.cs` |

### DeleteVerifiedAccessEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVerifiedAccessEndpoint(DeleteVerifiedAccessEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteVerifiedAccessEndpointOperationRequest` | `src/AmazonEc2/Requests/VerifiedAccessEndpointApi/DeleteVerifiedAccessEndpointOperationRequest.cs` |
| `ActionDeleteVerifiedAccessEndpointRequest` | `src/AmazonEc2/Models/ActionDeleteVerifiedAccessEndpointRequest.cs` |

### DescribeVerifiedAccessEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVerifiedAccessEndpoints(DescribeVerifiedAccessEndpointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeVerifiedAccessEndpointsOperationRequest` | `src/AmazonEc2/Requests/VerifiedAccessEndpointApi/DescribeVerifiedAccessEndpointsOperationRequest.cs` |
| `ActionDescribeVerifiedAccessEndpointsRequest` | `src/AmazonEc2/Models/ActionDescribeVerifiedAccessEndpointsRequest.cs` |

### ModifyVerifiedAccessEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyVerifiedAccessEndpoint(ModifyVerifiedAccessEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyVerifiedAccessEndpointOperationRequest` | `src/AmazonEc2/Requests/VerifiedAccessEndpointApi/ModifyVerifiedAccessEndpointOperationRequest.cs` |
| `ActionModifyVerifiedAccessEndpointRequest` | `src/AmazonEc2/Models/ActionModifyVerifiedAccessEndpointRequest.cs` |

