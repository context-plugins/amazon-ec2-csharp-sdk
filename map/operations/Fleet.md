<!-- Generated file — do not edit; regenerated with the SDK. -->

# Fleet — operations

Accessor: `client.Fleet` · Source: `src/AmazonEc2/Api/Fleet.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateFleet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFleet(CreateFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateFleetOperationRequest` | `src/AmazonEc2/Requests/Fleet/CreateFleetOperationRequest.cs` |
| `ActionCreateFleetRequest` | `src/AmazonEc2/Models/ActionCreateFleetRequest.cs` |

### DeleteFleets

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFleets(DeleteFleetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteFleetsOperationRequest` | `src/AmazonEc2/Requests/Fleet/DeleteFleetsOperationRequest.cs` |
| `ActionDeleteFleetsRequest` | `src/AmazonEc2/Models/ActionDeleteFleetsRequest.cs` |

### DescribeFleets

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFleets(DescribeFleetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeFleetsOperationRequest` | `src/AmazonEc2/Requests/Fleet/DescribeFleetsOperationRequest.cs` |
| `ActionDescribeFleetsRequest` | `src/AmazonEc2/Models/ActionDescribeFleetsRequest.cs` |

### ModifyFleet

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyFleet(ModifyFleetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyFleetOperationRequest` | `src/AmazonEc2/Requests/Fleet/ModifyFleetOperationRequest.cs` |
| `ActionModifyFleetRequest` | `src/AmazonEc2/Models/ActionModifyFleetRequest.cs` |

