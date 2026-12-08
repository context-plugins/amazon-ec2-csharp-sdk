<!-- Generated file — do not edit; regenerated with the SDK. -->

# VpcEndpointConnectionNotification — operations

Accessor: `client.VpcEndpointConnectionNotification` · Source: `src/AmazonEc2/Api/VpcEndpointConnectionNotification.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVpcEndpointConnectionNotification

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVpcEndpointConnectionNotification(CreateVpcEndpointConnectionNotificationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateVpcEndpointConnectionNotificationOperationRequest` | `src/AmazonEc2/Requests/VpcEndpointConnectionNotification/CreateVpcEndpointConnectionNotificationOperationRequest.cs` |
| `ActionCreateVpcEndpointConnectionNotificationRequest` | `src/AmazonEc2/Models/ActionCreateVpcEndpointConnectionNotificationRequest.cs` |

### DeleteVpcEndpointConnectionNotifications

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVpcEndpointConnectionNotifications(DeleteVpcEndpointConnectionNotificationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteVpcEndpointConnectionNotificationsOperationRequest` | `src/AmazonEc2/Requests/VpcEndpointConnectionNotification/DeleteVpcEndpointConnectionNotificationsOperationRequest.cs` |
| `ActionDeleteVpcEndpointConnectionNotificationsRequest` | `src/AmazonEc2/Models/ActionDeleteVpcEndpointConnectionNotificationsRequest.cs` |

### DescribeVpcEndpointConnectionNotifications

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpcEndpointConnectionNotifications(DescribeVpcEndpointConnectionNotificationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeVpcEndpointConnectionNotificationsOperationRequest` | `src/AmazonEc2/Requests/VpcEndpointConnectionNotification/DescribeVpcEndpointConnectionNotificationsOperationRequest.cs` |
| `ActionDescribeVpcEndpointConnectionNotificationsRequest` | `src/AmazonEc2/Models/ActionDescribeVpcEndpointConnectionNotificationsRequest.cs` |

### ModifyVpcEndpointConnectionNotification

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyVpcEndpointConnectionNotification(ModifyVpcEndpointConnectionNotificationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyVpcEndpointConnectionNotificationOperationRequest` | `src/AmazonEc2/Requests/VpcEndpointConnectionNotification/ModifyVpcEndpointConnectionNotificationOperationRequest.cs` |
| `ActionModifyVpcEndpointConnectionNotificationRequest` | `src/AmazonEc2/Models/ActionModifyVpcEndpointConnectionNotificationRequest.cs` |

