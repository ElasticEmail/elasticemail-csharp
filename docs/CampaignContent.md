# ElasticEmail.Model.CampaignContent
One email content variant of a campaign.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**PoolName** | **string** | Account pool used to send this content, when one is selected. | [optional] 
**From** | **string** | Verified sender address, optionally with a display name. | 
**ReplyTo** | **string** | Reply-to address, optionally with a display name. | [optional] 
**Subject** | **string** | Email subject line. | [optional] 
**TemplateName** | **string** | Existing template name to apply, when one is selected. | [optional] 
**AttachFiles** | **List&lt;string&gt;** | Previously uploaded files to include as attachments. | [optional] 
**Utm** | [**CampaignUtm**](CampaignUtm.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

