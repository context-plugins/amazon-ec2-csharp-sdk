<!-- Generated file — do not edit; regenerated with the SDK. -->

# TransitGatewayRouteTablePropagationApi — operations

Accessor: `client.TransitGatewayRouteTablePropagationApi` · Source: `src/AmazonEc2/Api/TransitGatewayRouteTablePropagationApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DisableTransitGatewayRouteTablePropagation

- **Auth**: `options.Sigv4`
- **Signature**: `DisableTransitGatewayRouteTablePropagation(DisableTransitGatewayRouteTablePropagationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DisableTransitGatewayRouteTablePropagationOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayRouteTablePropagationApi/DisableTransitGatewayRouteTablePropagationOperationRequest.cs` |
| `ActionDisableTransitGatewayRouteTablePropagationRequest` | `src/AmazonEc2/Models/ActionDisableTransitGatewayRouteTablePropagationRequest.cs` |

### EnableTransitGatewayRouteTablePropagation

- **Auth**: `options.Sigv4`
- **Signature**: `EnableTransitGatewayRouteTablePropagation(EnableTransitGatewayRouteTablePropagationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `EnableTransitGatewayRouteTablePropagationOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayRouteTablePropagationApi/EnableTransitGatewayRouteTablePropagationOperationRequest.cs` |
| `ActionEnableTransitGatewayRouteTablePropagationRequest` | `src/AmazonEc2/Models/ActionEnableTransitGatewayRouteTablePropagationRequest.cs` |

### GetTransitGatewayRouteTablePropagations

- **Auth**: `options.Sigv4`
- **Signature**: `GetTransitGatewayRouteTablePropagations(GetTransitGatewayRouteTablePropagationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetTransitGatewayRouteTablePropagationsOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayRouteTablePropagationApi/GetTransitGatewayRouteTablePropagationsOperationRequest.cs` |
| `ActionGetTransitGatewayRouteTablePropagationsRequest` | `src/AmazonEc2/Models/ActionGetTransitGatewayRouteTablePropagationsRequest.cs` |

