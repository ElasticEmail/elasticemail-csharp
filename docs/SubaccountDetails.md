# ElasticEmail.Model.SubaccountDetails
A subaccount belonging to the caller's account.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**PublicAccountId** | **string** | The public identifier of the subaccount. | 
**Email** | **string** | The subaccount&#39;s email address. | 
**Status** | **SubaccountStatus** |  | 
**EmailCredits** | **int** | The number of email credits available to the subaccount. | 
**TotalEmailsSent** | **long** | The total number of emails sent by the subaccount. | 
**ContactsCount** | **int** | The number of contacts stored by the subaccount. | 
**LastActivity** | **DateTime** | The most recent account activity. | 
**Reputation** | **double** | The subaccount&#39;s reputation score. | 
**EmailSettings** | [**EmailSettings**](EmailSettings.md) |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

