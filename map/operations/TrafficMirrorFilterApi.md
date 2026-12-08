<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrafficMirrorFilterApi — operations

Accessor: `client.TrafficMirrorFilterApi` · Source: `src/AmazonEc2/Api/TrafficMirrorFilterApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTrafficMirrorFilter

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTrafficMirrorFilter(CreateTrafficMirrorFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTrafficMirrorFilterOperationRequest` | `src/AmazonEc2/Requests/TrafficMirrorFilterApi/CreateTrafficMirrorFilterOperationRequest.cs` |
| `ActionCreateTrafficMirrorFilterRequest` | `src/AmazonEc2/Models/ActionCreateTrafficMirrorFilterRequest.cs` |

### DeleteTrafficMirrorFilter

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTrafficMirrorFilter(DeleteTrafficMirrorFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTrafficMirrorFilterOperationRequest` | `src/AmazonEc2/Requests/TrafficMirrorFilterApi/DeleteTrafficMirrorFilterOperationRequest.cs` |
| `ActionDeleteTrafficMirrorFilterRequest` | `src/AmazonEc2/Models/ActionDeleteTrafficMirrorFilterRequest.cs` |

### DescribeTrafficMirrorFilters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTrafficMirrorFilters(DescribeTrafficMirrorFiltersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeTrafficMirrorFiltersOperationRequest` | `src/AmazonEc2/Requests/TrafficMirrorFilterApi/DescribeTrafficMirrorFiltersOperationRequest.cs` |
| `ActionDescribeTrafficMirrorFiltersRequest` | `src/AmazonEc2/Models/ActionDescribeTrafficMirrorFiltersRequest.cs` |

