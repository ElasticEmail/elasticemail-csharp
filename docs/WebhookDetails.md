# ElasticEmail.Model.WebhookDetails
A webhook: the endpoint Elastic Email notifies, and the events it is notified of.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Identifier of the webhook, a UUID, used in its path and sent with every signed notification as X-ElasticEmail-Webhook-Id. | 
**Name** | **string** | Name the webhook is listed under, when it was given one. | [optional] 
**Url** | **string** | Endpoint the notifications are sent to. | 
**IsEnabled** | **bool** | Whether notifications are sent. A disabled webhook keeps its settings and sends nothing. | 
**Events** | [**WebhookEvents**](WebhookEvents.md) |  | 
**NotifyOncePerEmail** | **bool** | Whether only the first occurrence of each event is sent for an email, rather than every occurrence. | 
**SigningEnabled** | **bool** | Whether every request carries an HMAC-SHA256 signature made with the webhook&#39;s signing secret. Chosen when the webhook is added and cannot be changed. | 
**DeliveryMethod** | **WebhookDelivery** |  | 
**SigningSecret** | **string** | Secret the signatures are made with. Present only in the response that adds a signed webhook and in the one that rotates its secret, and never returned again: store it when it is returned. | [optional] 
**CreatedAt** | **DateTime?** | When the webhook was added, when known. | [optional] 
**UpdatedAt** | **DateTime?** | When the webhook was last changed, when it has been. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

