<!-- Generated file — do not edit; regenerated with the SDK. -->

# SpotInstances — operations

Accessor: `client.SpotInstances` · Source: `src/AmazonEc2/Api/SpotInstances.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeSpotInstanceRequests

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSpotInstanceRequests(DescribeSpotInstanceRequestsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeSpotInstanceRequestsOperationRequest` | `src/AmazonEc2/Requests/SpotInstances/DescribeSpotInstanceRequestsOperationRequest.cs` |
| `ActionDescribeSpotInstanceRequestsRequest` | `src/AmazonEc2/Models/ActionDescribeSpotInstanceRequestsRequest.cs` |

### RequestSpotInstances2

- **Auth**: `options.Sigv4`
- **Signature**: `RequestSpotInstances2(RequestSpotInstances2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RequestSpotInstances2Request` | `src/AmazonEc2/Requests/SpotInstances/RequestSpotInstances2Request.cs` |
| `ActionRequestSpotInstancesRequestAmazonElasticComputeCloudSpotInstancesApi` | `src/AmazonEc2/Models/ActionRequestSpotInstancesRequestAmazonElasticComputeCloudSpotInstancesApi.cs` |

