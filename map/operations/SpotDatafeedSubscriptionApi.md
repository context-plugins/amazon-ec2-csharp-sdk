<!-- Generated file — do not edit; regenerated with the SDK. -->

# SpotDatafeedSubscriptionApi — operations

Accessor: `client.SpotDatafeedSubscriptionApi` · Source: `src/AmazonEc2/Api/SpotDatafeedSubscriptionApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSpotDatafeedSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSpotDatafeedSubscription(CreateSpotDatafeedSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSpotDatafeedSubscriptionOperationRequest` | `src/AmazonEc2/Requests/SpotDatafeedSubscriptionApi/CreateSpotDatafeedSubscriptionOperationRequest.cs` |
| `ActionCreateSpotDatafeedSubscriptionRequest` | `src/AmazonEc2/Models/ActionCreateSpotDatafeedSubscriptionRequest.cs` |

### DeleteSpotDatafeedSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSpotDatafeedSubscription(DeleteSpotDatafeedSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSpotDatafeedSubscriptionOperationRequest` | `src/AmazonEc2/Requests/SpotDatafeedSubscriptionApi/DeleteSpotDatafeedSubscriptionOperationRequest.cs` |
| `ActionDeleteSpotDatafeedSubscriptionRequest` | `src/AmazonEc2/Models/ActionDeleteSpotDatafeedSubscriptionRequest.cs` |

### DescribeSpotDatafeedSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSpotDatafeedSubscription(DescribeSpotDatafeedSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeSpotDatafeedSubscriptionOperationRequest` | `src/AmazonEc2/Requests/SpotDatafeedSubscriptionApi/DescribeSpotDatafeedSubscriptionOperationRequest.cs` |
| `ActionDescribeSpotDatafeedSubscriptionRequest` | `src/AmazonEc2/Models/ActionDescribeSpotDatafeedSubscriptionRequest.cs` |

