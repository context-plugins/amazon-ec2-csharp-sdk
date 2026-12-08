<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlowLogApi — operations

Accessor: `client.FlowLogApi` · Source: `src/AmazonEc2/Api/FlowLogApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateFlowLogs

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFlowLogs(CreateFlowLogsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateFlowLogsOperationRequest` | `src/AmazonEc2/Requests/FlowLogApi/CreateFlowLogsOperationRequest.cs` |
| `ActionCreateFlowLogsRequest` | `src/AmazonEc2/Models/ActionCreateFlowLogsRequest.cs` |

### DeleteFlowLogs

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFlowLogs(DeleteFlowLogsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteFlowLogsOperationRequest` | `src/AmazonEc2/Requests/FlowLogApi/DeleteFlowLogsOperationRequest.cs` |
| `ActionDeleteFlowLogsRequest` | `src/AmazonEc2/Models/ActionDeleteFlowLogsRequest.cs` |

### DescribeFlowLogs

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFlowLogs(DescribeFlowLogsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeFlowLogsOperationRequest` | `src/AmazonEc2/Requests/FlowLogApi/DescribeFlowLogsOperationRequest.cs` |
| `ActionDescribeFlowLogsRequest` | `src/AmazonEc2/Models/ActionDescribeFlowLogsRequest.cs` |

