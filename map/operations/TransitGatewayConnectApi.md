<!-- Generated file — do not edit; regenerated with the SDK. -->

# TransitGatewayConnectApi — operations

Accessor: `client.TransitGatewayConnectApi` · Source: `src/AmazonEc2/Api/TransitGatewayConnectApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTransitGatewayConnect

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTransitGatewayConnect(CreateTransitGatewayConnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTransitGatewayConnectOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayConnectApi/CreateTransitGatewayConnectOperationRequest.cs` |
| `ActionCreateTransitGatewayConnectRequest` | `src/AmazonEc2/Models/ActionCreateTransitGatewayConnectRequest.cs` |

### DeleteTransitGatewayConnect

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTransitGatewayConnect(DeleteTransitGatewayConnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTransitGatewayConnectOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayConnectApi/DeleteTransitGatewayConnectOperationRequest.cs` |
| `ActionDeleteTransitGatewayConnectRequest` | `src/AmazonEc2/Models/ActionDeleteTransitGatewayConnectRequest.cs` |

### DescribeTransitGatewayConnects

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTransitGatewayConnects(DescribeTransitGatewayConnectsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeTransitGatewayConnectsOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayConnectApi/DescribeTransitGatewayConnectsOperationRequest.cs` |
| `ActionDescribeTransitGatewayConnectsRequest` | `src/AmazonEc2/Models/ActionDescribeTransitGatewayConnectsRequest.cs` |

