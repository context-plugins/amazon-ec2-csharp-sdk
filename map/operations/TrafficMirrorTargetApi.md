<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrafficMirrorTargetApi — operations

Accessor: `client.TrafficMirrorTargetApi` · Source: `src/AmazonEc2/Api/TrafficMirrorTargetApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTrafficMirrorTarget

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTrafficMirrorTarget(CreateTrafficMirrorTargetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTrafficMirrorTargetOperationRequest` | `src/AmazonEc2/Requests/TrafficMirrorTargetApi/CreateTrafficMirrorTargetOperationRequest.cs` |
| `ActionCreateTrafficMirrorTargetRequest` | `src/AmazonEc2/Models/ActionCreateTrafficMirrorTargetRequest.cs` |

### DeleteTrafficMirrorTarget

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTrafficMirrorTarget(DeleteTrafficMirrorTargetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTrafficMirrorTargetOperationRequest` | `src/AmazonEc2/Requests/TrafficMirrorTargetApi/DeleteTrafficMirrorTargetOperationRequest.cs` |
| `ActionDeleteTrafficMirrorTargetRequest` | `src/AmazonEc2/Models/ActionDeleteTrafficMirrorTargetRequest.cs` |

### DescribeTrafficMirrorTargets

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTrafficMirrorTargets(DescribeTrafficMirrorTargetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeTrafficMirrorTargetsOperationRequest` | `src/AmazonEc2/Requests/TrafficMirrorTargetApi/DescribeTrafficMirrorTargetsOperationRequest.cs` |
| `ActionDescribeTrafficMirrorTargetsRequest` | `src/AmazonEc2/Models/ActionDescribeTrafficMirrorTargetsRequest.cs` |

