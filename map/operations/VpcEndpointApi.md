<!-- Generated file — do not edit; regenerated with the SDK. -->

# VpcEndpointApi — operations

Accessor: `client.VpcEndpointApi` · Source: `src/AmazonEc2/Api/VpcEndpointApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVpcEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVpcEndpoint(CreateVpcEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateVpcEndpointOperationRequest` | `src/AmazonEc2/Requests/VpcEndpointApi/CreateVpcEndpointOperationRequest.cs` |
| `ActionCreateVpcEndpointRequest` | `src/AmazonEc2/Models/ActionCreateVpcEndpointRequest.cs` |

### DeleteVpcEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVpcEndpoints(DeleteVpcEndpointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteVpcEndpointsOperationRequest` | `src/AmazonEc2/Requests/VpcEndpointApi/DeleteVpcEndpointsOperationRequest.cs` |
| `ActionDeleteVpcEndpointsRequest` | `src/AmazonEc2/Models/ActionDeleteVpcEndpointsRequest.cs` |

### DescribeVpcEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpcEndpoints(DescribeVpcEndpointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeVpcEndpointsOperationRequest` | `src/AmazonEc2/Requests/VpcEndpointApi/DescribeVpcEndpointsOperationRequest.cs` |
| `ActionDescribeVpcEndpointsRequest` | `src/AmazonEc2/Models/ActionDescribeVpcEndpointsRequest.cs` |

### ModifyVpcEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyVpcEndpoint(ModifyVpcEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyVpcEndpointOperationRequest` | `src/AmazonEc2/Requests/VpcEndpointApi/ModifyVpcEndpointOperationRequest.cs` |
| `ActionModifyVpcEndpointRequest` | `src/AmazonEc2/Models/ActionModifyVpcEndpointRequest.cs` |

