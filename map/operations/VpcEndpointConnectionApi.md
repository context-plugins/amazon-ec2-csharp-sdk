<!-- Generated file — do not edit; regenerated with the SDK. -->

# VpcEndpointConnectionApi — operations

Accessor: `client.VpcEndpointConnectionApi` · Source: `src/AmazonEc2/Api/VpcEndpointConnectionApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptVpcEndpointConnections

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptVpcEndpointConnections(AcceptVpcEndpointConnectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AcceptVpcEndpointConnectionsOperationRequest` | `src/AmazonEc2/Requests/VpcEndpointConnectionApi/AcceptVpcEndpointConnectionsOperationRequest.cs` |
| `ActionAcceptVpcEndpointConnectionsRequest` | `src/AmazonEc2/Models/ActionAcceptVpcEndpointConnectionsRequest.cs` |

### DescribeVpcEndpointConnections

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpcEndpointConnections(DescribeVpcEndpointConnectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeVpcEndpointConnectionsOperationRequest` | `src/AmazonEc2/Requests/VpcEndpointConnectionApi/DescribeVpcEndpointConnectionsOperationRequest.cs` |
| `ActionDescribeVpcEndpointConnectionsRequest` | `src/AmazonEc2/Models/ActionDescribeVpcEndpointConnectionsRequest.cs` |

### RejectVpcEndpointConnections

- **Auth**: `options.Sigv4`
- **Signature**: `RejectVpcEndpointConnections(RejectVpcEndpointConnectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RejectVpcEndpointConnectionsOperationRequest` | `src/AmazonEc2/Requests/VpcEndpointConnectionApi/RejectVpcEndpointConnectionsOperationRequest.cs` |
| `ActionRejectVpcEndpointConnectionsRequest` | `src/AmazonEc2/Models/ActionRejectVpcEndpointConnectionsRequest.cs` |

