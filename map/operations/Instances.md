<!-- Generated file — do not edit; regenerated with the SDK. -->

# Instances — operations

Accessor: `client.Instances` · Source: `src/AmazonEc2/Api/Instances.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeInstanceStatus

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInstanceStatus(DescribeInstanceStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeInstanceStatusOperationRequest` | `src/AmazonEc2/Requests/Instances/DescribeInstanceStatusOperationRequest.cs` |
| `ActionDescribeInstanceStatusRequest` | `src/AmazonEc2/Models/ActionDescribeInstanceStatusRequest.cs` |

### DescribeInstances

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInstances(DescribeInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeInstancesOperationRequest` | `src/AmazonEc2/Requests/Instances/DescribeInstancesOperationRequest.cs` |
| `ActionDescribeInstancesRequest` | `src/AmazonEc2/Models/ActionDescribeInstancesRequest.cs` |

### ImportInstance

- **Auth**: `options.Sigv4`
- **Signature**: `ImportInstance(ImportInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ImportInstanceOperationRequest` | `src/AmazonEc2/Requests/Instances/ImportInstanceOperationRequest.cs` |
| `ActionImportInstanceRequest` | `src/AmazonEc2/Models/ActionImportInstanceRequest.cs` |

### RebootInstances

- **Auth**: `options.Sigv4`
- **Signature**: `RebootInstances(RebootInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RebootInstancesOperationRequest` | `src/AmazonEc2/Requests/Instances/RebootInstancesOperationRequest.cs` |
| `ActionRebootInstancesRequest` | `src/AmazonEc2/Models/ActionRebootInstancesRequest.cs` |

### RunInstances

- **Auth**: `options.Sigv4`
- **Signature**: `RunInstances(RunInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RunInstancesOperationRequest` | `src/AmazonEc2/Requests/Instances/RunInstancesOperationRequest.cs` |
| `ActionRunInstancesRequest` | `src/AmazonEc2/Models/ActionRunInstancesRequest.cs` |

### StartInstances

- **Auth**: `options.Sigv4`
- **Signature**: `StartInstances(StartInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `StartInstancesOperationRequest` | `src/AmazonEc2/Requests/Instances/StartInstancesOperationRequest.cs` |
| `ActionStartInstancesRequest` | `src/AmazonEc2/Models/ActionStartInstancesRequest.cs` |

### StopInstances

- **Auth**: `options.Sigv4`
- **Signature**: `StopInstances(StopInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `StopInstancesOperationRequest` | `src/AmazonEc2/Requests/Instances/StopInstancesOperationRequest.cs` |
| `ActionStopInstancesRequest` | `src/AmazonEc2/Models/ActionStopInstancesRequest.cs` |

### TerminateInstances

- **Auth**: `options.Sigv4`
- **Signature**: `TerminateInstances(TerminateInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `TerminateInstancesOperationRequest` | `src/AmazonEc2/Requests/Instances/TerminateInstancesOperationRequest.cs` |
| `ActionTerminateInstancesRequest` | `src/AmazonEc2/Models/ActionTerminateInstancesRequest.cs` |

