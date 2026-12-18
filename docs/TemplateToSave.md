# ElasticEmail.Model.TemplateToSave
Complete definition used to create or replace a template. A PUT is destructive: a field left out clears the stored value, so first read the template and send every value that must remain.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | Unique name for the template. It is required for create and update; an update may rename the template by supplying a different name. Renames preserve letter case exactly. | 
**Subject** | **string** | The email subject, or null to clear it on an update. | [optional] 
**Body** | [**List&lt;TemplateBodyPart&gt;**](TemplateBodyPart.md) | The HTML, CSS, plain-text and AMP body parts, or null to clear the body on an update. Each ContentType may appear at most once. | [optional] 
**TemplateScope** | **TemplateScope** |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

