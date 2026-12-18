# ElasticEmail.Model.EmailSettings
Email settings for a subaccount.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**RequiresEmailCredits** | **bool** | Whether the subaccount requires email credits to send. | 
**MonthlyRefillCredits** | **int** | Credits refilled each month. | 
**DailySendLimit** | **int** | Maximum messages sent per day. | 
**EmailSizeLimit** | **int** | Maximum email size in megabytes. | 
**MaxContacts** | **int** | Maximum contacts, or zero to use the parent&#39;s limit. | 
**EnablePrivateIPPurchase** | **bool** | Whether the subaccount may purchase a private IP. | 
**PoolName** | **string** | The sending pool name. | 
**ValidSenderDomainOnly** | **bool?** | Whether sending requires a verified sender domain. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

