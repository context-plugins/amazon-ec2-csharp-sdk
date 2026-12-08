<!-- Generated file — do not edit; regenerated with the SDK. -->

# InternetGatewayApi — operations

Accessor: `client.InternetGatewayApi` · Source: `src/AmazonEc2/Api/InternetGatewayApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachInternetGateway

- **Auth**: `options.Sigv4`
- **Signature**: `AttachInternetGateway(AttachInternetGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AttachInternetGatewayOperationRequest` | `src/AmazonEc2/Requests/InternetGatewayApi/AttachInternetGatewayOperationRequest.cs` |
| `ActionAttachInternetGatewayRequest` | `src/AmazonEc2/Models/ActionAttachInternetGatewayRequest.cs` |

### CreateInternetGateway

- **Auth**: `options.Sigv4`
- **Signature**: `CreateInternetGateway(CreateInternetGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateInternetGatewayOperationRequest` | `src/AmazonEc2/Requests/InternetGatewayApi/CreateInternetGatewayOperationRequest.cs` |
| `ActionCreateInternetGatewayRequest` | `src/AmazonEc2/Models/ActionCreateInternetGatewayRequest.cs` |

### DeleteInternetGateway

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteInternetGateway(DeleteInternetGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteInternetGatewayOperationRequest` | `src/AmazonEc2/Requests/InternetGatewayApi/DeleteInternetGatewayOperationRequest.cs` |
| `ActionDeleteInternetGatewayRequest` | `src/AmazonEc2/Models/ActionDeleteInternetGatewayRequest.cs` |

### DescribeInternetGateways

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInternetGateways(DescribeInternetGatewaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeInternetGatewaysOperationRequest` | `src/AmazonEc2/Requests/InternetGatewayApi/DescribeInternetGatewaysOperationRequest.cs` |
| `ActionDescribeInternetGatewaysRequest` | `src/AmazonEc2/Models/ActionDescribeInternetGatewaysRequest.cs` |

### DetachInternetGateway

- **Auth**: `options.Sigv4`
- **Signature**: `DetachInternetGateway(DetachInternetGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DetachInternetGatewayOperationRequest` | `src/AmazonEc2/Requests/InternetGatewayApi/DetachInternetGatewayOperationRequest.cs` |
| `ActionDetachInternetGatewayRequest` | `src/AmazonEc2/Models/ActionDetachInternetGatewayRequest.cs` |

