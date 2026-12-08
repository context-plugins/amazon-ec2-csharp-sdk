<!-- Generated file — do not edit; regenerated with the SDK. -->

# LocalGatewayRouteApi — operations

Accessor: `client.LocalGatewayRouteApi` · Source: `src/AmazonEc2/Api/LocalGatewayRouteApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLocalGatewayRoute

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocalGatewayRoute(CreateLocalGatewayRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateLocalGatewayRouteOperationRequest` | `src/AmazonEc2/Requests/LocalGatewayRouteApi/CreateLocalGatewayRouteOperationRequest.cs` |
| `ActionCreateLocalGatewayRouteRequest` | `src/AmazonEc2/Models/ActionCreateLocalGatewayRouteRequest.cs` |

### DeleteLocalGatewayRoute

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLocalGatewayRoute(DeleteLocalGatewayRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteLocalGatewayRouteOperationRequest` | `src/AmazonEc2/Requests/LocalGatewayRouteApi/DeleteLocalGatewayRouteOperationRequest.cs` |
| `ActionDeleteLocalGatewayRouteRequest` | `src/AmazonEc2/Models/ActionDeleteLocalGatewayRouteRequest.cs` |

### ModifyLocalGatewayRoute

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyLocalGatewayRoute(ModifyLocalGatewayRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyLocalGatewayRouteOperationRequest` | `src/AmazonEc2/Requests/LocalGatewayRouteApi/ModifyLocalGatewayRouteOperationRequest.cs` |
| `ActionModifyLocalGatewayRouteRequest` | `src/AmazonEc2/Models/ActionModifyLocalGatewayRouteRequest.cs` |

### SearchLocalGatewayRoutes

- **Auth**: `options.Sigv4`
- **Signature**: `SearchLocalGatewayRoutes(SearchLocalGatewayRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `SearchLocalGatewayRoutesOperationRequest` | `src/AmazonEc2/Requests/LocalGatewayRouteApi/SearchLocalGatewayRoutesOperationRequest.cs` |
| `ActionSearchLocalGatewayRoutesRequest` | `src/AmazonEc2/Models/ActionSearchLocalGatewayRoutesRequest.cs` |

