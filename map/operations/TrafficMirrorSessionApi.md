<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrafficMirrorSessionApi — operations

Accessor: `client.TrafficMirrorSessionApi` · Source: `src/AmazonEc2/Api/TrafficMirrorSessionApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTrafficMirrorSession

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTrafficMirrorSession(CreateTrafficMirrorSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTrafficMirrorSessionOperationRequest` | `src/AmazonEc2/Requests/TrafficMirrorSessionApi/CreateTrafficMirrorSessionOperationRequest.cs` |
| `ActionCreateTrafficMirrorSessionRequest` | `src/AmazonEc2/Models/ActionCreateTrafficMirrorSessionRequest.cs` |

### DeleteTrafficMirrorSession

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTrafficMirrorSession(DeleteTrafficMirrorSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTrafficMirrorSessionOperationRequest` | `src/AmazonEc2/Requests/TrafficMirrorSessionApi/DeleteTrafficMirrorSessionOperationRequest.cs` |
| `ActionDeleteTrafficMirrorSessionRequest` | `src/AmazonEc2/Models/ActionDeleteTrafficMirrorSessionRequest.cs` |

### DescribeTrafficMirrorSessions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTrafficMirrorSessions(DescribeTrafficMirrorSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeTrafficMirrorSessionsOperationRequest` | `src/AmazonEc2/Requests/TrafficMirrorSessionApi/DescribeTrafficMirrorSessionsOperationRequest.cs` |
| `ActionDescribeTrafficMirrorSessionsRequest` | `src/AmazonEc2/Models/ActionDescribeTrafficMirrorSessionsRequest.cs` |

### ModifyTrafficMirrorSession

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyTrafficMirrorSession(ModifyTrafficMirrorSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyTrafficMirrorSessionOperationRequest` | `src/AmazonEc2/Requests/TrafficMirrorSessionApi/ModifyTrafficMirrorSessionOperationRequest.cs` |
| `ActionModifyTrafficMirrorSessionRequest` | `src/AmazonEc2/Models/ActionModifyTrafficMirrorSessionRequest.cs` |

