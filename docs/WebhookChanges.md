# ElasticEmail.Model.WebhookChanges
Changes to a webhook. Every field is optional: a field left out, or sent as null, keeps its current value, while false is a value like any other and turns the setting off. Signing and the delivery method cannot be changed.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | New name, at most 150 characters. Left out or null keeps the current one; a blank name is refused. | [optional] 
**Url** | **string** | New absolute http or https URL, at most 200 characters, that leads to a public internet address, not a private, loopback or other internal one. A URL other than the current one must answer a test notification, sent and signed the way the webhook sends, with a 2xx status before it is saved; the current URL sent back unchanged is not tested again. Left out or null keeps the current one; an empty URL is refused. | [optional] 
**IsEnabled** | **bool?** | True to send notifications, false to stop sending them. Left out or null keeps the current state. | [optional] 
**Events** | [**WebhookEventChanges**](WebhookEventChanges.md) |  | [optional] 
**NotifyOncePerEmail** | **bool?** | True to send only the first occurrence of each event for an email, false to send every occurrence. Left out or null keeps the current setting. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

