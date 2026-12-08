<!-- Generated file — do not edit; regenerated with the SDK. -->

# RouteServerPropagationApi — operations

Accessor: `client.RouteServerPropagationApi` · Source: `src/AmazonEc2/Api/RouteServerPropagationApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DisableRouteServerPropagation

- **Auth**: `options.Sigv4`
- **Signature**: `DisableRouteServerPropagation(DisableRouteServerPropagationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DisableRouteServerPropagationOperationRequest` | `src/AmazonEc2/Requests/RouteServerPropagationApi/DisableRouteServerPropagationOperationRequest.cs` |
| `ActionDisableRouteServerPropagationRequest` | `src/AmazonEc2/Models/ActionDisableRouteServerPropagationRequest.cs` |

### EnableRouteServerPropagation

- **Auth**: `options.Sigv4`
- **Signature**: `EnableRouteServerPropagation(EnableRouteServerPropagationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `EnableRouteServerPropagationOperationRequest` | `src/AmazonEc2/Requests/RouteServerPropagationApi/EnableRouteServerPropagationOperationRequest.cs` |
| `ActionEnableRouteServerPropagationRequest` | `src/AmazonEc2/Models/ActionEnableRouteServerPropagationRequest.cs` |

### GetRouteServerPropagations

- **Auth**: `options.Sigv4`
- **Signature**: `GetRouteServerPropagations(GetRouteServerPropagationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetRouteServerPropagationsOperationRequest` | `src/AmazonEc2/Requests/RouteServerPropagationApi/GetRouteServerPropagationsOperationRequest.cs` |
| `ActionGetRouteServerPropagationsRequest` | `src/AmazonEc2/Models/ActionGetRouteServerPropagationsRequest.cs` |

