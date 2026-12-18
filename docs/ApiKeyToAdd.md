# ElasticEmail.Model.ApiKeyToAdd
An API key to create. Give either AccessLevels or Preset, not both.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | Name to create the key under, unique among the account&#39;s keys, at most 100 characters and without /, \\, tab or line feed. | 
**AccessLevels** | [**List&lt;AccessLevel&gt;**](AccessLevel.md) | Access levels to grant. Each must be on the account&#39;s plan and held by the key making this call. SendSmtp cannot be granted to an API key: create an SMTP credential for that. | [optional] 
**Preset** | **ApiKeyPreset** |  | [optional] 
**ExpiresAt** | **DateTime?** | When the key stops working, in UTC; it must be in the future. Left out, the key works until it is deleted. | [optional] 
**AllowedIpRanges** | **List&lt;string&gt;** | IP addresses and ranges (single address, CIDR or a-b range) the key can be used from. Left out or empty, the key can be used from any address. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

