<!-- Generated file — do not edit; regenerated with the SDK. -->

# NetworkInsightsPathApi — operations

Accessor: `client.NetworkInsightsPathApi` · Source: `src/AmazonEc2/Api/NetworkInsightsPathApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateNetworkInsightsPath

- **Auth**: `options.Sigv4`
- **Signature**: `CreateNetworkInsightsPath(CreateNetworkInsightsPathOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateNetworkInsightsPathOperationRequest` | `src/AmazonEc2/Requests/NetworkInsightsPathApi/CreateNetworkInsightsPathOperationRequest.cs` |
| `ActionCreateNetworkInsightsPathRequest` | `src/AmazonEc2/Models/ActionCreateNetworkInsightsPathRequest.cs` |

### DeleteNetworkInsightsPath

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteNetworkInsightsPath(DeleteNetworkInsightsPathOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteNetworkInsightsPathOperationRequest` | `src/AmazonEc2/Requests/NetworkInsightsPathApi/DeleteNetworkInsightsPathOperationRequest.cs` |
| `ActionDeleteNetworkInsightsPathRequest` | `src/AmazonEc2/Models/ActionDeleteNetworkInsightsPathRequest.cs` |

### DescribeNetworkInsightsPaths

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeNetworkInsightsPaths(DescribeNetworkInsightsPathsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeNetworkInsightsPathsOperationRequest` | `src/AmazonEc2/Requests/NetworkInsightsPathApi/DescribeNetworkInsightsPathsOperationRequest.cs` |
| `ActionDescribeNetworkInsightsPathsRequest` | `src/AmazonEc2/Models/ActionDescribeNetworkInsightsPathsRequest.cs` |

