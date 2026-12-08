<!-- Generated file — do not edit; regenerated with the SDK. -->

# TransitGatewayRouteTableAnnouncementApi — operations

Accessor: `client.TransitGatewayRouteTableAnnouncementApi` · Source: `src/AmazonEc2/Api/TransitGatewayRouteTableAnnouncementApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTransitGatewayRouteTableAnnouncement

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTransitGatewayRouteTableAnnouncement(CreateTransitGatewayRouteTableAnnouncementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTransitGatewayRouteTableAnnouncementOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayRouteTableAnnouncementApi/CreateTransitGatewayRouteTableAnnouncementOperationRequest.cs` |
| `ActionCreateTransitGatewayRouteTableAnnouncementRequest` | `src/AmazonEc2/Models/ActionCreateTransitGatewayRouteTableAnnouncementRequest.cs` |

### DeleteTransitGatewayRouteTableAnnouncement

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTransitGatewayRouteTableAnnouncement(DeleteTransitGatewayRouteTableAnnouncementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTransitGatewayRouteTableAnnouncementOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayRouteTableAnnouncementApi/DeleteTransitGatewayRouteTableAnnouncementOperationRequest.cs` |
| `ActionDeleteTransitGatewayRouteTableAnnouncementRequest` | `src/AmazonEc2/Models/ActionDeleteTransitGatewayRouteTableAnnouncementRequest.cs` |

### DescribeTransitGatewayRouteTableAnnouncements

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTransitGatewayRouteTableAnnouncements(DescribeTransitGatewayRouteTableAnnouncementsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeTransitGatewayRouteTableAnnouncementsOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayRouteTableAnnouncementApi/DescribeTransitGatewayRouteTableAnnouncementsOperationRequest.cs` |
| `ActionDescribeTransitGatewayRouteTableAnnouncementsRequest` | `src/AmazonEc2/Models/ActionDescribeTransitGatewayRouteTableAnnouncementsRequest.cs` |

