# ElasticEmail.Model.EmailSettingsChanges
Email settings to change. Omitted or null values retain their current values.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**RequiresEmailCredits** | **bool?** | Whether the subaccount requires email credits to send. | [optional] 
**MonthlyRefillCredits** | **int?** | Credits refilled each month. | [optional] 
**DailySendLimit** | **int?** | Maximum messages sent per day. | [optional] 
**EmailSizeLimit** | **int?** | Maximum email size in megabytes, from 1 to the parent&#39;s limit; an existing value may be retained. | [optional] 
**MaxContacts** | **int?** | Maximum contacts, or zero to use the parent&#39;s limit. | [optional] 
**EnablePrivateIPPurchase** | **bool?** | Whether the subaccount may purchase a private IP. | [optional] 
**PoolName** | **string** | The sending pool name. | [optional] 
**ValidSenderDomainOnly** | **bool?** | Whether sending requires a verified sender domain. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

