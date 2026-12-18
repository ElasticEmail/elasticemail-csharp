# ElasticEmail.Model.StatisticsSummary
Delivery and engagement totals for a period or a single sending channel.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Recipients** | **long** | Total recipients across email and SMS sends. | 
**EmailTotal** | **long** | Total email recipients. | 
**SmsTotal** | **long** | Total SMS recipients. | 
**Delivered** | **long** | Recipients whose messages were delivered. | 
**Bounced** | **long** | Recipients whose messages bounced, excluding messages not delivered or manually cancelled. | 
**InProgress** | **long** | Recipients with messages still being processed. | 
**Opened** | **long** | Messages opened by their recipients. | 
**Clicked** | **long** | Messages with at least one tracked link click. | 
**Unsubscribed** | **long** | Recipients who unsubscribed. | 
**Complaints** | **long** | Messages reported as spam or abuse. | 
**Inbound** | **long** | Inbound messages received by the account. | 
**ManualCancel** | **long** | Messages manually cancelled before delivery. | 
**NotDelivered** | **long** | Messages not delivered for reasons other than a bounce. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

