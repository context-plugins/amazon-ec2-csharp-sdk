<!-- Generated file — do not edit; regenerated with the SDK. -->

# NatGatewayApi — operations

Accessor: `client.NatGatewayApi` · Source: `src/AmazonEc2/Api/NatGatewayApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateNatGateway

- **Auth**: `options.Sigv4`
- **Signature**: `CreateNatGateway(CreateNatGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateNatGatewayOperationRequest` | `src/AmazonEc2/Requests/NatGatewayApi/CreateNatGatewayOperationRequest.cs` |
| `ActionCreateNatGatewayRequest` | `src/AmazonEc2/Models/ActionCreateNatGatewayRequest.cs` |

### DeleteNatGateway

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteNatGateway(DeleteNatGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteNatGatewayOperationRequest` | `src/AmazonEc2/Requests/NatGatewayApi/DeleteNatGatewayOperationRequest.cs` |
| `ActionDeleteNatGatewayRequest` | `src/AmazonEc2/Models/ActionDeleteNatGatewayRequest.cs` |

### DescribeNatGateways

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeNatGateways(DescribeNatGatewaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeNatGatewaysOperationRequest` | `src/AmazonEc2/Requests/NatGatewayApi/DescribeNatGatewaysOperationRequest.cs` |
| `ActionDescribeNatGatewaysRequest` | `src/AmazonEc2/Models/ActionDescribeNatGatewaysRequest.cs` |

