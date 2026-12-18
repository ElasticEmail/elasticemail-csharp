# ElasticEmail.Model.NewSmtpCredential
An SMTP credential just created, with its password. The password is in this response only and can never be read again.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Password** | **string** | The SMTP password, used with Name as the SMTP username. Returned only in this response and never again: store it now. If it is lost, delete the credential and create a new one. | 
**SmtpCredential** | [**SmtpCredentialDetails**](SmtpCredentialDetails.md) |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

