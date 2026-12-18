<!-- BEGIN GENERATED:logo -->
<div align="center">

<img src="src/ElasticEmail/ee-logo.png" alt="Elastic Email" width="96" />
<!-- END GENERATED:logo -->

# Elastic Email C# SDK

<!-- BEGIN GENERATED:header -->
The official C# / .NET client library for the [Elastic Email](https://elasticemail.com) REST API v5.

[![NuGet](https://img.shields.io/nuget/v/ElasticEmail?logo=nuget&label=NuGet&color=004880)](https://www.nuget.org/packages/ElasticEmail)
[![NuGet downloads](https://img.shields.io/nuget/dt/ElasticEmail?logo=nuget&label=downloads&color=004880)](https://www.nuget.org/packages/ElasticEmail)
[![.NET Standard](https://img.shields.io/badge/.NET%20Standard-2.0-512BD4?logo=dotnet)](https://learn.microsoft.com/dotnet/standard/net-standard)
[![API](https://img.shields.io/badge/API-v5-0A7BBB)](https://docs.elasticemail.com/docs/api-reference/v5)
[![OpenAPI Generator](https://img.shields.io/badge/generated%20by-OpenAPI%20Generator-6BA539?logo=openapiinitiative&logoColor=white)](https://openapi-generator.tech)
[![MCP](https://img.shields.io/badge/MCP-compatible-5A45FF)](#use-with-ai-agents)
[![License: MIT](https://img.shields.io/github/license/ElasticEmail/elasticemail-csharp?color=yellow)](LICENSE)

[![Latest release](https://img.shields.io/github/v/release/ElasticEmail/elasticemail-csharp?logo=github&label=release)](https://github.com/ElasticEmail/elasticemail-csharp/releases)
[![Last commit](https://img.shields.io/github/last-commit/ElasticEmail/elasticemail-csharp?logo=github)](https://github.com/ElasticEmail/elasticemail-csharp/commits/master)
[![Open issues](https://img.shields.io/github/issues/ElasticEmail/elasticemail-csharp?logo=github)](https://github.com/ElasticEmail/elasticemail-csharp/issues)
[![GitHub stars](https://img.shields.io/github/stars/ElasticEmail/elasticemail-csharp?style=flat&logo=github)](https://github.com/ElasticEmail/elasticemail-csharp/stargazers)

[What it does](#what-it-does) •
[Installation](#installation) •
[Quick start](#quick-start) •
[Examples](#more-examples) •
[API reference](#api-reference) •
[Models](#models) •
[Contributing](#contributing)

</div>

---
<!-- END GENERATED:header -->

<p align="center">
  <img src=".github/quickstart.gif" alt="Sending a transactional email and loading delivery statistics with the Elastic Email C# SDK" width="820" />
</p>

## What it does

Elastic Email sends email for businesses: the receipts, password resets and other messages an app sends one at a time, and the newsletters and campaigns that go out to a whole contact list.

This library lets your own software use Elastic Email without anyone opening the Elastic Email app. It could send an order confirmation the moment someone buys, add every new sign-up to a mailing list, pause a campaign when a product sells out, or put last week's open and click numbers on your company dashboard.

You'll need an Elastic Email account with an API key, and someone comfortable writing C#. If you'd rather have an AI assistant such as Claude do this work, see [Use with AI agents](#use-with-ai-agents). That route needs no programming.

## What you can do

You can send one email or thousands, with your own content or a saved template, and attach files. Every send gets a transaction ID that you can use later to see what happened to it.

Contacts can be added, updated, imported from a CSV file and exported. You can group them into lists, or into segments that follow a rule, such as everyone who opened an email in the last 30 days. Campaigns go out to those lists and segments, and you can schedule them, pause them or split-test versions against each other.

Statistics show how many emails were delivered, opened, clicked or bounced, for the whole account or for one campaign, and the event log has the same detail for each message. Addresses that bounced or unsubscribed go on a suppression list, so you don't email them again by mistake. You can also check that addresses are valid before you send to them.

Elastic Email can tell your software when something happens to a message, such as a delivery, an open or a bounce, by posting it to a web address you choose (a webhook). Email that arrives at your domain can be forwarded or passed to your server too.

Setup is covered as well: verifying your sending domains, managing API keys, and running sub-accounts for clients or teams.

### For C# developers

- **Transactional and bulk email.** Send single messages, bulk campaigns or CSV merge-file sends.
- **Safe retries.** Pass an `Idempotency-Key` to the send methods so a retried send is delivered and charged only once.
- **Contacts, lists and segments.** Add, update, import, export and bulk-delete contacts.
- **Campaigns and automations.** Create, update, pause and trigger automations for a contact.
- **Templates, files and attachments.** Manage templates and uploaded files.
- **Domains.** Verify sending domains and check SPF, DKIM, tracking and certificate status.
- **Webhooks and inbound routes.** Receive delivery events, optionally signed with HMAC-SHA256 and sent as JSON, and route incoming mail.
- **Statistics, events and suppressions.** Track delivery, bounces, complaints and unsubscribes.
- **Subaccounts and security.** Manage subaccounts and API keys.
- **Sync and async.** Every endpoint has a blocking method and an `…Async` method that takes a `CancellationToken`.

## How it works

<p align="center">
  <img src=".github/how-it-works.svg" alt="Your app calls the Elastic Email REST API through this SDK, AI agents use the hosted MCP server, and Elastic Email posts message events to your webhook endpoint" width="900" />
</p>

Your program talks to Elastic Email through this library, using an API key. AI assistants such as Claude can do many of the same things through the Elastic Email MCP server. When something happens to a message you sent, Elastic Email can post the news straight to your server as a webhook, or your program can read it from the event log later. Webhooks can be signed, so your server can check they really came from Elastic Email.

## Requirements

| Platform | Version |
| --- | --- |
| .NET / .NET Core | 2.0 or later (library targets `netstandard2.0`) |
| .NET Framework | 4.6.1 or later |
| Mono / Xamarin | Any version that supports .NET Standard 2.0 |

You'll also need an Elastic Email **API key**. You can create one in your [API settings](https://app.elasticemail.com/marketing/settings/new/manage-api). Each endpoint's documentation lists the access level it needs.

## Installation

Install the [`ElasticEmail`](https://www.nuget.org/packages/ElasticEmail) package from NuGet:

```bash
dotnet add package ElasticEmail
```

Or with the Package Manager Console:

```powershell
Install-Package ElasticEmail
```

Or add it to your `.csproj`:

<!-- BEGIN GENERATED:install -->
```xml
<PackageReference Include="ElasticEmail" Version="5.0.0" />
```
<!-- END GENERATED:install -->

NuGet installs the dependencies ([RestSharp](https://www.nuget.org/packages/RestSharp), [Newtonsoft.Json](https://www.nuget.org/packages/Newtonsoft.Json), [JsonSubTypes](https://www.nuget.org/packages/JsonSubTypes) and [System.ComponentModel.Annotations](https://www.nuget.org/packages/System.ComponentModel.Annotations)) for you.

## Quick start

> [!IMPORTANT]
> Elastic Email only sends from verified domains. Before your first send, [verify your sending domain](https://docs.elasticemail.com/docs/verify-domain) and use an address on that domain as the sender.

### Configure the client

```csharp
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

var config = new Configuration();
config.BasePath = "https://api.elasticemail.com/v5";
config.ApiKey.Add("X-Auth-Token", Environment.GetEnvironmentVariable("ELASTICEMAIL_API_KEY"));
```

> [!TIP]
> Keep your API key out of source code. Load it from an environment variable, user secrets or a secrets manager.

### Send a transactional email

```csharp
var emails = new EmailsApi(config);

var message = new TransactionalEmail(
    recipients: new TransactionalEmailRecipients(to: new List<string> { "john.doe@example.com" }),
    content: new EmailContent(
        from: "My App <no-reply@yourdomain.com>",
        subject: "Welcome aboard!",
        body: new List<EmailBodyPart>
        {
            new EmailBodyPart(EmailBodyType.Html, "<h1>Hello!</h1><p>Thanks for signing up.</p>"),
            new EmailBodyPart(EmailBodyType.PlainText, "Hello! Thanks for signing up.")
        }
    )
);

try
{
    EmailSendResult result = (await emails.EmailsTransactionalPostAsync(message)).Data;
    Console.WriteLine($"Sent. TransactionID: {result.TransactionId}, MessageID: {result.MessageId}");
}
catch (ApiException e)
{
    Console.WriteLine($"Elastic Email API error {e.ErrorCode}: {e.Message}");
}
```

Every response wraps its result in an envelope: `Data` holds it, and `NextSteps` and `Poll` say what to do next. Errors come back as `application/problem+json` with a stable `code` (such as `validation_failed` or `domain_not_found`), a `title` and a `detail`; `JsonConvert.DeserializeObject<Api5Problem>((string)e.ErrorContent)` reads them. The `from` address must use a domain you've [verified in your Elastic Email account](https://docs.elasticemail.com/docs/verify-domain).

### Retry a send safely (Idempotency-Key)

Pass an `Idempotency-Key` to `EmailsPost`, `EmailsTransactionalPost`, `EmailsMergeFilePost` or the `…WithAttachmentsPost` methods (or their `…Async` variants) so a retry after a timeout or a dropped connection can't send the same email twice. If Elastic Email already processed the key, it returns the stored response (same `TransactionID` and `MessageID`) and sends nothing again.

```csharp
// One key per logical send; reuse it only to retry that same send.
var idempotencyKey = Guid.NewGuid().ToString();

EmailSendResult result = null;
for (var attempt = 1; result == null; attempt++)
{
    var wait = TimeSpan.FromSeconds(2);
    try
    {
        // Returns null when there was no response (network error or timeout).
        result = (await emails.EmailsTransactionalPostAsync(message, idempotencyKey))?.Data;
    }
    catch (ApiException e) when (attempt < 3 && (e.ErrorCode == 409 || e.ErrorCode >= 500))
    {
        if (e.Headers != null && e.Headers.TryGetValue("Retry-After", out var retryAfter))
            wait = TimeSpan.FromSeconds(int.Parse(retryAfter[0]));
    }
    if (result == null && attempt == 3)
        throw new TimeoutException("No response from Elastic Email after 3 attempts.");
    if (result == null)
        await Task.Delay(wait); // then retry with the same key and the same message
}
```

Keys are kept for 24 hours per account, and a retry must send the same body: reusing a key with a different request returns `422` with the code `idempotency_key_reused`. A `409` (`idempotency_key_in_progress`) means the first request with that key is still running, and a `503` (`idempotency_key_unconfirmed`) means the key couldn't be checked, so wait for `Retry-After` and retry with the same key. The parameter is optional, and calls without it work as before.

### Send from a template with merge fields

```csharp
var message = new TransactionalEmail(
    recipients: new TransactionalEmailRecipients(to: new List<string> { "john.doe@example.com" }),
    content: new EmailContent(
        from: "My App <no-reply@yourdomain.com>",
        templateName: "welcome-template",
        merge: new List<EmailMergeField> { new EmailMergeField(name: "firstname", value: "John") }
    )
);

await emails.EmailsTransactionalPostAsync(message);
```

### Using a proxy

```csharp
var webProxy = new System.Net.WebProxy("http://myProxyUrl:80/");
webProxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
config.Proxy = webProxy;
```

### Create a signed webhook

Webhooks can sign every request with HMAC-SHA256 and send events as a `POST` with a JSON body. Both options are set when you create the webhook and can't be changed later. Webhooks created without them keep working as unsigned `GET` requests.

```csharp
var webhooks = new WebhooksApi(config);

var created = (await webhooks.WebhooksPostAsync(new WebhookToAdd(
    name: "my-webhook",
    url: "https://your-app.example.com/webhook",
    events: new WebhookEventsToAdd(sent: true, opened: true, clicked: true),
    signingEnabled: true,
    deliveryMethod: WebhookDelivery.PostJson))).Data;

// Returned only now: store it, e.g. as ELASTICEMAIL_WEBHOOK_SECRET.
Console.WriteLine(created.SigningSecret);
```

`SigningSecret` is returned only when the webhook is created and when you rotate it with `WebhooksByWebhookidSecretRotatePostAsync`, so store it right away. Each signed request carries `X-ElasticEmail-Timestamp`, `X-ElasticEmail-Webhook-Id` and `X-ElasticEmail-Signature: v1=<hex>`, where the signature is `hex(HMAC-SHA256(secret, "{timestamp}\n{METHOD}\n{path and query}\n{raw body}"))`. Verify it against the raw body before you parse the JSON, reject timestamps more than 5 minutes old, and compare in constant time. The [webhooks guide](https://github.com/ElasticEmail/elasticemail-examples/blob/main/docs/webhooks.md) and the [examples repository](https://github.com/ElasticEmail/elasticemail-examples) have ready-made handlers.

## More examples

More complete, runnable samples are in the **[Elastic Email examples repository](https://github.com/ElasticEmail/elasticemail-examples)**. It covers transactional email, SMTP, webhooks, inbound email, contacts and serverless platforms across 20+ languages and frameworks.

- 📁 [Examples in this repository](examples/README.md): one runnable file per API call
- 🟣 [.NET / C# examples](https://github.com/ElasticEmail/elasticemail-examples/tree/main/dotnet-elasticemail-examples)
- 📂 [All examples](https://github.com/ElasticEmail/elasticemail-examples)

<details>
<summary><strong>Snippets in this repository</strong></summary>

One runnable file per API call, with a step-by-step guide for each. See [examples/README.md](examples/README.md) for how to run them (`dotnet run sendTransactionalEmails.cs`, .NET 10 or later).

Function | Guide
------------ | -------------
[addCampaign](examples/functions/addCampaign.cs) | [readme](examples/functions/addCampaign.md)
[addContacts](examples/functions/addContacts.cs) | [readme](examples/functions/addContacts.md)
[addList](examples/functions/addList.cs) | [readme](examples/functions/addList.md)
[addTemplate](examples/functions/addTemplate.cs) | [readme](examples/functions/addTemplate.md)
[deleteCampaign](examples/functions/deleteCampaign.cs) | [readme](examples/functions/deleteCampaign.md)
[deleteContact](examples/functions/deleteContact.cs) | [readme](examples/functions/deleteContact.md)
[deleteContacts](examples/functions/deleteContacts.cs) | [readme](examples/functions/deleteContacts.md)
[deleteList](examples/functions/deleteList.cs) | [readme](examples/functions/deleteList.md)
[deleteTemplate](examples/functions/deleteTemplate.cs) | [readme](examples/functions/deleteTemplate.md)
[exportContacts](examples/functions/exportContacts.cs) | [readme](examples/functions/exportContacts.md)
[loadCampaign](examples/functions/loadCampaign.cs) | [readme](examples/functions/loadCampaign.md)
[loadCampaignsStats](examples/functions/loadCampaignsStats.cs) | [readme](examples/functions/loadCampaignsStats.md)
[loadChannelsStats](examples/functions/loadChannelsStats.cs) | [readme](examples/functions/loadChannelsStats.md)
[loadList](examples/functions/loadList.cs) | [readme](examples/functions/loadList.md)
[loadStatistics](examples/functions/loadStatistics.cs) | [readme](examples/functions/loadStatistics.md)
[loadTemplate](examples/functions/loadTemplate.cs) | [readme](examples/functions/loadTemplate.md)
[sendBulkEmails](examples/functions/sendBulkEmails.cs) | [readme](examples/functions/sendBulkEmails.md)
[sendTransactionalEmails](examples/functions/sendTransactionalEmails.cs) | [readme](examples/functions/sendTransactionalEmails.md)
[sendTransactionalEmailsWithAttachment](examples/functions/sendTransactionalEmailsWithAttachment.cs) | [readme](examples/functions/sendTransactionalEmailsWithAttachment.md)
[updateCampaign](examples/functions/updateCampaign.cs) | [readme](examples/functions/updateCampaign.md)
[uploadContacts](examples/functions/uploadContacts.cs) | [readme](examples/functions/uploadContacts.md)

</details>

## Authentication

| Scheme | Header | Used for |
| --- | --- | --- |
| `apikey` | `X-Auth-Token` | All API calls |

## Use with AI agents

Elastic Email hosts an MCP server at `https://mcp.elasticemail.com`. Connect Claude, Cursor, VS Code or another MCP client to it and sign in with your Elastic Email account, or send an API key in the `X-Auth-Token` header. The assistant can then send email, manage contacts, lists, segments and campaigns, and read campaign statistics for you. Setup for each client is in [elasticemail-mcp-server](https://github.com/ElasticEmail/elasticemail-mcp-server).

Things to ask an agent once it's connected:

- "How did my campaigns do this month? Rank them by click rate."
- "Add jane@example.com and tom@example.com to the Newsletter list."
- "Send a test of the Spring Sale template to me at me@example.com."
- "Pause the Black Friday campaign and tell me how many people it has reached so far."

## API limits

<!-- BEGIN GENERATED:api-limits -->
- Up to **20 concurrent connections** per account. Past the rate limit the API returns `429` with the code `rate_limited`: wait the `poll.after_seconds` it gives and retry
- A request with no response for about **50 seconds** fails with a gateway error (`5xx`)
- Up to **50 recipients** per `POST /emails/transactional` and **1000 contacts or suppressions** per upload (`413` above that). For more recipients, send one bulk `POST /emails`
<!-- END GENERATED:api-limits -->

## API reference

<!-- BEGIN GENERATED:api-reference -->
All URIs are relative to `https://api.elasticemail.com/v5`. The SDK covers **130 endpoints** across 16 API classes: `CampaignsApi`, `ContactsApi`, `DomainsApi`, `EmailsApi`, `EventsApi`, `FilesApi`, `InboundRoutesApi`, `ListsApi`, `SecurityApi`, `SegmentsApi`, `StatisticsApi`, `SubAccountsApi`, `SuppressionsApi`, `TemplatesApi`, `VerificationsApi` and `WebhooksApi`.

<details>
<summary><strong>Show all endpoints</strong></summary>


All URIs are relative to *https://api.elasticemail.com/v5*

Class | Method | HTTP request | Description
------------ | ------------- | ------------- | -------------
*CampaignsApi* | [**CampaignsAutomationByAutomationnameTriggerPost**](docs/CampaignsApi.md#campaignsautomationbyautomationnametriggerpost) | **POST** /campaigns/automation/{automationName}/trigger | Trigger Automation for Contact
*CampaignsApi* | [**CampaignsByCampaignnameDelete**](docs/CampaignsApi.md#campaignsbycampaignnamedelete) | **DELETE** /campaigns/{campaignName} | Delete Campaign
*CampaignsApi* | [**CampaignsByCampaignnameGet**](docs/CampaignsApi.md#campaignsbycampaignnameget) | **GET** /campaigns/{campaignName} | Load Campaign
*CampaignsApi* | [**CampaignsByCampaignnamePausePut**](docs/CampaignsApi.md#campaignsbycampaignnamepauseput) | **PUT** /campaigns/{campaignName}/pause | Pause Campaign
*CampaignsApi* | [**CampaignsByCampaignnamePut**](docs/CampaignsApi.md#campaignsbycampaignnameput) | **PUT** /campaigns/{campaignName} | Update Campaign
*CampaignsApi* | [**CampaignsGet**](docs/CampaignsApi.md#campaignsget) | **GET** /campaigns | List Campaigns
*CampaignsApi* | [**CampaignsPost**](docs/CampaignsApi.md#campaignspost) | **POST** /campaigns | Add Campaign
*ContactsApi* | [**ContactsByEmailDelete**](docs/ContactsApi.md#contactsbyemaildelete) | **DELETE** /contacts/{email} | Delete Contact
*ContactsApi* | [**ContactsByEmailGet**](docs/ContactsApi.md#contactsbyemailget) | **GET** /contacts/{email} | Get Contact
*ContactsApi* | [**ContactsByEmailHistoryGet**](docs/ContactsApi.md#contactsbyemailhistoryget) | **GET** /contacts/{email}/history | Load Contact History
*ContactsApi* | [**ContactsByEmailPatch**](docs/ContactsApi.md#contactsbyemailpatch) | **PATCH** /contacts/{email} | Update Contact
*ContactsApi* | [**ContactsDeleteBy-rulePost**](docs/ContactsApi.md#contactsdeleteby-rulepost) | **POST** /contacts/delete/by-rule | Delete Contacts by Rule
*ContactsApi* | [**ContactsDeletePost**](docs/ContactsApi.md#contactsdeletepost) | **POST** /contacts/delete | Delete Contacts
*ContactsApi* | [**ContactsExportAllPost**](docs/ContactsApi.md#contactsexportallpost) | **POST** /contacts/export/all | Export All Contacts
*ContactsApi* | [**ContactsExportBy-rulePost**](docs/ContactsApi.md#contactsexportby-rulepost) | **POST** /contacts/export/by-rule | Export Contacts by Rule
*ContactsApi* | [**ContactsExportByIdStatusGet**](docs/ContactsApi.md#contactsexportbyidstatusget) | **GET** /contacts/export/{id}/status | Get Contact Export Status
*ContactsApi* | [**ContactsExportPost**](docs/ContactsApi.md#contactsexportpost) | **POST** /contacts/export | Export Contacts
*ContactsApi* | [**ContactsGet**](docs/ContactsApi.md#contactsget) | **GET** /contacts | List Contacts
*ContactsApi* | [**ContactsImportFrom-urlPost**](docs/ContactsApi.md#contactsimportfrom-urlpost) | **POST** /contacts/import/from-url | Import Contacts from URL
*ContactsApi* | [**ContactsImportPost**](docs/ContactsApi.md#contactsimportpost) | **POST** /contacts/import | Import Contacts
*ContactsApi* | [**ContactsPost**](docs/ContactsApi.md#contactspost) | **POST** /contacts | Add Contacts
*DomainsApi* | [**DomainsByDomainDelete**](docs/DomainsApi.md#domainsbydomaindelete) | **DELETE** /domains/{domain} | Delete Domain
*DomainsApi* | [**DomainsByDomainDkimPost**](docs/DomainsApi.md#domainsbydomaindkimpost) | **POST** /domains/{domain}/dkim | Generate DKIM Keys
*DomainsApi* | [**DomainsByDomainGet**](docs/DomainsApi.md#domainsbydomainget) | **GET** /domains/{domain} | Load Domain
*DomainsApi* | [**DomainsByDomainPut**](docs/DomainsApi.md#domainsbydomainput) | **PUT** /domains/{domain} | Update Domain
*DomainsApi* | [**DomainsByDomainRestrictedGet**](docs/DomainsApi.md#domainsbydomainrestrictedget) | **GET** /domains/{domain}/restricted | Check Domain Restriction
*DomainsApi* | [**DomainsByDomainVerificationPut**](docs/DomainsApi.md#domainsbydomainverificationput) | **PUT** /domains/{domain}/verification | Verify Domain
*DomainsApi* | [**DomainsByEmailDefaultPatch**](docs/DomainsApi.md#domainsbyemaildefaultpatch) | **PATCH** /domains/{email}/default | Set Default Sender
*DomainsApi* | [**DomainsGet**](docs/DomainsApi.md#domainsget) | **GET** /domains | List Domains
*DomainsApi* | [**DomainsPost**](docs/DomainsApi.md#domainspost) | **POST** /domains | Add Domain
*EmailsApi* | [**EmailsByMessageidViewGet**](docs/EmailsApi.md#emailsbymessageidviewget) | **GET** /emails/{messageId}/view | View Email
*EmailsApi* | [**EmailsByTransactionidStatusGet**](docs/EmailsApi.md#emailsbytransactionidstatusget) | **GET** /emails/{transactionId}/status | Get Send Status
*EmailsApi* | [**EmailsMerge-filePost**](docs/EmailsApi.md#emailsmerge-filepost) | **POST** /emails/merge-file | Send Email To A CSV File
*EmailsApi* | [**EmailsPost**](docs/EmailsApi.md#emailspost) | **POST** /emails | Send Bulk Email
*EmailsApi* | [**EmailsTransactionalPost**](docs/EmailsApi.md#emailstransactionalpost) | **POST** /emails/transactional | Send Transactional Email
*EmailsApi* | [**EmailsTransactionalWith-attachmentsPost**](docs/EmailsApi.md#emailstransactionalwith-attachmentspost) | **POST** /emails/transactional/with-attachments | Send Transactional Email With Attachments
*EmailsApi* | [**EmailsWith-attachmentsPost**](docs/EmailsApi.md#emailswith-attachmentspost) | **POST** /emails/with-attachments | Send Bulk Email With Attachments
*EventsApi* | [**EventsByTransactionidGet**](docs/EventsApi.md#eventsbytransactionidget) | **GET** /events/{transactionId} | List Transaction Events
*EventsApi* | [**EventsChannelsByNameExportPost**](docs/EventsApi.md#eventschannelsbynameexportpost) | **POST** /events/channels/{name}/export | Export Channel Events
*EventsApi* | [**EventsChannelsByNameGet**](docs/EventsApi.md#eventschannelsbynameget) | **GET** /events/channels/{name} | List Channel Events
*EventsApi* | [**EventsChannelsExportByIdStatusGet**](docs/EventsApi.md#eventschannelsexportbyidstatusget) | **GET** /events/channels/export/{id}/status | Get Channel Event Export Status
*EventsApi* | [**EventsExportByIdStatusGet**](docs/EventsApi.md#eventsexportbyidstatusget) | **GET** /events/export/{id}/status | Get Event Export Status
*EventsApi* | [**EventsExportPost**](docs/EventsApi.md#eventsexportpost) | **POST** /events/export | Export Events
*EventsApi* | [**EventsGet**](docs/EventsApi.md#eventsget) | **GET** /events | List Events
*EventsApi* | [**EventsMessagesByMsgidGet**](docs/EventsApi.md#eventsmessagesbymsgidget) | **GET** /events/messages/{msgid} | Load Message Event History
*FilesApi* | [**FilesByNameDelete**](docs/FilesApi.md#filesbynamedelete) | **DELETE** /files/{name} | Delete File
*FilesApi* | [**FilesByNameGet**](docs/FilesApi.md#filesbynameget) | **GET** /files/{name} | Download File
*FilesApi* | [**FilesByNameInfoGet**](docs/FilesApi.md#filesbynameinfoget) | **GET** /files/{name}/info | Load File Details
*FilesApi* | [**FilesGet**](docs/FilesApi.md#filesget) | **GET** /files | List Files
*FilesApi* | [**FilesPost**](docs/FilesApi.md#filespost) | **POST** /files | Upload File
*InboundRoutesApi* | [**InboundroutesByRouteidDelete**](docs/InboundRoutesApi.md#inboundroutesbyrouteiddelete) | **DELETE** /inbound-routes/{routeId} | Delete Inbound Route
*InboundRoutesApi* | [**InboundroutesByRouteidGet**](docs/InboundRoutesApi.md#inboundroutesbyrouteidget) | **GET** /inbound-routes/{routeId} | Load Inbound Route
*InboundRoutesApi* | [**InboundroutesByRouteidPatch**](docs/InboundRoutesApi.md#inboundroutesbyrouteidpatch) | **PATCH** /inbound-routes/{routeId} | Update Inbound Route
*InboundRoutesApi* | [**InboundroutesGet**](docs/InboundRoutesApi.md#inboundroutesget) | **GET** /inbound-routes | List Inbound Routes
*InboundRoutesApi* | [**InboundroutesOrderPut**](docs/InboundRoutesApi.md#inboundroutesorderput) | **PUT** /inbound-routes/order | Change Inbound Route Order
*InboundRoutesApi* | [**InboundroutesPost**](docs/InboundRoutesApi.md#inboundroutespost) | **POST** /inbound-routes | Add Inbound Route
*ListsApi* | [**ListsByListnameContactsAllPost**](docs/ListsApi.md#listsbylistnamecontactsallpost) | **POST** /lists/{listName}/contacts/all | Add All Contacts to List
*ListsApi* | [**ListsByListnameContactsBy-rulePost**](docs/ListsApi.md#listsbylistnamecontactsby-rulepost) | **POST** /lists/{listName}/contacts/by-rule | Add Contacts to List by Rule
*ListsApi* | [**ListsByListnameContactsGet**](docs/ListsApi.md#listsbylistnamecontactsget) | **GET** /lists/{listName}/contacts | List Contacts in List
*ListsApi* | [**ListsByListnameContactsPost**](docs/ListsApi.md#listsbylistnamecontactspost) | **POST** /lists/{listName}/contacts | Add Contacts to List
*ListsApi* | [**ListsByListnameContactsRemoveAllPost**](docs/ListsApi.md#listsbylistnamecontactsremoveallpost) | **POST** /lists/{listName}/contacts/remove/all | Remove All Contacts from List
*ListsApi* | [**ListsByListnameContactsRemoveBy-rulePost**](docs/ListsApi.md#listsbylistnamecontactsremoveby-rulepost) | **POST** /lists/{listName}/contacts/remove/by-rule | Remove Contacts from List by Rule
*ListsApi* | [**ListsByListnameContactsRemovePost**](docs/ListsApi.md#listsbylistnamecontactsremovepost) | **POST** /lists/{listName}/contacts/remove | Remove Contacts from List
*ListsApi* | [**ListsByListnameDelete**](docs/ListsApi.md#listsbylistnamedelete) | **DELETE** /lists/{listName} | Delete List
*ListsApi* | [**ListsByListnameGet**](docs/ListsApi.md#listsbylistnameget) | **GET** /lists/{listName} | Get List
*ListsApi* | [**ListsByListnamePatch**](docs/ListsApi.md#listsbylistnamepatch) | **PATCH** /lists/{listName} | Update List
*ListsApi* | [**ListsGet**](docs/ListsApi.md#listsget) | **GET** /lists | List Lists
*ListsApi* | [**ListsPost**](docs/ListsApi.md#listspost) | **POST** /lists | Add List
*SecurityApi* | [**SecurityApikeysByNameDelete**](docs/SecurityApi.md#securityapikeysbynamedelete) | **DELETE** /security/apikeys/{name} | Delete API Key
*SecurityApi* | [**SecurityApikeysByNameGet**](docs/SecurityApi.md#securityapikeysbynameget) | **GET** /security/apikeys/{name} | Load API Key
*SecurityApi* | [**SecurityApikeysByNamePatch**](docs/SecurityApi.md#securityapikeysbynamepatch) | **PATCH** /security/apikeys/{name} | Update API Key
*SecurityApi* | [**SecurityApikeysGet**](docs/SecurityApi.md#securityapikeysget) | **GET** /security/apikeys | List API Keys
*SecurityApi* | [**SecurityApikeysPost**](docs/SecurityApi.md#securityapikeyspost) | **POST** /security/apikeys | Add API Key
*SecurityApi* | [**SecuritySmtpByNameDelete**](docs/SecurityApi.md#securitysmtpbynamedelete) | **DELETE** /security/smtp/{name} | Delete SMTP Credential
*SecurityApi* | [**SecuritySmtpByNameGet**](docs/SecurityApi.md#securitysmtpbynameget) | **GET** /security/smtp/{name} | Load SMTP Credential
*SecurityApi* | [**SecuritySmtpByNamePatch**](docs/SecurityApi.md#securitysmtpbynamepatch) | **PATCH** /security/smtp/{name} | Update SMTP Credential
*SecurityApi* | [**SecuritySmtpGet**](docs/SecurityApi.md#securitysmtpget) | **GET** /security/smtp | List SMTP Credentials
*SecurityApi* | [**SecuritySmtpPost**](docs/SecurityApi.md#securitysmtppost) | **POST** /security/smtp | Add SMTP Credential
*SegmentsApi* | [**SegmentsBySegmentnameDelete**](docs/SegmentsApi.md#segmentsbysegmentnamedelete) | **DELETE** /segments/{segmentName} | Delete Segment
*SegmentsApi* | [**SegmentsBySegmentnameGet**](docs/SegmentsApi.md#segmentsbysegmentnameget) | **GET** /segments/{segmentName} | Get Segment
*SegmentsApi* | [**SegmentsBySegmentnamePatch**](docs/SegmentsApi.md#segmentsbysegmentnamepatch) | **PATCH** /segments/{segmentName} | Update Segment
*SegmentsApi* | [**SegmentsGet**](docs/SegmentsApi.md#segmentsget) | **GET** /segments | List Segments
*SegmentsApi* | [**SegmentsPost**](docs/SegmentsApi.md#segmentspost) | **POST** /segments | Add Segment
*StatisticsApi* | [**StatisticsCampaignsByNameGet**](docs/StatisticsApi.md#statisticscampaignsbynameget) | **GET** /statistics/campaigns/{name} | Load Campaign Statistics
*StatisticsApi* | [**StatisticsCampaignsGet**](docs/StatisticsApi.md#statisticscampaignsget) | **GET** /statistics/campaigns | List Campaign Statistics
*StatisticsApi* | [**StatisticsChannelsByNameGet**](docs/StatisticsApi.md#statisticschannelsbynameget) | **GET** /statistics/channels/{name} | Load Channel Statistics
*StatisticsApi* | [**StatisticsChannelsGet**](docs/StatisticsApi.md#statisticschannelsget) | **GET** /statistics/channels | List Channel Statistics
*StatisticsApi* | [**StatisticsGet**](docs/StatisticsApi.md#statisticsget) | **GET** /statistics | Load Account Statistics
*SubAccountsApi* | [**SubaccountsByEmailCreditsPatch**](docs/SubAccountsApi.md#subaccountsbyemailcreditspatch) | **PATCH** /subaccounts/{email}/credits | Change Subaccount Credits
*SubAccountsApi* | [**SubaccountsByEmailDelete**](docs/SubAccountsApi.md#subaccountsbyemaildelete) | **DELETE** /subaccounts/{email} | Request Subaccount Deletion
*SubAccountsApi* | [**SubaccountsByEmailGet**](docs/SubAccountsApi.md#subaccountsbyemailget) | **GET** /subaccounts/{email} | Load Subaccount
*SubAccountsApi* | [**SubaccountsByEmailSettingsEmailPatch**](docs/SubAccountsApi.md#subaccountsbyemailsettingsemailpatch) | **PATCH** /subaccounts/{email}/settings/email | Update Subaccount Email Settings
*SubAccountsApi* | [**SubaccountsGet**](docs/SubAccountsApi.md#subaccountsget) | **GET** /subaccounts | List Subaccounts
*SubAccountsApi* | [**SubaccountsPost**](docs/SubAccountsApi.md#subaccountspost) | **POST** /subaccounts | Add Subaccount
*SuppressionsApi* | [**SuppressionsBouncesGet**](docs/SuppressionsApi.md#suppressionsbouncesget) | **GET** /suppressions/bounces | List Bounced Suppressions
*SuppressionsApi* | [**SuppressionsBouncesImportPost**](docs/SuppressionsApi.md#suppressionsbouncesimportpost) | **POST** /suppressions/bounces/import | Import Bounced Suppressions
*SuppressionsApi* | [**SuppressionsBouncesPost**](docs/SuppressionsApi.md#suppressionsbouncespost) | **POST** /suppressions/bounces | Add Bounced Suppressions
*SuppressionsApi* | [**SuppressionsByEmailDelete**](docs/SuppressionsApi.md#suppressionsbyemaildelete) | **DELETE** /suppressions/{email} | Delete Suppression
*SuppressionsApi* | [**SuppressionsByEmailGet**](docs/SuppressionsApi.md#suppressionsbyemailget) | **GET** /suppressions/{email} | Get Suppression
*SuppressionsApi* | [**SuppressionsComplaintsGet**](docs/SuppressionsApi.md#suppressionscomplaintsget) | **GET** /suppressions/complaints | List Complaint Suppressions
*SuppressionsApi* | [**SuppressionsComplaintsImportPost**](docs/SuppressionsApi.md#suppressionscomplaintsimportpost) | **POST** /suppressions/complaints/import | Import Complaint Suppressions
*SuppressionsApi* | [**SuppressionsComplaintsPost**](docs/SuppressionsApi.md#suppressionscomplaintspost) | **POST** /suppressions/complaints | Add Complaint Suppressions
*SuppressionsApi* | [**SuppressionsGet**](docs/SuppressionsApi.md#suppressionsget) | **GET** /suppressions | List Suppressions
*SuppressionsApi* | [**SuppressionsPost**](docs/SuppressionsApi.md#suppressionspost) | **POST** /suppressions | Add Suppressions
*SuppressionsApi* | [**SuppressionsUnsubscribesGet**](docs/SuppressionsApi.md#suppressionsunsubscribesget) | **GET** /suppressions/unsubscribes | List Unsubscribed Suppressions
*SuppressionsApi* | [**SuppressionsUnsubscribesImportPost**](docs/SuppressionsApi.md#suppressionsunsubscribesimportpost) | **POST** /suppressions/unsubscribes/import | Import Unsubscribed Suppressions
*SuppressionsApi* | [**SuppressionsUnsubscribesPost**](docs/SuppressionsApi.md#suppressionsunsubscribespost) | **POST** /suppressions/unsubscribes | Add Unsubscribed Suppressions
*TemplatesApi* | [**TemplatesByTemplatenameDelete**](docs/TemplatesApi.md#templatesbytemplatenamedelete) | **DELETE** /templates/{templateName} | Delete Template
*TemplatesApi* | [**TemplatesByTemplatenameGet**](docs/TemplatesApi.md#templatesbytemplatenameget) | **GET** /templates/{templateName} | Get Template
*TemplatesApi* | [**TemplatesByTemplatenamePut**](docs/TemplatesApi.md#templatesbytemplatenameput) | **PUT** /templates/{templateName} | Update Template
*TemplatesApi* | [**TemplatesCategoriesListGet**](docs/TemplatesApi.md#templatescategorieslistget) | **GET** /templates/categories/list | List Templates by Category
*TemplatesApi* | [**TemplatesGet**](docs/TemplatesApi.md#templatesget) | **GET** /templates | List Templates
*TemplatesApi* | [**TemplatesPost**](docs/TemplatesApi.md#templatespost) | **POST** /templates | Add Template
*VerificationsApi* | [**VerificationsByEmailDelete**](docs/VerificationsApi.md#verificationsbyemaildelete) | **DELETE** /verifications/{email} | Delete Email Verification
*VerificationsApi* | [**VerificationsByEmailGet**](docs/VerificationsApi.md#verificationsbyemailget) | **GET** /verifications/{email} | Get Email Verification
*VerificationsApi* | [**VerificationsByEmailPost**](docs/VerificationsApi.md#verificationsbyemailpost) | **POST** /verifications/{email} | Verify Email
*VerificationsApi* | [**VerificationsFilesByIdDelete**](docs/VerificationsApi.md#verificationsfilesbyiddelete) | **DELETE** /verifications/files/{id} | Delete Verification File
*VerificationsApi* | [**VerificationsFilesByIdDownloadGet**](docs/VerificationsApi.md#verificationsfilesbyiddownloadget) | **GET** /verifications/files/{id}/download | Get Verification File Download
*VerificationsApi* | [**VerificationsFilesByIdGet**](docs/VerificationsApi.md#verificationsfilesbyidget) | **GET** /verifications/files/{id} | Get Verification File
*VerificationsApi* | [**VerificationsFilesByIdResultsGet**](docs/VerificationsApi.md#verificationsfilesbyidresultsget) | **GET** /verifications/files/{id}/results | List Verification File Results
*VerificationsApi* | [**VerificationsFilesByIdStartPost**](docs/VerificationsApi.md#verificationsfilesbyidstartpost) | **POST** /verifications/files/{id}/start | Start Verification File
*VerificationsApi* | [**VerificationsFilesGet**](docs/VerificationsApi.md#verificationsfilesget) | **GET** /verifications/files | List Verification Files
*VerificationsApi* | [**VerificationsFilesPost**](docs/VerificationsApi.md#verificationsfilespost) | **POST** /verifications/files | Upload Verification File
*VerificationsApi* | [**VerificationsGet**](docs/VerificationsApi.md#verificationsget) | **GET** /verifications | List Email Verifications
*WebhooksApi* | [**WebhooksByWebhookidDelete**](docs/WebhooksApi.md#webhooksbywebhookiddelete) | **DELETE** /webhooks/{webhookId} | Delete Webhook
*WebhooksApi* | [**WebhooksByWebhookidGet**](docs/WebhooksApi.md#webhooksbywebhookidget) | **GET** /webhooks/{webhookId} | Load Webhook
*WebhooksApi* | [**WebhooksByWebhookidPatch**](docs/WebhooksApi.md#webhooksbywebhookidpatch) | **PATCH** /webhooks/{webhookId} | Update Webhook
*WebhooksApi* | [**WebhooksByWebhookidSecretRotatePost**](docs/WebhooksApi.md#webhooksbywebhookidsecretrotatepost) | **POST** /webhooks/{webhookId}/secret/rotate | Rotate Webhook Signing Secret
*WebhooksApi* | [**WebhooksGet**](docs/WebhooksApi.md#webhooksget) | **GET** /webhooks | List Webhooks
*WebhooksApi* | [**WebhooksPost**](docs/WebhooksApi.md#webhookspost) | **POST** /webhooks | Add Webhook


</details>
<!-- END GENERATED:api-reference -->

## Models

<!-- BEGIN GENERATED:models -->
<details>
<summary><strong>Show all 221 models</strong></summary>

 - [Model.AccessLevel](docs/AccessLevel.md)
 - [Model.Api5Actor](docs/Api5Actor.md)
 - [Model.Api5AgentNote](docs/Api5AgentNote.md)
 - [Model.Api5Blocker](docs/Api5Blocker.md)
 - [Model.Api5DnsRecord](docs/Api5DnsRecord.md)
 - [Model.Api5Envelope](docs/Api5Envelope.md)
 - [Model.Api5Meta](docs/Api5Meta.md)
 - [Model.Api5NextStep](docs/Api5NextStep.md)
 - [Model.Api5Operation](docs/Api5Operation.md)
 - [Model.Api5Page](docs/Api5Page.md)
 - [Model.Api5Poll](docs/Api5Poll.md)
 - [Model.Api5Problem](docs/Api5Problem.md)
 - [Model.Api5RequestBody](docs/Api5RequestBody.md)
 - [Model.Api5RequestPart](docs/Api5RequestPart.md)
 - [Model.Api5State](docs/Api5State.md)
 - [Model.ApiKeyChanges](docs/ApiKeyChanges.md)
 - [Model.ApiKeyDetails](docs/ApiKeyDetails.md)
 - [Model.ApiKeyDetailsApi5Envelope](docs/ApiKeyDetailsApi5Envelope.md)
 - [Model.ApiKeyDetailsListApi5Envelope](docs/ApiKeyDetailsListApi5Envelope.md)
 - [Model.ApiKeyPreset](docs/ApiKeyPreset.md)
 - [Model.ApiKeyToAdd](docs/ApiKeyToAdd.md)
 - [Model.BulkEmail](docs/BulkEmail.md)
 - [Model.BulkEmailRecipient](docs/BulkEmailRecipient.md)
 - [Model.CampaignContent](docs/CampaignContent.md)
 - [Model.CampaignDeliveryOptimization](docs/CampaignDeliveryOptimization.md)
 - [Model.CampaignDetails](docs/CampaignDetails.md)
 - [Model.CampaignDetailsApi5Envelope](docs/CampaignDetailsApi5Envelope.md)
 - [Model.CampaignDetailsListApi5Envelope](docs/CampaignDetailsListApi5Envelope.md)
 - [Model.CampaignOptions](docs/CampaignOptions.md)
 - [Model.CampaignRecipients](docs/CampaignRecipients.md)
 - [Model.CampaignSplitOptimization](docs/CampaignSplitOptimization.md)
 - [Model.CampaignSplitOptions](docs/CampaignSplitOptions.md)
 - [Model.CampaignStatus](docs/CampaignStatus.md)
 - [Model.CampaignToSave](docs/CampaignToSave.md)
 - [Model.CampaignUtm](docs/CampaignUtm.md)
 - [Model.ChannelStatisticsSummary](docs/ChannelStatisticsSummary.md)
 - [Model.ChannelStatisticsSummaryApi5Envelope](docs/ChannelStatisticsSummaryApi5Envelope.md)
 - [Model.ChannelStatisticsSummaryListApi5Envelope](docs/ChannelStatisticsSummaryListApi5Envelope.md)
 - [Model.ConsentTracking](docs/ConsentTracking.md)
 - [Model.ContactActivity](docs/ContactActivity.md)
 - [Model.ContactAddOutcome](docs/ContactAddOutcome.md)
 - [Model.ContactAddition](docs/ContactAddition.md)
 - [Model.ContactAdditions](docs/ContactAdditions.md)
 - [Model.ContactAdditionsApi5Envelope](docs/ContactAdditionsApi5Envelope.md)
 - [Model.ContactChanges](docs/ContactChanges.md)
 - [Model.ContactConsent](docs/ContactConsent.md)
 - [Model.ContactCustomField](docs/ContactCustomField.md)
 - [Model.ContactDeleteOutcome](docs/ContactDeleteOutcome.md)
 - [Model.ContactDeletion](docs/ContactDeletion.md)
 - [Model.ContactDeletions](docs/ContactDeletions.md)
 - [Model.ContactDeletionsApi5Envelope](docs/ContactDeletionsApi5Envelope.md)
 - [Model.ContactDetails](docs/ContactDetails.md)
 - [Model.ContactDetailsApi5Envelope](docs/ContactDetailsApi5Envelope.md)
 - [Model.ContactDetailsListApi5Envelope](docs/ContactDetailsListApi5Envelope.md)
 - [Model.ContactExport](docs/ContactExport.md)
 - [Model.ContactExportApi5Envelope](docs/ContactExportApi5Envelope.md)
 - [Model.ContactExportCompressionFormat](docs/ContactExportCompressionFormat.md)
 - [Model.ContactExportFileFormat](docs/ContactExportFileFormat.md)
 - [Model.ContactExportStatus](docs/ContactExportStatus.md)
 - [Model.ContactExportStatusApi5Envelope](docs/ContactExportStatusApi5Envelope.md)
 - [Model.ContactHistoryEvent](docs/ContactHistoryEvent.md)
 - [Model.ContactHistoryEventListApi5Envelope](docs/ContactHistoryEventListApi5Envelope.md)
 - [Model.ContactHistoryEventType](docs/ContactHistoryEventType.md)
 - [Model.ContactImport](docs/ContactImport.md)
 - [Model.ContactImportApi5Envelope](docs/ContactImportApi5Envelope.md)
 - [Model.ContactImportFromUrl](docs/ContactImportFromUrl.md)
 - [Model.ContactSelectionByEmails](docs/ContactSelectionByEmails.md)
 - [Model.ContactSelectionByRule](docs/ContactSelectionByRule.md)
 - [Model.ContactSource](docs/ContactSource.md)
 - [Model.ContactStatus](docs/ContactStatus.md)
 - [Model.ContactToAdd](docs/ContactToAdd.md)
 - [Model.ContactsDeleted](docs/ContactsDeleted.md)
 - [Model.ContactsDeletedApi5Envelope](docs/ContactsDeletedApi5Envelope.md)
 - [Model.ContactsToAdd](docs/ContactsToAdd.md)
 - [Model.CreditChange](docs/CreditChange.md)
 - [Model.DomainBounces](docs/DomainBounces.md)
 - [Model.DomainCertificate](docs/DomainCertificate.md)
 - [Model.DomainCertificateStatus](docs/DomainCertificateStatus.md)
 - [Model.DomainDetails](docs/DomainDetails.md)
 - [Model.DomainDetailsApi5Envelope](docs/DomainDetailsApi5Envelope.md)
 - [Model.DomainDetailsListApi5Envelope](docs/DomainDetailsListApi5Envelope.md)
 - [Model.DomainDkimRecord](docs/DomainDkimRecord.md)
 - [Model.DomainDkimRecordApi5Envelope](docs/DomainDkimRecordApi5Envelope.md)
 - [Model.DomainDnsChecks](docs/DomainDnsChecks.md)
 - [Model.DomainRestriction](docs/DomainRestriction.md)
 - [Model.DomainRestrictionApi5Envelope](docs/DomainRestrictionApi5Envelope.md)
 - [Model.DomainToAdd](docs/DomainToAdd.md)
 - [Model.DomainToUpdate](docs/DomainToUpdate.md)
 - [Model.DomainTracking](docs/DomainTracking.md)
 - [Model.DomainTrackingStatus](docs/DomainTrackingStatus.md)
 - [Model.DomainTrackingType](docs/DomainTrackingType.md)
 - [Model.EmailBodyPart](docs/EmailBodyPart.md)
 - [Model.EmailBodyType](docs/EmailBodyType.md)
 - [Model.EmailContent](docs/EmailContent.md)
 - [Model.EmailEncoding](docs/EmailEncoding.md)
 - [Model.EmailFailureReason](docs/EmailFailureReason.md)
 - [Model.EmailHeader](docs/EmailHeader.md)
 - [Model.EmailMergeField](docs/EmailMergeField.md)
 - [Model.EmailMessage](docs/EmailMessage.md)
 - [Model.EmailMessageApi5Envelope](docs/EmailMessageApi5Envelope.md)
 - [Model.EmailMessageAttachment](docs/EmailMessageAttachment.md)
 - [Model.EmailMessageStatus](docs/EmailMessageStatus.md)
 - [Model.EmailOptions](docs/EmailOptions.md)
 - [Model.EmailPredictedVerificationStatus](docs/EmailPredictedVerificationStatus.md)
 - [Model.EmailRecipientFailure](docs/EmailRecipientFailure.md)
 - [Model.EmailSendResult](docs/EmailSendResult.md)
 - [Model.EmailSendResultApi5Envelope](docs/EmailSendResultApi5Envelope.md)
 - [Model.EmailSettings](docs/EmailSettings.md)
 - [Model.EmailSettingsChanges](docs/EmailSettingsChanges.md)
 - [Model.EmailTransactionProgress](docs/EmailTransactionProgress.md)
 - [Model.EmailTransactionRecipients](docs/EmailTransactionRecipients.md)
 - [Model.EmailTransactionStatus](docs/EmailTransactionStatus.md)
 - [Model.EmailTransactionStatusApi5Envelope](docs/EmailTransactionStatusApi5Envelope.md)
 - [Model.EmailUtm](docs/EmailUtm.md)
 - [Model.EmailVerification](docs/EmailVerification.md)
 - [Model.EmailVerificationApi5Envelope](docs/EmailVerificationApi5Envelope.md)
 - [Model.EmailVerificationListApi5Envelope](docs/EmailVerificationListApi5Envelope.md)
 - [Model.EmailVerificationStatus](docs/EmailVerificationStatus.md)
 - [Model.EmailsToSuppress](docs/EmailsToSuppress.md)
 - [Model.EventDetails](docs/EventDetails.md)
 - [Model.EventDetailsListApi5Envelope](docs/EventDetailsListApi5Envelope.md)
 - [Model.EventExport](docs/EventExport.md)
 - [Model.EventExportApi5Envelope](docs/EventExportApi5Envelope.md)
 - [Model.EventExportCompressionFormat](docs/EventExportCompressionFormat.md)
 - [Model.EventExportFileFormat](docs/EventExportFileFormat.md)
 - [Model.EventExportStatus](docs/EventExportStatus.md)
 - [Model.EventExportStatusApi5Envelope](docs/EventExportStatusApi5Envelope.md)
 - [Model.EventHorizon](docs/EventHorizon.md)
 - [Model.EventMessageCategory](docs/EventMessageCategory.md)
 - [Model.EventOrderBy](docs/EventOrderBy.md)
 - [Model.EventType](docs/EventType.md)
 - [Model.InboundAction](docs/InboundAction.md)
 - [Model.InboundFilterType](docs/InboundFilterType.md)
 - [Model.InboundRouteChanges](docs/InboundRouteChanges.md)
 - [Model.InboundRouteDetails](docs/InboundRouteDetails.md)
 - [Model.InboundRouteDetailsApi5Envelope](docs/InboundRouteDetailsApi5Envelope.md)
 - [Model.InboundRouteDetailsListApi5Envelope](docs/InboundRouteDetailsListApi5Envelope.md)
 - [Model.InboundRouteOrder](docs/InboundRouteOrder.md)
 - [Model.InboundRouteToAdd](docs/InboundRouteToAdd.md)
 - [Model.ListChanges](docs/ListChanges.md)
 - [Model.ListContactChange](docs/ListContactChange.md)
 - [Model.ListContactChanges](docs/ListContactChanges.md)
 - [Model.ListContactChangesApi5Envelope](docs/ListContactChangesApi5Envelope.md)
 - [Model.ListContactEmails](docs/ListContactEmails.md)
 - [Model.ListContactOutcome](docs/ListContactOutcome.md)
 - [Model.ListContactRule](docs/ListContactRule.md)
 - [Model.ListDetails](docs/ListDetails.md)
 - [Model.ListDetailsApi5Envelope](docs/ListDetailsApi5Envelope.md)
 - [Model.ListDetailsListApi5Envelope](docs/ListDetailsListApi5Envelope.md)
 - [Model.ListToAdd](docs/ListToAdd.md)
 - [Model.ListedTemplateScope](docs/ListedTemplateScope.md)
 - [Model.MergeFileEmail](docs/MergeFileEmail.md)
 - [Model.MessageEvent](docs/MessageEvent.md)
 - [Model.MessageEventHistory](docs/MessageEventHistory.md)
 - [Model.MessageEventHistoryApi5Envelope](docs/MessageEventHistoryApi5Envelope.md)
 - [Model.NewApiKey](docs/NewApiKey.md)
 - [Model.NewApiKeyApi5Envelope](docs/NewApiKeyApi5Envelope.md)
 - [Model.NewSmtpCredential](docs/NewSmtpCredential.md)
 - [Model.NewSmtpCredentialApi5Envelope](docs/NewSmtpCredentialApi5Envelope.md)
 - [Model.SegmentChanges](docs/SegmentChanges.md)
 - [Model.SegmentDetails](docs/SegmentDetails.md)
 - [Model.SegmentDetailsApi5Envelope](docs/SegmentDetailsApi5Envelope.md)
 - [Model.SegmentDetailsListApi5Envelope](docs/SegmentDetailsListApi5Envelope.md)
 - [Model.SegmentToAdd](docs/SegmentToAdd.md)
 - [Model.SmtpCredentialChanges](docs/SmtpCredentialChanges.md)
 - [Model.SmtpCredentialDetails](docs/SmtpCredentialDetails.md)
 - [Model.SmtpCredentialDetailsApi5Envelope](docs/SmtpCredentialDetailsApi5Envelope.md)
 - [Model.SmtpCredentialDetailsListApi5Envelope](docs/SmtpCredentialDetailsListApi5Envelope.md)
 - [Model.SmtpCredentialToAdd](docs/SmtpCredentialToAdd.md)
 - [Model.StatisticsSummary](docs/StatisticsSummary.md)
 - [Model.StatisticsSummaryApi5Envelope](docs/StatisticsSummaryApi5Envelope.md)
 - [Model.StoredFile](docs/StoredFile.md)
 - [Model.StoredFileApi5Envelope](docs/StoredFileApi5Envelope.md)
 - [Model.StoredFileListApi5Envelope](docs/StoredFileListApi5Envelope.md)
 - [Model.SubaccountCreated](docs/SubaccountCreated.md)
 - [Model.SubaccountCreatedApi5Envelope](docs/SubaccountCreatedApi5Envelope.md)
 - [Model.SubaccountDetails](docs/SubaccountDetails.md)
 - [Model.SubaccountDetailsApi5Envelope](docs/SubaccountDetailsApi5Envelope.md)
 - [Model.SubaccountDetailsListApi5Envelope](docs/SubaccountDetailsListApi5Envelope.md)
 - [Model.SubaccountStatus](docs/SubaccountStatus.md)
 - [Model.SubaccountToAdd](docs/SubaccountToAdd.md)
 - [Model.Suppression](docs/Suppression.md)
 - [Model.SuppressionApi5Envelope](docs/SuppressionApi5Envelope.md)
 - [Model.SuppressionImport](docs/SuppressionImport.md)
 - [Model.SuppressionImportApi5Envelope](docs/SuppressionImportApi5Envelope.md)
 - [Model.SuppressionListApi5Envelope](docs/SuppressionListApi5Envelope.md)
 - [Model.SuppressionType](docs/SuppressionType.md)
 - [Model.SuppressionsAdded](docs/SuppressionsAdded.md)
 - [Model.SuppressionsAddedApi5Envelope](docs/SuppressionsAddedApi5Envelope.md)
 - [Model.SuppressionsToAdd](docs/SuppressionsToAdd.md)
 - [Model.TemplateBodyPart](docs/TemplateBodyPart.md)
 - [Model.TemplateBodyType](docs/TemplateBodyType.md)
 - [Model.TemplateCategoryItem](docs/TemplateCategoryItem.md)
 - [Model.TemplateCategoryItemListApi5Envelope](docs/TemplateCategoryItemListApi5Envelope.md)
 - [Model.TemplateDetails](docs/TemplateDetails.md)
 - [Model.TemplateDetailsApi5Envelope](docs/TemplateDetailsApi5Envelope.md)
 - [Model.TemplateDetailsListApi5Envelope](docs/TemplateDetailsListApi5Envelope.md)
 - [Model.TemplateListCategory](docs/TemplateListCategory.md)
 - [Model.TemplateScope](docs/TemplateScope.md)
 - [Model.TemplateToSave](docs/TemplateToSave.md)
 - [Model.TemplateType](docs/TemplateType.md)
 - [Model.TransactionalEmail](docs/TransactionalEmail.md)
 - [Model.TransactionalEmailRecipients](docs/TransactionalEmailRecipients.md)
 - [Model.VerificationFile](docs/VerificationFile.md)
 - [Model.VerificationFileApi5Envelope](docs/VerificationFileApi5Envelope.md)
 - [Model.VerificationFileDownload](docs/VerificationFileDownload.md)
 - [Model.VerificationFileDownloadApi5Envelope](docs/VerificationFileDownloadApi5Envelope.md)
 - [Model.VerificationFileListApi5Envelope](docs/VerificationFileListApi5Envelope.md)
 - [Model.VerificationFileStart](docs/VerificationFileStart.md)
 - [Model.VerificationFileStartApi5Envelope](docs/VerificationFileStartApi5Envelope.md)
 - [Model.VerificationFileState](docs/VerificationFileState.md)
 - [Model.VerificationFileUpload](docs/VerificationFileUpload.md)
 - [Model.WebhookChanges](docs/WebhookChanges.md)
 - [Model.WebhookDelivery](docs/WebhookDelivery.md)
 - [Model.WebhookDetails](docs/WebhookDetails.md)
 - [Model.WebhookDetailsApi5Envelope](docs/WebhookDetailsApi5Envelope.md)
 - [Model.WebhookDetailsListApi5Envelope](docs/WebhookDetailsListApi5Envelope.md)
 - [Model.WebhookEventChanges](docs/WebhookEventChanges.md)
 - [Model.WebhookEvents](docs/WebhookEvents.md)
 - [Model.WebhookEventsToAdd](docs/WebhookEventsToAdd.md)
 - [Model.WebhookToAdd](docs/WebhookToAdd.md)


</details>
<!-- END GENERATED:models -->

## Known issues

- RestSharp on .NET Core creates a new socket for each API call, which can exhaust sockets under heavy load. Reuse API client instances where you can. See [RestSharp#1406](https://github.com/restsharp/RestSharp/issues/1406).

## Versioning

<!-- BEGIN GENERATED:versioning -->
The SDK follows the Elastic Email API v5. Package versions and release notes are listed on [NuGet](https://www.nuget.org/packages/ElasticEmail#versions-body-tab) and in [GitHub Releases](https://github.com/ElasticEmail/elasticemail-csharp/releases).

<details>
<summary>Build details</summary>

- API version: 5.0.0
- SDK version: 5.0.0
- Generator version: 7.27.0
- Build package: `org.openapitools.codegen.languages.CSharpClientCodegen`

</details>
<!-- END GENERATED:versioning -->

## Contributing

<!-- BEGIN GENERATED:contributing -->
Contributions are welcome! Most of this SDK is generated from the Elastic Email OpenAPI specification, so please read [CONTRIBUTING.md](CONTRIBUTING.md) before opening a pull request.

- 🐛 [Report a bug](https://github.com/ElasticEmail/elasticemail-csharp/issues/new?template=bug_report.md)
- 💡 [Request a feature](https://github.com/ElasticEmail/elasticemail-csharp/issues/new?template=feature_request.md)
- 🔒 [Report a security issue](SECURITY.md)

This project follows the [Contributor Covenant Code of Conduct](CODE_OF_CONDUCT.md).
<!-- END GENERATED:contributing -->

## Support

<!-- BEGIN GENERATED:support -->
> [!IMPORTANT]
> The fastest way to get help is the **chat widget on [elasticemail.com](https://elasticemail.com)**. Our support team can help with your account, sending, deliverability and API questions.

- 💬 [Chat with support on elasticemail.com](https://elasticemail.com) (preferred)
- 📚 [API documentation](https://docs.elasticemail.com/docs/api-reference/v5)
- 🧪 [Examples repository](https://github.com/ElasticEmail/elasticemail-examples)
- 🐛 [GitHub issues](https://github.com/ElasticEmail/elasticemail-csharp/issues), for bugs in this SDK only
<!-- END GENERATED:support -->

## License

<!-- BEGIN GENERATED:license -->
Released under the [MIT License](LICENSE). Copyright © 2021–2026 Elastic Email.
<!-- END GENERATED:license -->
