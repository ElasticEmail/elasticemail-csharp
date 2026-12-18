# ElasticEmail.Model.AccessLevel
A permission an API key holds. Every v5 operation names the one it requires in x-access-level, and a key without it is refused with forbidden, naming the level. View levels allow reading a part of the account, Modify levels allow changing it (and do not include reading it). SendHttp allows sending email over the API, SendSmtp over SMTP (SMTP credentials only). ViewAccessTokens and ModifyAccessTokens allow reading and managing API keys and SMTP credentials, Security allows changing the account's password and security settings, Export allows exporting data to files. ModifyLanguage, ViewSupport, ModifySupport, ViewCustomFields, ModifySubscriptionAntiSpam and SendSMS are no longer checked by any operation; ViewDragDropEditor, ViewTemplateEditor, ViewHTMLEditor and ViewAITools are only checked by the dashboard.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

