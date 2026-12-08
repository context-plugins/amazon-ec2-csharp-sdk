<!-- Generated file — do not edit; regenerated with the SDK. -->

# SecurityGroups — operations

Accessor: `client.SecurityGroups` · Source: `src/AmazonEc2/Api/SecurityGroups.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ApplySecurityGroupsToClientVpnTargetNetwork

- **Auth**: `options.Sigv4`
- **Signature**: `ApplySecurityGroupsToClientVpnTargetNetwork(ApplySecurityGroupsToClientVpnTargetNetworkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ApplySecurityGroupsToClientVpnTargetNetworkOperationRequest` | `src/AmazonEc2/Requests/SecurityGroups/ApplySecurityGroupsToClientVpnTargetNetworkOperationRequest.cs` |
| `ActionApplySecurityGroupsToClientVpnTargetNetworkRequest` | `src/AmazonEc2/Models/ActionApplySecurityGroupsToClientVpnTargetNetworkRequest.cs` |

### AuthorizeSecurityGroupIngress2

- **Auth**: `options.Sigv4`
- **Signature**: `AuthorizeSecurityGroupIngress2(AuthorizeSecurityGroupIngress2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AuthorizeSecurityGroupIngress2Request` | `src/AmazonEc2/Requests/SecurityGroups/AuthorizeSecurityGroupIngress2Request.cs` |
| `ActionAuthorizeSecurityGroupIngressRequest` | `src/AmazonEc2/Models/ActionAuthorizeSecurityGroupIngressRequest.cs` |

### CreateSecurityGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSecurityGroup(CreateSecurityGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSecurityGroupOperationRequest` | `src/AmazonEc2/Requests/SecurityGroups/CreateSecurityGroupOperationRequest.cs` |
| `ActionCreateSecurityGroupRequest` | `src/AmazonEc2/Models/ActionCreateSecurityGroupRequest.cs` |

### DeleteSecurityGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSecurityGroup(DeleteSecurityGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSecurityGroupOperationRequest` | `src/AmazonEc2/Requests/SecurityGroups/DeleteSecurityGroupOperationRequest.cs` |
| `ActionDeleteSecurityGroupRequest` | `src/AmazonEc2/Models/ActionDeleteSecurityGroupRequest.cs` |

### DescribeSecurityGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSecurityGroups(DescribeSecurityGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeSecurityGroupsOperationRequest` | `src/AmazonEc2/Requests/SecurityGroups/DescribeSecurityGroupsOperationRequest.cs` |
| `ActionDescribeSecurityGroupsRequest` | `src/AmazonEc2/Models/ActionDescribeSecurityGroupsRequest.cs` |

### GetSecurityGroupsForVpc

- **Auth**: `options.Sigv4`
- **Signature**: `GetSecurityGroupsForVpc(GetSecurityGroupsForVpcOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetSecurityGroupsForVpcOperationRequest` | `src/AmazonEc2/Requests/SecurityGroups/GetSecurityGroupsForVpcOperationRequest.cs` |
| `ActionGetSecurityGroupsForVpcRequest` | `src/AmazonEc2/Models/ActionGetSecurityGroupsForVpcRequest.cs` |

