# ElasticEmail.Model.Suppression
A suppressed recipient and the reason it cannot receive email.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Email** | **string** | Suppressed email address. | 
**Type** | **SuppressionType** |  | 
**FriendlyErrorMessage** | **string** | Explanation recorded when the address was suppressed, when available. | [optional] 
**ErrorCode** | **int?** | SMTP error code that caused a bounce, when available. | [optional] 
**DateUpdated** | **DateTime?** | When the suppression was last changed. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

