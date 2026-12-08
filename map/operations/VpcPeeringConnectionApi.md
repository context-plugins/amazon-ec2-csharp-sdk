<!-- Generated file — do not edit; regenerated with the SDK. -->

# VpcPeeringConnectionApi — operations

Accessor: `client.VpcPeeringConnectionApi` · Source: `src/AmazonEc2/Api/VpcPeeringConnectionApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptVpcPeeringConnection

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptVpcPeeringConnection(AcceptVpcPeeringConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AcceptVpcPeeringConnectionOperationRequest` | `src/AmazonEc2/Requests/VpcPeeringConnectionApi/AcceptVpcPeeringConnectionOperationRequest.cs` |
| `ActionAcceptVpcPeeringConnectionRequest` | `src/AmazonEc2/Models/ActionAcceptVpcPeeringConnectionRequest.cs` |

### CreateVpcPeeringConnection

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVpcPeeringConnection(CreateVpcPeeringConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateVpcPeeringConnectionOperationRequest` | `src/AmazonEc2/Requests/VpcPeeringConnectionApi/CreateVpcPeeringConnectionOperationRequest.cs` |
| `ActionCreateVpcPeeringConnectionRequest` | `src/AmazonEc2/Models/ActionCreateVpcPeeringConnectionRequest.cs` |

### DeleteVpcPeeringConnection

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVpcPeeringConnection(DeleteVpcPeeringConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteVpcPeeringConnectionOperationRequest` | `src/AmazonEc2/Requests/VpcPeeringConnectionApi/DeleteVpcPeeringConnectionOperationRequest.cs` |
| `ActionDeleteVpcPeeringConnectionRequest` | `src/AmazonEc2/Models/ActionDeleteVpcPeeringConnectionRequest.cs` |

### DescribeVpcPeeringConnections

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpcPeeringConnections(DescribeVpcPeeringConnectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeVpcPeeringConnectionsOperationRequest` | `src/AmazonEc2/Requests/VpcPeeringConnectionApi/DescribeVpcPeeringConnectionsOperationRequest.cs` |
| `ActionDescribeVpcPeeringConnectionsRequest` | `src/AmazonEc2/Models/ActionDescribeVpcPeeringConnectionsRequest.cs` |

### RejectVpcPeeringConnection

- **Auth**: `options.Sigv4`
- **Signature**: `RejectVpcPeeringConnection(RejectVpcPeeringConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RejectVpcPeeringConnectionOperationRequest` | `src/AmazonEc2/Requests/VpcPeeringConnectionApi/RejectVpcPeeringConnectionOperationRequest.cs` |
| `ActionRejectVpcPeeringConnectionRequest` | `src/AmazonEc2/Models/ActionRejectVpcPeeringConnectionRequest.cs` |

