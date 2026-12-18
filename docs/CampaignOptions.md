# ElasticEmail.Model.CampaignOptions
Scheduling, tracking and split-test options for a campaign.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**DeliveryOptimization** | **CampaignDeliveryOptimization** |  | [optional] 
**TrackOpens** | **bool?** | Whether open tracking is enabled. Null uses the account default. | [optional] 
**TrackClicks** | **bool?** | Whether click tracking is enabled. Null uses the account default. | [optional] 
**ScheduleFor** | **DateTime?** | UTC date and time to send this campaign, when scheduled. | [optional] 
**TriggerFrequency** | **double?** | Minutes between recurring sends. Defaults to 0 when omitted. | [optional] 
**TriggerCount** | **int?** | Number of recurring sends. Defaults to 1 when omitted. | [optional] 
**SplitOptions** | [**CampaignSplitOptions**](CampaignSplitOptions.md) |  | [optional] 
**SendAtLocalTime** | **bool?** | Whether each recipient receives the email at its local time. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

