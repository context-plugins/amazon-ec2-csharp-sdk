<!-- Generated file — do not edit; regenerated with the SDK. -->

# CapacityReservationFleetApi — operations

Accessor: `client.CapacityReservationFleetApi` · Source: `src/AmazonEc2/Api/CapacityReservationFleetApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelCapacityReservationFleets

- **Auth**: `options.Sigv4`
- **Signature**: `CancelCapacityReservationFleets(CancelCapacityReservationFleetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CancelCapacityReservationFleetsOperationRequest` | `src/AmazonEc2/Requests/CapacityReservationFleetApi/CancelCapacityReservationFleetsOperationRequest.cs` |
| `ActionCancelCapacityReservationFleetsRequest` | `src/AmazonEc2/Models/ActionCancelCapacityReservationFleetsRequest.cs` |

### CreateCapacityReservationFleet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCapacityReservationFleet(CreateCapacityReservationFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCapacityReservationFleetOperationRequest` | `src/AmazonEc2/Requests/CapacityReservationFleetApi/CreateCapacityReservationFleetOperationRequest.cs` |
| `ActionCreateCapacityReservationFleetRequest` | `src/AmazonEc2/Models/ActionCreateCapacityReservationFleetRequest.cs` |

### DescribeCapacityReservationFleets

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCapacityReservationFleets(DescribeCapacityReservationFleetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeCapacityReservationFleetsOperationRequest` | `src/AmazonEc2/Requests/CapacityReservationFleetApi/DescribeCapacityReservationFleetsOperationRequest.cs` |
| `ActionDescribeCapacityReservationFleetsRequest` | `src/AmazonEc2/Models/ActionDescribeCapacityReservationFleetsRequest.cs` |

### ModifyCapacityReservationFleet

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyCapacityReservationFleet(ModifyCapacityReservationFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyCapacityReservationFleetOperationRequest` | `src/AmazonEc2/Requests/CapacityReservationFleetApi/ModifyCapacityReservationFleetOperationRequest.cs` |
| `ActionModifyCapacityReservationFleetRequest` | `src/AmazonEc2/Models/ActionModifyCapacityReservationFleetRequest.cs` |

