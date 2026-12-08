<!-- Generated file — do not edit; regenerated with the SDK. -->

# ImageUsageReportApi — operations

Accessor: `client.ImageUsageReportApi` · Source: `src/AmazonEc2/Api/ImageUsageReportApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateImageUsageReport

- **Auth**: `options.Sigv4`
- **Signature**: `CreateImageUsageReport(CreateImageUsageReportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateImageUsageReportOperationRequest` | `src/AmazonEc2/Requests/ImageUsageReportApi/CreateImageUsageReportOperationRequest.cs` |
| `ActionCreateImageUsageReportRequest` | `src/AmazonEc2/Models/ActionCreateImageUsageReportRequest.cs` |

### DeleteImageUsageReport

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteImageUsageReport(DeleteImageUsageReportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteImageUsageReportOperationRequest` | `src/AmazonEc2/Requests/ImageUsageReportApi/DeleteImageUsageReportOperationRequest.cs` |
| `ActionDeleteImageUsageReportRequest` | `src/AmazonEc2/Models/ActionDeleteImageUsageReportRequest.cs` |

### DescribeImageUsageReports

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeImageUsageReports(DescribeImageUsageReportsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeImageUsageReportsOperationRequest` | `src/AmazonEc2/Requests/ImageUsageReportApi/DescribeImageUsageReportsOperationRequest.cs` |
| `ActionDescribeImageUsageReportsRequest` | `src/AmazonEc2/Models/ActionDescribeImageUsageReportsRequest.cs` |

