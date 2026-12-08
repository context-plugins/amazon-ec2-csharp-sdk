<!-- Generated file — do not edit; regenerated with the SDK. -->

# IpamPoolApi — operations

Accessor: `client.IpamPoolApi` · Source: `src/AmazonEc2/Api/IpamPoolApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIpamPool

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIpamPool(CreateIpamPoolOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateIpamPoolOperationRequest` | `src/AmazonEc2/Requests/IpamPoolApi/CreateIpamPoolOperationRequest.cs` |
| `ActionCreateIpamPoolRequest` | `src/AmazonEc2/Models/ActionCreateIpamPoolRequest.cs` |

### DeleteIpamPool

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIpamPool(DeleteIpamPoolOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteIpamPoolOperationRequest` | `src/AmazonEc2/Requests/IpamPoolApi/DeleteIpamPoolOperationRequest.cs` |
| `ActionDeleteIpamPoolRequest` | `src/AmazonEc2/Models/ActionDeleteIpamPoolRequest.cs` |

### DescribeIpamPools

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIpamPools(DescribeIpamPoolsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeIpamPoolsOperationRequest` | `src/AmazonEc2/Requests/IpamPoolApi/DescribeIpamPoolsOperationRequest.cs` |
| `ActionDescribeIpamPoolsRequest` | `src/AmazonEc2/Models/ActionDescribeIpamPoolsRequest.cs` |

### ModifyIpamPool

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyIpamPool(ModifyIpamPoolOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyIpamPoolOperationRequest` | `src/AmazonEc2/Requests/IpamPoolApi/ModifyIpamPoolOperationRequest.cs` |
| `ActionModifyIpamPoolRequest` | `src/AmazonEc2/Models/ActionModifyIpamPoolRequest.cs` |

