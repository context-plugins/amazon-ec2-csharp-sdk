<!-- Generated file — do not edit; regenerated with the SDK. -->

# EgressOnlyInternetGatewayApi — operations

Accessor: `client.EgressOnlyInternetGatewayApi` · Source: `src/AmazonEc2/Api/EgressOnlyInternetGatewayApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEgressOnlyInternetGateway

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEgressOnlyInternetGateway(CreateEgressOnlyInternetGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateEgressOnlyInternetGatewayOperationRequest` | `src/AmazonEc2/Requests/EgressOnlyInternetGatewayApi/CreateEgressOnlyInternetGatewayOperationRequest.cs` |
| `ActionCreateEgressOnlyInternetGatewayRequest` | `src/AmazonEc2/Models/ActionCreateEgressOnlyInternetGatewayRequest.cs` |

### DeleteEgressOnlyInternetGateway

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEgressOnlyInternetGateway(DeleteEgressOnlyInternetGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteEgressOnlyInternetGatewayOperationRequest` | `src/AmazonEc2/Requests/EgressOnlyInternetGatewayApi/DeleteEgressOnlyInternetGatewayOperationRequest.cs` |
| `ActionDeleteEgressOnlyInternetGatewayRequest` | `src/AmazonEc2/Models/ActionDeleteEgressOnlyInternetGatewayRequest.cs` |

### DescribeEgressOnlyInternetGateways

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEgressOnlyInternetGateways(DescribeEgressOnlyInternetGatewaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeEgressOnlyInternetGatewaysOperationRequest` | `src/AmazonEc2/Requests/EgressOnlyInternetGatewayApi/DescribeEgressOnlyInternetGatewaysOperationRequest.cs` |
| `ActionDescribeEgressOnlyInternetGatewaysRequest` | `src/AmazonEc2/Models/ActionDescribeEgressOnlyInternetGatewaysRequest.cs` |

