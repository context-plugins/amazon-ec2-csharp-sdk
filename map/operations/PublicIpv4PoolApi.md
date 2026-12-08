<!-- Generated file — do not edit; regenerated with the SDK. -->

# PublicIpv4PoolApi — operations

Accessor: `client.PublicIpv4PoolApi` · Source: `src/AmazonEc2/Api/PublicIpv4PoolApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePublicIpv4Pool

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePublicIpv4Pool(CreatePublicIpv4PoolOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreatePublicIpv4PoolOperationRequest` | `src/AmazonEc2/Requests/PublicIpv4PoolApi/CreatePublicIpv4PoolOperationRequest.cs` |
| `ActionCreatePublicIpv4PoolRequest` | `src/AmazonEc2/Models/ActionCreatePublicIpv4PoolRequest.cs` |

### DeletePublicIpv4Pool

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePublicIpv4Pool(DeletePublicIpv4PoolOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeletePublicIpv4PoolOperationRequest` | `src/AmazonEc2/Requests/PublicIpv4PoolApi/DeletePublicIpv4PoolOperationRequest.cs` |
| `ActionDeletePublicIpv4PoolRequest` | `src/AmazonEc2/Models/ActionDeletePublicIpv4PoolRequest.cs` |

### DescribePublicIpv4Pools

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePublicIpv4Pools(DescribePublicIpv4PoolsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribePublicIpv4PoolsOperationRequest` | `src/AmazonEc2/Requests/PublicIpv4PoolApi/DescribePublicIpv4PoolsOperationRequest.cs` |
| `ActionDescribePublicIpv4PoolsRequest` | `src/AmazonEc2/Models/ActionDescribePublicIpv4PoolsRequest.cs` |

