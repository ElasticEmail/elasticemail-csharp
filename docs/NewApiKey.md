# ElasticEmail.Model.NewApiKey
An API key just created, with its token. The token is in this response only and can never be read again.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Token** | **string** | The key&#39;s secret, sent in the X-Auth-Token header to authenticate. Returned only in this response and never again: store it now. If it is lost, delete the key and create a new one. | 
**ApiKey** | [**ApiKeyDetails**](ApiKeyDetails.md) |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

