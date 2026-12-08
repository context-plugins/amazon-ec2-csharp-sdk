<!-- Generated file — do not edit; regenerated with the SDK. -->

# CapacityReservationApi — operations

Accessor: `client.CapacityReservationApi` · Source: `src/AmazonEc2/Api/CapacityReservationApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelCapacityReservation

- **Auth**: `options.Sigv4`
- **Signature**: `CancelCapacityReservation(CancelCapacityReservationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CancelCapacityReservationOperationRequest` | `src/AmazonEc2/Requests/CapacityReservationApi/CancelCapacityReservationOperationRequest.cs` |
| `ActionCancelCapacityReservationRequest` | `src/AmazonEc2/Models/ActionCancelCapacityReservationRequest.cs` |

### CreateCapacityReservation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCapacityReservation(CreateCapacityReservationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCapacityReservationOperationRequest` | `src/AmazonEc2/Requests/CapacityReservationApi/CreateCapacityReservationOperationRequest.cs` |
| `ActionCreateCapacityReservationRequest` | `src/AmazonEc2/Models/ActionCreateCapacityReservationRequest.cs` |

### CreateCapacityReservationBySplitting

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCapacityReservationBySplitting(CreateCapacityReservationBySplittingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCapacityReservationBySplittingOperationRequest` | `src/AmazonEc2/Requests/CapacityReservationApi/CreateCapacityReservationBySplittingOperationRequest.cs` |
| `ActionCreateCapacityReservationBySplittingRequest` | `src/AmazonEc2/Models/ActionCreateCapacityReservationBySplittingRequest.cs` |

### DescribeCapacityReservations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCapacityReservations(DescribeCapacityReservationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeCapacityReservationsOperationRequest` | `src/AmazonEc2/Requests/CapacityReservationApi/DescribeCapacityReservationsOperationRequest.cs` |
| `ActionDescribeCapacityReservationsRequest` | `src/AmazonEc2/Models/ActionDescribeCapacityReservationsRequest.cs` |

### ModifyCapacityReservation

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyCapacityReservation(ModifyCapacityReservationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyCapacityReservationOperationRequest` | `src/AmazonEc2/Requests/CapacityReservationApi/ModifyCapacityReservationOperationRequest.cs` |
| `ActionModifyCapacityReservationRequest` | `src/AmazonEc2/Models/ActionModifyCapacityReservationRequest.cs` |

