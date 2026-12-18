# ElasticEmail.Model.ContactActivity
The email a contact got, and what the contact did with it.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**TotalSent** | **int** | How many emails were sent to the contact. | 
**TotalFailed** | **int** | How many emails to the contact failed. | 
**TotalOpened** | **int** | How many times the contact opened an email. | 
**TotalClicked** | **int** | How many times the contact clicked a link in an email. | 
**LastSent** | **DateTime?** | When an email was last sent to the contact. | [optional] 
**LastOpened** | **DateTime?** | When the contact last opened an email. | [optional] 
**LastClicked** | **DateTime?** | When the contact last clicked a link in an email. | [optional] 
**LastFailed** | **DateTime?** | When an email to the contact last failed. | [optional] 
**LastIP** | **string** | The IP address of the contact&#39;s last open or click. | [optional] 
**ErrorCode** | **int?** | The error code of the last failed email, when recorded. | [optional] 
**FriendlyErrorMessage** | **string** | A readable description of the last failure, when recorded. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

