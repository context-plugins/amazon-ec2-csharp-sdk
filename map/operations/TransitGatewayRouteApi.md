<!-- Generated file — do not edit; regenerated with the SDK. -->

# TransitGatewayRouteApi — operations

Accessor: `client.TransitGatewayRouteApi` · Source: `src/AmazonEc2/Api/TransitGatewayRouteApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTransitGatewayRoute

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTransitGatewayRoute(CreateTransitGatewayRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTransitGatewayRouteOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayRouteApi/CreateTransitGatewayRouteOperationRequest.cs` |
| `ActionCreateTransitGatewayRouteRequest` | `src/AmazonEc2/Models/ActionCreateTransitGatewayRouteRequest.cs` |

### DeleteTransitGatewayRoute

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTransitGatewayRoute(DeleteTransitGatewayRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTransitGatewayRouteOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayRouteApi/DeleteTransitGatewayRouteOperationRequest.cs` |
| `ActionDeleteTransitGatewayRouteRequest` | `src/AmazonEc2/Models/ActionDeleteTransitGatewayRouteRequest.cs` |

### ExportTransitGatewayRoutes

- **Auth**: `options.Sigv4`
- **Signature**: `ExportTransitGatewayRoutes(ExportTransitGatewayRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ExportTransitGatewayRoutesOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayRouteApi/ExportTransitGatewayRoutesOperationRequest.cs` |
| `ActionExportTransitGatewayRoutesRequest` | `src/AmazonEc2/Models/ActionExportTransitGatewayRoutesRequest.cs` |

### SearchTransitGatewayRoutes

- **Auth**: `options.Sigv4`
- **Signature**: `SearchTransitGatewayRoutes(SearchTransitGatewayRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `SearchTransitGatewayRoutesOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayRouteApi/SearchTransitGatewayRoutesOperationRequest.cs` |
| `ActionSearchTransitGatewayRoutesRequest` | `src/AmazonEc2/Models/ActionSearchTransitGatewayRoutesRequest.cs` |

