# ElasticEmail.Model.ApiKeyDetails
An API key, without its token, which is returned only when the key is created.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | Name of the key, unique on the account, used in its path. | 
**AccessLevels** | [**List&lt;AccessLevel&gt;**](AccessLevel.md) | Access levels the key holds. An operation the key calls is refused with forbidden unless the key holds the access level the operation names in x-access-level. | 
**CreatedAt** | **DateTime** | When the key was created. | 
**LastUsedAt** | **DateTime?** | When the key was last used, when it has been. | [optional] 
**ExpiresAt** | **DateTime?** | When the key stops working, when it was given an expiry. A key without one works until it is deleted. | [optional] 
**AllowedIpRanges** | **List&lt;string&gt;** | IP addresses and ranges (single address, CIDR or a-b range) the key can be used from. Empty when it can be used from any address. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

