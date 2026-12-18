# ElasticEmail.Model.WebhookEventChanges
Events to turn on or off. Each event left out, or sent as null, keeps its current setting; false turns it off.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Sent** | **bool?** | An email was delivered. | [optional] 
**Opened** | **bool?** | A recipient opened an email. | [optional] 
**Clicked** | **bool?** | A recipient clicked a link in an email. | [optional] 
**Unsubscribed** | **bool?** | A recipient unsubscribed. | [optional] 
**AbuseReport** | **bool?** | A recipient reported an email as spam. | [optional] 
**Error** | **bool?** | An email could not be delivered. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

