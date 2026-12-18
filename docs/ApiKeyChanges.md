# ElasticEmail.Model.ApiKeyChanges
Changes to an API key. Every field is optional: a field left out, or sent as null, keeps its current value.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | New name, unique among the account&#39;s keys. Left out or null keeps the current one. | [optional] 
**AccessLevels** | [**List&lt;AccessLevel&gt;**](AccessLevel.md) | Access levels the key holds from now on, replacing the current ones. Left out or null keeps the current ones. Give either AccessLevels or Preset, not both. | [optional] 
**Preset** | **ApiKeyPreset** |  | [optional] 
**ExpiresAt** | **DateTime?** | New expiry, in UTC, in the future. Left out or null keeps the current one; use RemoveExpiry to remove it. | [optional] 
**RemoveExpiry** | **bool?** | True to remove the expiry, so the key works until it is deleted. Cannot be combined with ExpiresAt. | [optional] 
**AllowedIpRanges** | **List&lt;string&gt;** | IP addresses and ranges the key can be used from from now on, replacing the current ones. An empty list lets the key be used from any address; left out or null keeps the current ones. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

