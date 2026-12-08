<!-- Generated file — do not edit; regenerated with the SDK. -->

# DeclarativePoliciesReportApi — operations

Accessor: `client.DeclarativePoliciesReportApi` · Source: `src/AmazonEc2/Api/DeclarativePoliciesReportApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelDeclarativePoliciesReport

- **Auth**: `options.Sigv4`
- **Signature**: `CancelDeclarativePoliciesReport(CancelDeclarativePoliciesReportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CancelDeclarativePoliciesReportOperationRequest` | `src/AmazonEc2/Requests/DeclarativePoliciesReportApi/CancelDeclarativePoliciesReportOperationRequest.cs` |
| `ActionCancelDeclarativePoliciesReportRequest` | `src/AmazonEc2/Models/ActionCancelDeclarativePoliciesReportRequest.cs` |

### DescribeDeclarativePoliciesReports

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDeclarativePoliciesReports(DescribeDeclarativePoliciesReportsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeDeclarativePoliciesReportsOperationRequest` | `src/AmazonEc2/Requests/DeclarativePoliciesReportApi/DescribeDeclarativePoliciesReportsOperationRequest.cs` |
| `ActionDescribeDeclarativePoliciesReportsRequest` | `src/AmazonEc2/Models/ActionDescribeDeclarativePoliciesReportsRequest.cs` |

### StartDeclarativePoliciesReport

- **Auth**: `options.Sigv4`
- **Signature**: `StartDeclarativePoliciesReport(StartDeclarativePoliciesReportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `StartDeclarativePoliciesReportOperationRequest` | `src/AmazonEc2/Requests/DeclarativePoliciesReportApi/StartDeclarativePoliciesReportOperationRequest.cs` |
| `ActionStartDeclarativePoliciesReportRequest` | `src/AmazonEc2/Models/ActionStartDeclarativePoliciesReportRequest.cs` |

