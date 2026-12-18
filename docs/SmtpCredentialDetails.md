# ElasticEmail.Model.SmtpCredentialDetails
An SMTP credential, without its password, which is returned only when the credential is created. An SMTP credential can only send email over SMTP.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | The SMTP username, an email address, unique across Elastic Email. Used in the credential&#39;s path. | 
**CreatedAt** | **DateTime** | When the credential was created. | 
**LastUsedAt** | **DateTime?** | When the credential was last used, when it has been. | [optional] 
**ExpiresAt** | **DateTime?** | When the credential stops working, when it was given an expiry. | [optional] 
**AllowedIpRanges** | **List&lt;string&gt;** | IP addresses and ranges (single address, CIDR or a-b range) the credential can be used from. Empty when it can be used from any address. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

