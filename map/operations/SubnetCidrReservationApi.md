<!-- Generated file — do not edit; regenerated with the SDK. -->

# SubnetCidrReservationApi — operations

Accessor: `client.SubnetCidrReservationApi` · Source: `src/AmazonEc2/Api/SubnetCidrReservationApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSubnetCidrReservation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSubnetCidrReservation(CreateSubnetCidrReservationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSubnetCidrReservationOperationRequest` | `src/AmazonEc2/Requests/SubnetCidrReservationApi/CreateSubnetCidrReservationOperationRequest.cs` |
| `ActionCreateSubnetCidrReservationRequest` | `src/AmazonEc2/Models/ActionCreateSubnetCidrReservationRequest.cs` |

### DeleteSubnetCidrReservation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSubnetCidrReservation(DeleteSubnetCidrReservationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSubnetCidrReservationOperationRequest` | `src/AmazonEc2/Requests/SubnetCidrReservationApi/DeleteSubnetCidrReservationOperationRequest.cs` |
| `ActionDeleteSubnetCidrReservationRequest` | `src/AmazonEc2/Models/ActionDeleteSubnetCidrReservationRequest.cs` |

### GetSubnetCidrReservations

- **Auth**: `options.Sigv4`
- **Signature**: `GetSubnetCidrReservations(GetSubnetCidrReservationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetSubnetCidrReservationsOperationRequest` | `src/AmazonEc2/Requests/SubnetCidrReservationApi/GetSubnetCidrReservationsOperationRequest.cs` |
| `ActionGetSubnetCidrReservationsRequest` | `src/AmazonEc2/Models/ActionGetSubnetCidrReservationsRequest.cs` |

