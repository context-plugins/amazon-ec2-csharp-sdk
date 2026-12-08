<!-- Generated file — do not edit; regenerated with the SDK. -->

# VpnGatewayApi — operations

Accessor: `client.VpnGatewayApi` · Source: `src/AmazonEc2/Api/VpnGatewayApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachVpnGateway

- **Auth**: `options.Sigv4`
- **Signature**: `AttachVpnGateway(AttachVpnGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AttachVpnGatewayOperationRequest` | `src/AmazonEc2/Requests/VpnGatewayApi/AttachVpnGatewayOperationRequest.cs` |
| `ActionAttachVpnGatewayRequest` | `src/AmazonEc2/Models/ActionAttachVpnGatewayRequest.cs` |

### CreateVpnGateway

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVpnGateway(CreateVpnGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateVpnGatewayOperationRequest` | `src/AmazonEc2/Requests/VpnGatewayApi/CreateVpnGatewayOperationRequest.cs` |
| `ActionCreateVpnGatewayRequest` | `src/AmazonEc2/Models/ActionCreateVpnGatewayRequest.cs` |

### DeleteVpnGateway

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVpnGateway(DeleteVpnGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteVpnGatewayOperationRequest` | `src/AmazonEc2/Requests/VpnGatewayApi/DeleteVpnGatewayOperationRequest.cs` |
| `ActionDeleteVpnGatewayRequest` | `src/AmazonEc2/Models/ActionDeleteVpnGatewayRequest.cs` |

### DescribeVpnGateways

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpnGateways(DescribeVpnGatewaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeVpnGatewaysOperationRequest` | `src/AmazonEc2/Requests/VpnGatewayApi/DescribeVpnGatewaysOperationRequest.cs` |
| `ActionDescribeVpnGatewaysRequest` | `src/AmazonEc2/Models/ActionDescribeVpnGatewaysRequest.cs` |

### DetachVpnGateway

- **Auth**: `options.Sigv4`
- **Signature**: `DetachVpnGateway(DetachVpnGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DetachVpnGatewayOperationRequest` | `src/AmazonEc2/Requests/VpnGatewayApi/DetachVpnGatewayOperationRequest.cs` |
| `ActionDetachVpnGatewayRequest` | `src/AmazonEc2/Models/ActionDetachVpnGatewayRequest.cs` |

