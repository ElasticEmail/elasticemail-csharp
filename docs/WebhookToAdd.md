# ElasticEmail.Model.WebhookToAdd
A webhook to add to the account.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | Name to list the webhook under, at most 150 characters. | 
**Url** | **string** | Absolute http or https URL of the endpoint to notify, at most 200 characters, as final (redirects are not followed for PostJson or signed webhooks). It must lead to a public internet address, not a private, loopback or other internal one. It must answer a test notification with a 2xx status before the webhook is added (401 or 403 also, for a signed webhook), and no other webhook on the account may use it. | 
**Events** | [**WebhookEventsToAdd**](WebhookEventsToAdd.md) |  | [optional] 
**NotifyOncePerEmail** | **bool?** | Whether to send only the first occurrence of each event for an email, rather than every occurrence. Defaults to false. | [optional] 
**SigningEnabled** | **bool?** | Whether to sign every request with HMAC-SHA256, so the endpoint can check that it came from Elastic Email; Add Webhook describes how to verify it. The secret is returned once, in this operation&#39;s response. Defaults to false. Cannot be changed after the webhook is added. | [optional] 
**DeliveryMethod** | **WebhookDelivery** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

