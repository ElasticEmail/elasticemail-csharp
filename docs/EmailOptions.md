# ElasticEmail.Model.EmailOptions
How an email is sent.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**DelayMinutes** | **int?** | How many minutes to hold the email before sending it, at most 50400 (35 days). Leave it out to send now. | [optional] 
**PoolName** | **string** | Name of the account&#39;s IP pool to send through. | [optional] 
**ChannelName** | **string** | Name of the channel the send is reported under. | [optional] 
**Encoding** | **EmailEncoding** |  | [optional] 
**TrackOpens** | **bool?** | Whether opens are tracked. Leave it out for the account&#39;s setting; only some accounts may turn it off. | [optional] 
**TrackClicks** | **bool?** | Whether clicks are tracked. Leave it out for the account&#39;s setting; only some accounts may turn it off. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

