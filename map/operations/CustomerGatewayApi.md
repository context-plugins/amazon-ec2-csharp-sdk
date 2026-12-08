<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomerGatewayApi — operations

Accessor: `client.CustomerGatewayApi` · Source: `src/AmazonEc2/Api/CustomerGatewayApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCustomerGateway

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCustomerGateway(CreateCustomerGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCustomerGatewayOperationRequest` | `src/AmazonEc2/Requests/CustomerGatewayApi/CreateCustomerGatewayOperationRequest.cs` |
| `ActionCreateCustomerGatewayRequest` | `src/AmazonEc2/Models/ActionCreateCustomerGatewayRequest.cs` |

### DeleteCustomerGateway

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCustomerGateway(DeleteCustomerGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteCustomerGatewayOperationRequest` | `src/AmazonEc2/Requests/CustomerGatewayApi/DeleteCustomerGatewayOperationRequest.cs` |
| `ActionDeleteCustomerGatewayRequest` | `src/AmazonEc2/Models/ActionDeleteCustomerGatewayRequest.cs` |

### DescribeCustomerGateways

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCustomerGateways(DescribeCustomerGatewaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeCustomerGatewaysOperationRequest` | `src/AmazonEc2/Requests/CustomerGatewayApi/DescribeCustomerGatewaysOperationRequest.cs` |
| `ActionDescribeCustomerGatewaysRequest` | `src/AmazonEc2/Models/ActionDescribeCustomerGatewaysRequest.cs` |

