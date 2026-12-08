<!-- Generated file — do not edit; regenerated with the SDK. -->

# InstanceConnectEndpoint — operations

Accessor: `client.InstanceConnectEndpoint` · Source: `src/AmazonEc2/Api/InstanceConnectEndpoint.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInstanceConnectEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `CreateInstanceConnectEndpoint(CreateInstanceConnectEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateInstanceConnectEndpointOperationRequest` | `src/AmazonEc2/Requests/InstanceConnectEndpoint/CreateInstanceConnectEndpointOperationRequest.cs` |
| `ActionCreateInstanceConnectEndpointRequest` | `src/AmazonEc2/Models/ActionCreateInstanceConnectEndpointRequest.cs` |

### DeleteInstanceConnectEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteInstanceConnectEndpoint(DeleteInstanceConnectEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteInstanceConnectEndpointOperationRequest` | `src/AmazonEc2/Requests/InstanceConnectEndpoint/DeleteInstanceConnectEndpointOperationRequest.cs` |
| `ActionDeleteInstanceConnectEndpointRequest` | `src/AmazonEc2/Models/ActionDeleteInstanceConnectEndpointRequest.cs` |

### DescribeInstanceConnectEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInstanceConnectEndpoints(DescribeInstanceConnectEndpointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeInstanceConnectEndpointsOperationRequest` | `src/AmazonEc2/Requests/InstanceConnectEndpoint/DescribeInstanceConnectEndpointsOperationRequest.cs` |
| `ActionDescribeInstanceConnectEndpointsRequest` | `src/AmazonEc2/Models/ActionDescribeInstanceConnectEndpointsRequest.cs` |

### ModifyInstanceConnectEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyInstanceConnectEndpoint(ModifyInstanceConnectEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyInstanceConnectEndpointOperationRequest` | `src/AmazonEc2/Requests/InstanceConnectEndpoint/ModifyInstanceConnectEndpointOperationRequest.cs` |
| `ActionModifyInstanceConnectEndpointRequest` | `src/AmazonEc2/Models/ActionModifyInstanceConnectEndpointRequest.cs` |

