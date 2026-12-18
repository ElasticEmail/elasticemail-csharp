# ElasticEmail.Model.EmailVerification
The outcome of verifying one email address.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Account** | **string** | Local part of the verified address. | 
**Domain** | **string** | Domain part of the verified address. | 
**Email** | **string** | Full address that was verified. | 
**SuggestedSpelling** | **string** | Suggested correction when the address may contain a spelling mistake. | [optional] 
**Disposable** | **bool** | Whether the address has a temporary domain. | 
**Role** | **bool** | Whether the address is a role address, such as info@. | 
**Reason** | **string** | Reasons contributing to the verification result. | 
**DateAdded** | **DateTime** | UTC time at which the verification was recorded. | 
**Result** | **EmailVerificationStatus** |  | 
**PredictedScore** | **float** | Predicted deliverability score. | 
**PredictedStatus** | **EmailPredictedVerificationStatus** |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

