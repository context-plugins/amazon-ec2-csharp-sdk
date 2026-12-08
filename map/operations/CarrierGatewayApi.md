<!-- Generated file — do not edit; regenerated with the SDK. -->

# CarrierGatewayApi — operations

Accessor: `client.CarrierGatewayApi` · Source: `src/AmazonEc2/Api/CarrierGatewayApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCarrierGateway

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCarrierGateway(CreateCarrierGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCarrierGatewayOperationRequest` | `src/AmazonEc2/Requests/CarrierGatewayApi/CreateCarrierGatewayOperationRequest.cs` |
| `ActionCreateCarrierGatewayRequest` | `src/AmazonEc2/Models/ActionCreateCarrierGatewayRequest.cs` |

### DeleteCarrierGateway

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCarrierGateway(DeleteCarrierGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteCarrierGatewayOperationRequest` | `src/AmazonEc2/Requests/CarrierGatewayApi/DeleteCarrierGatewayOperationRequest.cs` |
| `ActionDeleteCarrierGatewayRequest` | `src/AmazonEc2/Models/ActionDeleteCarrierGatewayRequest.cs` |

### DescribeCarrierGateways

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCarrierGateways(DescribeCarrierGatewaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeCarrierGatewaysOperationRequest` | `src/AmazonEc2/Requests/CarrierGatewayApi/DescribeCarrierGatewaysOperationRequest.cs` |
| `ActionDescribeCarrierGatewaysRequest` | `src/AmazonEc2/Models/ActionDescribeCarrierGatewaysRequest.cs` |

