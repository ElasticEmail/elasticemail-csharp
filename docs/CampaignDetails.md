# ElasticEmail.Model.CampaignDetails
A campaign, including its recipients, content and delivery state.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | The campaign&#39;s unique name. | 
**Status** | **CampaignStatus** |  | 
**Recipients** | [**CampaignRecipients**](CampaignRecipients.md) |  | 
**ExcludedRecipients** | [**CampaignRecipients**](CampaignRecipients.md) |  | [optional] 
**Options** | [**CampaignOptions**](CampaignOptions.md) |  | 
**Content** | [**List&lt;CampaignContent&gt;**](CampaignContent.md) | Email content variants. Multiple variants create a split campaign. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

