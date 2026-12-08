<!-- Generated file — do not edit; regenerated with the SDK. -->

# IpamPoolAllocationApi — operations

Accessor: `client.IpamPoolAllocationApi` · Source: `src/AmazonEc2/Api/IpamPoolAllocationApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeIpamPoolAllocations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIpamPoolAllocations(DescribeIpamPoolAllocationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeIpamPoolAllocationsOperationRequest` | `src/AmazonEc2/Requests/IpamPoolAllocationApi/DescribeIpamPoolAllocationsOperationRequest.cs` |
| `ActionDescribeIpamPoolAllocationsRequest` | `src/AmazonEc2/Models/ActionDescribeIpamPoolAllocationsRequest.cs` |

### GetIpamPoolAllocations

- **Auth**: `options.Sigv4`
- **Signature**: `GetIpamPoolAllocations(GetIpamPoolAllocationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetIpamPoolAllocationsOperationRequest` | `src/AmazonEc2/Requests/IpamPoolAllocationApi/GetIpamPoolAllocationsOperationRequest.cs` |
| `ActionGetIpamPoolAllocationsRequest` | `src/AmazonEc2/Models/ActionGetIpamPoolAllocationsRequest.cs` |

### ModifyIpamPoolAllocation

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyIpamPoolAllocation(ModifyIpamPoolAllocationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyIpamPoolAllocationOperationRequest` | `src/AmazonEc2/Requests/IpamPoolAllocationApi/ModifyIpamPoolAllocationOperationRequest.cs` |
| `ActionModifyIpamPoolAllocationRequest` | `src/AmazonEc2/Models/ActionModifyIpamPoolAllocationRequest.cs` |

