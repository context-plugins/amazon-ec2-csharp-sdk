<!-- Generated file — do not edit; regenerated with the SDK. -->

# TransitGatewayApi — operations

Accessor: `client.TransitGatewayApi` · Source: `src/AmazonEc2/Api/TransitGatewayApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTransitGateway

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTransitGateway(CreateTransitGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTransitGatewayOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayApi/CreateTransitGatewayOperationRequest.cs` |
| `ActionCreateTransitGatewayRequest` | `src/AmazonEc2/Models/ActionCreateTransitGatewayRequest.cs` |

### DeleteTransitGateway

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTransitGateway(DeleteTransitGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTransitGatewayOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayApi/DeleteTransitGatewayOperationRequest.cs` |
| `ActionDeleteTransitGatewayRequest` | `src/AmazonEc2/Models/ActionDeleteTransitGatewayRequest.cs` |

### DescribeTransitGateways

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTransitGateways(DescribeTransitGatewaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeTransitGatewaysOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayApi/DescribeTransitGatewaysOperationRequest.cs` |
| `ActionDescribeTransitGatewaysRequest` | `src/AmazonEc2/Models/ActionDescribeTransitGatewaysRequest.cs` |

### ModifyTransitGateway

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyTransitGateway(ModifyTransitGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyTransitGatewayOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayApi/ModifyTransitGatewayOperationRequest.cs` |
| `ActionModifyTransitGatewayRequest` | `src/AmazonEc2/Models/ActionModifyTransitGatewayRequest.cs` |

