<!-- Generated file — do not edit; regenerated with the SDK. -->

# IpamApi — operations

Accessor: `client.IpamApi` · Source: `src/AmazonEc2/Api/IpamApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIpam

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIpam(CreateIpamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateIpamOperationRequest` | `src/AmazonEc2/Requests/IpamApi/CreateIpamOperationRequest.cs` |
| `ActionCreateIpamRequest` | `src/AmazonEc2/Models/ActionCreateIpamRequest.cs` |

### DeleteIpam

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIpam(DeleteIpamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteIpamOperationRequest` | `src/AmazonEc2/Requests/IpamApi/DeleteIpamOperationRequest.cs` |
| `ActionDeleteIpamRequest` | `src/AmazonEc2/Models/ActionDeleteIpamRequest.cs` |

### DescribeIpams

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIpams(DescribeIpamsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeIpamsOperationRequest` | `src/AmazonEc2/Requests/IpamApi/DescribeIpamsOperationRequest.cs` |
| `ActionDescribeIpamsRequest` | `src/AmazonEc2/Models/ActionDescribeIpamsRequest.cs` |

### ModifyIpam

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyIpam(ModifyIpamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyIpamOperationRequest` | `src/AmazonEc2/Requests/IpamApi/ModifyIpamOperationRequest.cs` |
| `ActionModifyIpamRequest` | `src/AmazonEc2/Models/ActionModifyIpamRequest.cs` |

