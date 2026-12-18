# ElasticEmail.Model.EventHorizon
Retention boundary for a message's event history.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**HistoryComplete** | **bool** | True when delivery reached a final outcome. False while delivery is pending or when the log partition is no longer retained. | 
**Detail** | **string** | Why the history is not final yet or why earlier history cannot be returned. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

