<!-- Generated file — do not edit; regenerated with the SDK. -->

# InstanceEventNotificationAttribute — operations

Accessor: `client.InstanceEventNotificationAttribute` · Source: `src/AmazonEc2/Api/InstanceEventNotificationAttribute.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeregisterInstanceEventNotificationAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterInstanceEventNotificationAttributes(DeregisterInstanceEventNotificationAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeregisterInstanceEventNotificationAttributesOperationRequest` | `src/AmazonEc2/Requests/InstanceEventNotificationAttribute/DeregisterInstanceEventNotificationAttributesOperationRequest.cs` |
| `ActionDeregisterInstanceEventNotificationAttributesRequest` | `src/AmazonEc2/Models/ActionDeregisterInstanceEventNotificationAttributesRequest.cs` |

### DescribeInstanceEventNotificationAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInstanceEventNotificationAttributes(DescribeInstanceEventNotificationAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeInstanceEventNotificationAttributesOperationRequest` | `src/AmazonEc2/Requests/InstanceEventNotificationAttribute/DescribeInstanceEventNotificationAttributesOperationRequest.cs` |
| `ActionDescribeInstanceEventNotificationAttributesRequest` | `src/AmazonEc2/Models/ActionDescribeInstanceEventNotificationAttributesRequest.cs` |

### RegisterInstanceEventNotificationAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterInstanceEventNotificationAttributes(RegisterInstanceEventNotificationAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RegisterInstanceEventNotificationAttributesOperationRequest` | `src/AmazonEc2/Requests/InstanceEventNotificationAttribute/RegisterInstanceEventNotificationAttributesOperationRequest.cs` |
| `ActionRegisterInstanceEventNotificationAttributesRequest` | `src/AmazonEc2/Models/ActionRegisterInstanceEventNotificationAttributesRequest.cs` |

