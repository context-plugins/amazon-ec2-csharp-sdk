<!-- Generated file — do not edit; regenerated with the SDK. -->

# NetworkInsightsAccessScopeApi — operations

Accessor: `client.NetworkInsightsAccessScopeApi` · Source: `src/AmazonEc2/Api/NetworkInsightsAccessScopeApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateNetworkInsightsAccessScope

- **Auth**: `options.Sigv4`
- **Signature**: `CreateNetworkInsightsAccessScope(CreateNetworkInsightsAccessScopeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateNetworkInsightsAccessScopeOperationRequest` | `src/AmazonEc2/Requests/NetworkInsightsAccessScopeApi/CreateNetworkInsightsAccessScopeOperationRequest.cs` |
| `ActionCreateNetworkInsightsAccessScopeRequest` | `src/AmazonEc2/Models/ActionCreateNetworkInsightsAccessScopeRequest.cs` |

### DeleteNetworkInsightsAccessScope

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteNetworkInsightsAccessScope(DeleteNetworkInsightsAccessScopeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteNetworkInsightsAccessScopeOperationRequest` | `src/AmazonEc2/Requests/NetworkInsightsAccessScopeApi/DeleteNetworkInsightsAccessScopeOperationRequest.cs` |
| `ActionDeleteNetworkInsightsAccessScopeRequest` | `src/AmazonEc2/Models/ActionDeleteNetworkInsightsAccessScopeRequest.cs` |

### DescribeNetworkInsightsAccessScopes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeNetworkInsightsAccessScopes(DescribeNetworkInsightsAccessScopesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeNetworkInsightsAccessScopesOperationRequest` | `src/AmazonEc2/Requests/NetworkInsightsAccessScopeApi/DescribeNetworkInsightsAccessScopesOperationRequest.cs` |
| `ActionDescribeNetworkInsightsAccessScopesRequest` | `src/AmazonEc2/Models/ActionDescribeNetworkInsightsAccessScopesRequest.cs` |

