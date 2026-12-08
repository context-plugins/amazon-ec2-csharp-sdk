<!-- Generated file — do not edit; regenerated with the SDK. -->

# CoipPoolApi — operations

Accessor: `client.CoipPoolApi` · Source: `src/AmazonEc2/Api/CoipPoolApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCoipPool

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCoipPool(CreateCoipPoolOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCoipPoolOperationRequest` | `src/AmazonEc2/Requests/CoipPoolApi/CreateCoipPoolOperationRequest.cs` |
| `ActionCreateCoipPoolRequest` | `src/AmazonEc2/Models/ActionCreateCoipPoolRequest.cs` |

### DeleteCoipPool

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCoipPool(DeleteCoipPoolOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteCoipPoolOperationRequest` | `src/AmazonEc2/Requests/CoipPoolApi/DeleteCoipPoolOperationRequest.cs` |
| `ActionDeleteCoipPoolRequest` | `src/AmazonEc2/Models/ActionDeleteCoipPoolRequest.cs` |

### DescribeCoipPools

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCoipPools(DescribeCoipPoolsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeCoipPoolsOperationRequest` | `src/AmazonEc2/Requests/CoipPoolApi/DescribeCoipPoolsOperationRequest.cs` |
| `ActionDescribeCoipPoolsRequest` | `src/AmazonEc2/Models/ActionDescribeCoipPoolsRequest.cs` |

