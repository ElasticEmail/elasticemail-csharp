# ElasticEmail.Model.EmailTransactionStatus
What has happened to a send so far.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**TransactionId** | **string** | The send&#39;s transaction id. | 
**Progress** | **EmailTransactionProgress** |  | 
**RecipientCount** | **int** | How many recipients the send has. | 
**PendingCount** | **int** | How many emails are still waiting to be sent or retried. | 
**DeliveredCount** | **int** | How many emails were delivered. | 
**FailedCount** | **int** | How many emails were not delivered; Failed says which and why. | 
**OpenedCount** | **int** | How many delivered emails were opened. | 
**ClickedCount** | **int** | How many delivered emails had a link clicked. | 
**UnsubscribedCount** | **int** | How many recipients unsubscribed. | 
**AbuseReportCount** | **int** | How many recipients reported the email as spam. | 
**Failed** | [**List&lt;EmailRecipientFailure&gt;**](EmailRecipientFailure.md) | Every recipient that was not delivered, and why. Empty when there is none. | 
**Recipients** | [**EmailTransactionRecipients**](EmailTransactionRecipients.md) |  | [optional] 
**MessageIds** | **List&lt;string&gt;** | The message id of every email in the send, when includeMessageIds was asked for. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

