# ElasticEmail.Model.EmailMessage
One email that was sent, with its content and what happened to it.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MessageId** | **string** | The email&#39;s message id. | 
**TransactionId** | **string** | The send it belongs to. | 
**From** | **string** | The sender. | [optional] 
**EnvelopeFrom** | **string** | The envelope (return-path) sender. | [optional] 
**To** | **string** | The recipient. | 
**Subject** | **string** | The subject line. | [optional] 
**Body** | **string** | The body as HTML. | [optional] 
**Status** | **EmailMessageStatus** |  | 
**StatusChangedAt** | **DateTime** | When the status last changed. | 
**SentAt** | **DateTime?** | When the email was sent, once it has been. | [optional] 
**OpenedAt** | **DateTime?** | When the email was first opened, if it has been. | [optional] 
**ClickedAt** | **DateTime?** | When a link in the email was first clicked, if one has been. | [optional] 
**Error** | **string** | Why the email was not delivered, when it was not. | [optional] 
**Attachments** | [**List&lt;EmailMessageAttachment&gt;**](EmailMessageAttachment.md) | The files the email carried. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

