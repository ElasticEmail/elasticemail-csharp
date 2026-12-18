# ElasticEmail.Model.DomainDetails
A sending domain configured for the account, with the state of the DNS records Elastic Email checks.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | The domain name, e.g. example.com. | 
**IsDefault** | **bool** | Whether the account&#39;s default sender uses this domain. | 
**RequiresVerification** | **bool** | True while SPF, DKIM or the tracking domain still fail verification; emails from the domain may be delivered poorly until fixed. | 
**HasEverBeenVerified** | **bool** | Whether the domain passed verification at least once. | 
**Dns** | [**DomainDnsChecks**](DomainDnsChecks.md) |  | 
**DkimRecord** | [**DomainDkimRecord**](DomainDkimRecord.md) |  | [optional] 
**Tracking** | [**DomainTracking**](DomainTracking.md) |  | 
**Bounces** | [**DomainBounces**](DomainBounces.md) |  | 
**IsMarkedForDeletion** | **bool** | Whether the domain&#39;s HTTPS tracking is scheduled for removal. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

