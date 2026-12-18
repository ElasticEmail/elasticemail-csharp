# ElasticEmail.Model.CampaignToSave
Complete definition used to create or replace a campaign.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | Campaign name. It is required when creating; on an update it must be omitted or equal the path name, because v5 does not rename campaigns. | [optional] 
**Status** | **CampaignStatus** |  | 
**Recipients** | [**CampaignRecipients**](CampaignRecipients.md) |  | 
**ExcludedRecipients** | [**CampaignRecipients**](CampaignRecipients.md) |  | [optional] 
**Options** | [**CampaignOptions**](CampaignOptions.md) |  | [optional] 
**Content** | [**List&lt;CampaignContent&gt;**](CampaignContent.md) | Email content variants. At least one item is required. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

