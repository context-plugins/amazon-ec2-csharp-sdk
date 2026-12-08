<!-- Generated file — do not edit; regenerated with the SDK. -->

# SpotFleetRequest — operations

Accessor: `client.SpotFleetRequest` · Source: `src/AmazonEc2/Api/SpotFleetRequest.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelSpotFleetRequests

- **Auth**: `options.Sigv4`
- **Signature**: `CancelSpotFleetRequests(CancelSpotFleetRequestsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CancelSpotFleetRequestsOperationRequest` | `src/AmazonEc2/Requests/SpotFleetRequest/CancelSpotFleetRequestsOperationRequest.cs` |
| `ActionCancelSpotFleetRequestsRequest` | `src/AmazonEc2/Models/ActionCancelSpotFleetRequestsRequest.cs` |

### DescribeSpotFleetRequests

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSpotFleetRequests(DescribeSpotFleetRequestsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeSpotFleetRequestsOperationRequest` | `src/AmazonEc2/Requests/SpotFleetRequest/DescribeSpotFleetRequestsOperationRequest.cs` |
| `ActionDescribeSpotFleetRequestsRequest` | `src/AmazonEc2/Models/ActionDescribeSpotFleetRequestsRequest.cs` |

### ModifySpotFleetRequest

- **Auth**: `options.Sigv4`
- **Signature**: `ModifySpotFleetRequest(ModifySpotFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifySpotFleetRequest` | `src/AmazonEc2/Requests/SpotFleetRequest/ModifySpotFleetRequest.cs` |
| `ActionModifySpotFleetRequestRequest` | `src/AmazonEc2/Models/ActionModifySpotFleetRequestRequest.cs` |

