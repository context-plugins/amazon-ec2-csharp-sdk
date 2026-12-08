<!-- Generated file — do not edit; regenerated with the SDK. -->

# CapacityManagerDataExport — operations

Accessor: `client.CapacityManagerDataExport` · Source: `src/AmazonEc2/Api/CapacityManagerDataExport.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCapacityManagerDataExport

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCapacityManagerDataExport(CreateCapacityManagerDataExportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCapacityManagerDataExportOperationRequest` | `src/AmazonEc2/Requests/CapacityManagerDataExport/CreateCapacityManagerDataExportOperationRequest.cs` |
| `ActionCreateCapacityManagerDataExportRequest` | `src/AmazonEc2/Models/ActionCreateCapacityManagerDataExportRequest.cs` |

### DeleteCapacityManagerDataExport

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCapacityManagerDataExport(DeleteCapacityManagerDataExportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteCapacityManagerDataExportOperationRequest` | `src/AmazonEc2/Requests/CapacityManagerDataExport/DeleteCapacityManagerDataExportOperationRequest.cs` |
| `ActionDeleteCapacityManagerDataExportRequest` | `src/AmazonEc2/Models/ActionDeleteCapacityManagerDataExportRequest.cs` |

### DescribeCapacityManagerDataExports

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCapacityManagerDataExports(DescribeCapacityManagerDataExportsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeCapacityManagerDataExportsOperationRequest` | `src/AmazonEc2/Requests/CapacityManagerDataExport/DescribeCapacityManagerDataExportsOperationRequest.cs` |
| `ActionDescribeCapacityManagerDataExportsRequest` | `src/AmazonEc2/Models/ActionDescribeCapacityManagerDataExportsRequest.cs` |

