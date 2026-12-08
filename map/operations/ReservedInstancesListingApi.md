<!-- Generated file — do not edit; regenerated with the SDK. -->

# ReservedInstancesListingApi — operations

Accessor: `client.ReservedInstancesListingApi` · Source: `src/AmazonEc2/Api/ReservedInstancesListingApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelReservedInstancesListing

- **Auth**: `options.Sigv4`
- **Signature**: `CancelReservedInstancesListing(CancelReservedInstancesListingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CancelReservedInstancesListingOperationRequest` | `src/AmazonEc2/Requests/ReservedInstancesListingApi/CancelReservedInstancesListingOperationRequest.cs` |
| `ActionCancelReservedInstancesListingRequest` | `src/AmazonEc2/Models/ActionCancelReservedInstancesListingRequest.cs` |

### CreateReservedInstancesListing

- **Auth**: `options.Sigv4`
- **Signature**: `CreateReservedInstancesListing(CreateReservedInstancesListingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateReservedInstancesListingOperationRequest` | `src/AmazonEc2/Requests/ReservedInstancesListingApi/CreateReservedInstancesListingOperationRequest.cs` |
| `ActionCreateReservedInstancesListingRequest` | `src/AmazonEc2/Models/ActionCreateReservedInstancesListingRequest.cs` |

### DescribeReservedInstancesListings

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReservedInstancesListings(DescribeReservedInstancesListingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeReservedInstancesListingsOperationRequest` | `src/AmazonEc2/Requests/ReservedInstancesListingApi/DescribeReservedInstancesListingsOperationRequest.cs` |
| `ActionDescribeReservedInstancesListingsRequest` | `src/AmazonEc2/Models/ActionDescribeReservedInstancesListingsRequest.cs` |

