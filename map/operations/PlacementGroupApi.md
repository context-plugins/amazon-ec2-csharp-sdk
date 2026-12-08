<!-- Generated file — do not edit; regenerated with the SDK. -->

# PlacementGroupApi — operations

Accessor: `client.PlacementGroupApi` · Source: `src/AmazonEc2/Api/PlacementGroupApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePlacementGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePlacementGroup(CreatePlacementGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreatePlacementGroupOperationRequest` | `src/AmazonEc2/Requests/PlacementGroupApi/CreatePlacementGroupOperationRequest.cs` |
| `ActionCreatePlacementGroupRequest` | `src/AmazonEc2/Models/ActionCreatePlacementGroupRequest.cs` |

### DeletePlacementGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePlacementGroup(DeletePlacementGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeletePlacementGroupOperationRequest` | `src/AmazonEc2/Requests/PlacementGroupApi/DeletePlacementGroupOperationRequest.cs` |
| `ActionDeletePlacementGroupRequest` | `src/AmazonEc2/Models/ActionDeletePlacementGroupRequest.cs` |

### DescribePlacementGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePlacementGroups(DescribePlacementGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribePlacementGroupsOperationRequest` | `src/AmazonEc2/Requests/PlacementGroupApi/DescribePlacementGroupsOperationRequest.cs` |
| `ActionDescribePlacementGroupsRequest` | `src/AmazonEc2/Models/ActionDescribePlacementGroupsRequest.cs` |

