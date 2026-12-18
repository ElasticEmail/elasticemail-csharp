# ElasticEmail.Model.EmailContent
What an email says and who it is from. Give a Body, a TemplateName, or both.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**From** | **string** | The sender, with an optional name, e.g. John Doe &lt;john@example.com&gt;. Its domain must be verified on the account. May be left out when TemplateName names a template that has a sender. | [optional] 
**ReplyTo** | **string** | Where replies go, with an optional name, e.g. Support &lt;support@example.com&gt;. | [optional] 
**Subject** | **string** | The subject line. | [optional] 
**TemplateName** | **string** | Name of a template on the account to send. Body parts given as well replace the template&#39;s own. | [optional] 
**Body** | [**List&lt;EmailBodyPart&gt;**](EmailBodyPart.md) | The body, at most one part of each type. | [optional] 
**Merge** | [**List&lt;EmailMergeField&gt;**](EmailMergeField.md) | Merge fields shared by every recipient, used in the content as {name}. | [optional] 
**Headers** | [**List&lt;EmailHeader&gt;**](EmailHeader.md) | Custom email headers. | [optional] 
**Postback** | **string** | Value returned in the email&#39;s delivery notifications, to tie them to this send. | [optional] 
**EnvelopeFrom** | **string** | The envelope (return-path) sender, with an optional name, when it should differ from From. | [optional] 
**AttachFiles** | **List&lt;string&gt;** | Names of files already uploaded to the account, to attach. Files sent with the request itself go as parts of the operation that takes attachments, never here. | [optional] 
**Utm** | [**EmailUtm**](EmailUtm.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

