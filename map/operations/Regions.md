<!-- Generated file — do not edit; regenerated with the SDK. -->

# Regions — operations

Accessor: `client.Regions` · Source: `src/AmazonEc2/Api/Regions.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeAvailabilityZones2

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAvailabilityZones2(DescribeAvailabilityZones2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeAvailabilityZones2Request` | `src/AmazonEc2/Requests/Regions/DescribeAvailabilityZones2Request.cs` |
| `ActionDescribeAvailabilityZonesRequest` | `src/AmazonEc2/Models/ActionDescribeAvailabilityZonesRequest.cs` |

### DescribeRegions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRegions(DescribeRegionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeRegionsOperationRequest` | `src/AmazonEc2/Requests/Regions/DescribeRegionsOperationRequest.cs` |
| `ActionDescribeRegionsRequest` | `src/AmazonEc2/Models/ActionDescribeRegionsRequest.cs` |

