<!-- This file is generated from README.md by public-sdk-pipelines scripts/readme_blocks.py. Edit README.md instead. -->

<div align="center">

<img src="https://raw.githubusercontent.com/ElasticEmail/elasticemail-csharp/master/src/ElasticEmail/ee-logo.png" alt="Elastic Email" width="96" />

# Elastic Email C# SDK

The official C# / .NET client library for the [Elastic Email](https://elasticemail.com) REST API v5.

[![NuGet](https://img.shields.io/nuget/v/ElasticEmail?logo=nuget&label=NuGet&color=004880)](https://www.nuget.org/packages/ElasticEmail)
[![NuGet downloads](https://img.shields.io/nuget/dt/ElasticEmail?logo=nuget&label=downloads&color=004880)](https://www.nuget.org/packages/ElasticEmail)
[![.NET Standard](https://img.shields.io/badge/.NET%20Standard-2.0-512BD4?logo=dotnet)](https://learn.microsoft.com/dotnet/standard/net-standard)
[![API](https://img.shields.io/badge/API-v5-0A7BBB)](https://docs.elasticemail.com/docs/api-reference/v5)
[![OpenAPI Generator](https://img.shields.io/badge/generated%20by-OpenAPI%20Generator-6BA539?logo=openapiinitiative&logoColor=white)](https://openapi-generator.tech)
[![MCP](https://img.shields.io/badge/MCP-compatible-5A45FF)](#use-with-ai-agents)
[![License: MIT](https://img.shields.io/github/license/ElasticEmail/elasticemail-csharp?color=yellow)](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/LICENSE)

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

<p align="center">
  <img src="https://raw.githubusercontent.com/ElasticEmail/elasticemail-csharp/master/.github/quickstart.gif" alt="Sending a transactional email and loading delivery statistics with the Elastic Email C# SDK" width="820" />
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
  <img src="https://raw.githubusercontent.com/ElasticEmail/elasticemail-csharp/master/.github/how-it-works.svg" alt="Your app calls the Elastic Email REST API through this SDK, AI agents use the hosted MCP server, and Elastic Email posts message events to your webhook endpoint" width="900" />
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

```xml
<PackageReference Include="ElasticEmail" Version="5.0.0" />
```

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

- 📁 [Examples in this repository](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/README.md): one runnable file per API call
- 🟣 [.NET / C# examples](https://github.com/ElasticEmail/elasticemail-examples/tree/main/dotnet-elasticemail-examples)
- 📂 [All examples](https://github.com/ElasticEmail/elasticemail-examples)

<details>
<summary><strong>Snippets in this repository</strong></summary>

One runnable file per API call, with a step-by-step guide for each. See [examples/README.md](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/README.md) for how to run them (`dotnet run sendTransactionalEmails.cs`, .NET 10 or later).

Function | Guide
------------ | -------------
[addCampaign](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/addCampaign.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/addCampaign.md)
[addContacts](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/addContacts.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/addContacts.md)
[addList](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/addList.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/addList.md)
[addTemplate](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/addTemplate.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/addTemplate.md)
[deleteCampaign](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/deleteCampaign.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/deleteCampaign.md)
[deleteContact](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/deleteContact.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/deleteContact.md)
[deleteContacts](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/deleteContacts.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/deleteContacts.md)
[deleteList](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/deleteList.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/deleteList.md)
[deleteTemplate](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/deleteTemplate.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/deleteTemplate.md)
[exportContacts](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/exportContacts.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/exportContacts.md)
[loadCampaign](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/loadCampaign.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/loadCampaign.md)
[loadCampaignsStats](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/loadCampaignsStats.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/loadCampaignsStats.md)
[loadChannelsStats](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/loadChannelsStats.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/loadChannelsStats.md)
[loadList](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/loadList.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/loadList.md)
[loadStatistics](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/loadStatistics.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/loadStatistics.md)
[loadTemplate](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/loadTemplate.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/loadTemplate.md)
[sendBulkEmails](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/sendBulkEmails.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/sendBulkEmails.md)
[sendTransactionalEmails](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/sendTransactionalEmails.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/sendTransactionalEmails.md)
[sendTransactionalEmailsWithAttachment](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/sendTransactionalEmailsWithAttachment.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/sendTransactionalEmailsWithAttachment.md)
[updateCampaign](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/updateCampaign.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/updateCampaign.md)
[uploadContacts](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/uploadContacts.cs) | [readme](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/examples/functions/uploadContacts.md)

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

- Up to **20 concurrent connections** per account. Past the rate limit the API returns `429` with the code `rate_limited`: wait the `poll.after_seconds` it gives and retry
- A request with no response for about **50 seconds** fails with a gateway error (`5xx`)
- Up to **50 recipients** per `POST /emails/transactional` and **1000 contacts or suppressions** per upload (`413` above that). For more recipients, send one bulk `POST /emails`

## API reference

All URIs are relative to `https://api.elasticemail.com/v5`. The SDK covers **130 endpoints** across 16 API classes: `CampaignsApi`, `ContactsApi`, `DomainsApi`, `EmailsApi`, `EventsApi`, `FilesApi`, `InboundRoutesApi`, `ListsApi`, `SecurityApi`, `SegmentsApi`, `StatisticsApi`, `SubAccountsApi`, `SuppressionsApi`, `TemplatesApi`, `VerificationsApi` and `WebhooksApi`.

<details>
<summary><strong>Show all endpoints</strong></summary>


All URIs are relative to *https://api.elasticemail.com/v5*

Class | Method | HTTP request | Description
------------ | ------------- | ------------- | -------------
*CampaignsApi* | [**CampaignsAutomationByAutomationnameTriggerPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignsApi.md#campaignsautomationbyautomationnametriggerpost) | **POST** /campaigns/automation/{automationName}/trigger | Trigger Automation for Contact
*CampaignsApi* | [**CampaignsByCampaignnameDelete**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignsApi.md#campaignsbycampaignnamedelete) | **DELETE** /campaigns/{campaignName} | Delete Campaign
*CampaignsApi* | [**CampaignsByCampaignnameGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignsApi.md#campaignsbycampaignnameget) | **GET** /campaigns/{campaignName} | Load Campaign
*CampaignsApi* | [**CampaignsByCampaignnamePausePut**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignsApi.md#campaignsbycampaignnamepauseput) | **PUT** /campaigns/{campaignName}/pause | Pause Campaign
*CampaignsApi* | [**CampaignsByCampaignnamePut**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignsApi.md#campaignsbycampaignnameput) | **PUT** /campaigns/{campaignName} | Update Campaign
*CampaignsApi* | [**CampaignsGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignsApi.md#campaignsget) | **GET** /campaigns | List Campaigns
*CampaignsApi* | [**CampaignsPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignsApi.md#campaignspost) | **POST** /campaigns | Add Campaign
*ContactsApi* | [**ContactsByEmailDelete**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsApi.md#contactsbyemaildelete) | **DELETE** /contacts/{email} | Delete Contact
*ContactsApi* | [**ContactsByEmailGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsApi.md#contactsbyemailget) | **GET** /contacts/{email} | Get Contact
*ContactsApi* | [**ContactsByEmailHistoryGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsApi.md#contactsbyemailhistoryget) | **GET** /contacts/{email}/history | Load Contact History
*ContactsApi* | [**ContactsByEmailPatch**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsApi.md#contactsbyemailpatch) | **PATCH** /contacts/{email} | Update Contact
*ContactsApi* | [**ContactsDeleteBy-rulePost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsApi.md#contactsdeleteby-rulepost) | **POST** /contacts/delete/by-rule | Delete Contacts by Rule
*ContactsApi* | [**ContactsDeletePost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsApi.md#contactsdeletepost) | **POST** /contacts/delete | Delete Contacts
*ContactsApi* | [**ContactsExportAllPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsApi.md#contactsexportallpost) | **POST** /contacts/export/all | Export All Contacts
*ContactsApi* | [**ContactsExportBy-rulePost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsApi.md#contactsexportby-rulepost) | **POST** /contacts/export/by-rule | Export Contacts by Rule
*ContactsApi* | [**ContactsExportByIdStatusGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsApi.md#contactsexportbyidstatusget) | **GET** /contacts/export/{id}/status | Get Contact Export Status
*ContactsApi* | [**ContactsExportPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsApi.md#contactsexportpost) | **POST** /contacts/export | Export Contacts
*ContactsApi* | [**ContactsGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsApi.md#contactsget) | **GET** /contacts | List Contacts
*ContactsApi* | [**ContactsImportFrom-urlPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsApi.md#contactsimportfrom-urlpost) | **POST** /contacts/import/from-url | Import Contacts from URL
*ContactsApi* | [**ContactsImportPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsApi.md#contactsimportpost) | **POST** /contacts/import | Import Contacts
*ContactsApi* | [**ContactsPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsApi.md#contactspost) | **POST** /contacts | Add Contacts
*DomainsApi* | [**DomainsByDomainDelete**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainsApi.md#domainsbydomaindelete) | **DELETE** /domains/{domain} | Delete Domain
*DomainsApi* | [**DomainsByDomainDkimPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainsApi.md#domainsbydomaindkimpost) | **POST** /domains/{domain}/dkim | Generate DKIM Keys
*DomainsApi* | [**DomainsByDomainGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainsApi.md#domainsbydomainget) | **GET** /domains/{domain} | Load Domain
*DomainsApi* | [**DomainsByDomainPut**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainsApi.md#domainsbydomainput) | **PUT** /domains/{domain} | Update Domain
*DomainsApi* | [**DomainsByDomainRestrictedGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainsApi.md#domainsbydomainrestrictedget) | **GET** /domains/{domain}/restricted | Check Domain Restriction
*DomainsApi* | [**DomainsByDomainVerificationPut**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainsApi.md#domainsbydomainverificationput) | **PUT** /domains/{domain}/verification | Verify Domain
*DomainsApi* | [**DomainsByEmailDefaultPatch**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainsApi.md#domainsbyemaildefaultpatch) | **PATCH** /domains/{email}/default | Set Default Sender
*DomainsApi* | [**DomainsGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainsApi.md#domainsget) | **GET** /domains | List Domains
*DomainsApi* | [**DomainsPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainsApi.md#domainspost) | **POST** /domains | Add Domain
*EmailsApi* | [**EmailsByMessageidViewGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailsApi.md#emailsbymessageidviewget) | **GET** /emails/{messageId}/view | View Email
*EmailsApi* | [**EmailsByTransactionidStatusGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailsApi.md#emailsbytransactionidstatusget) | **GET** /emails/{transactionId}/status | Get Send Status
*EmailsApi* | [**EmailsMerge-filePost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailsApi.md#emailsmerge-filepost) | **POST** /emails/merge-file | Send Email To A CSV File
*EmailsApi* | [**EmailsPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailsApi.md#emailspost) | **POST** /emails | Send Bulk Email
*EmailsApi* | [**EmailsTransactionalPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailsApi.md#emailstransactionalpost) | **POST** /emails/transactional | Send Transactional Email
*EmailsApi* | [**EmailsTransactionalWith-attachmentsPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailsApi.md#emailstransactionalwith-attachmentspost) | **POST** /emails/transactional/with-attachments | Send Transactional Email With Attachments
*EmailsApi* | [**EmailsWith-attachmentsPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailsApi.md#emailswith-attachmentspost) | **POST** /emails/with-attachments | Send Bulk Email With Attachments
*EventsApi* | [**EventsByTransactionidGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventsApi.md#eventsbytransactionidget) | **GET** /events/{transactionId} | List Transaction Events
*EventsApi* | [**EventsChannelsByNameExportPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventsApi.md#eventschannelsbynameexportpost) | **POST** /events/channels/{name}/export | Export Channel Events
*EventsApi* | [**EventsChannelsByNameGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventsApi.md#eventschannelsbynameget) | **GET** /events/channels/{name} | List Channel Events
*EventsApi* | [**EventsChannelsExportByIdStatusGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventsApi.md#eventschannelsexportbyidstatusget) | **GET** /events/channels/export/{id}/status | Get Channel Event Export Status
*EventsApi* | [**EventsExportByIdStatusGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventsApi.md#eventsexportbyidstatusget) | **GET** /events/export/{id}/status | Get Event Export Status
*EventsApi* | [**EventsExportPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventsApi.md#eventsexportpost) | **POST** /events/export | Export Events
*EventsApi* | [**EventsGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventsApi.md#eventsget) | **GET** /events | List Events
*EventsApi* | [**EventsMessagesByMsgidGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventsApi.md#eventsmessagesbymsgidget) | **GET** /events/messages/{msgid} | Load Message Event History
*FilesApi* | [**FilesByNameDelete**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/FilesApi.md#filesbynamedelete) | **DELETE** /files/{name} | Delete File
*FilesApi* | [**FilesByNameGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/FilesApi.md#filesbynameget) | **GET** /files/{name} | Download File
*FilesApi* | [**FilesByNameInfoGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/FilesApi.md#filesbynameinfoget) | **GET** /files/{name}/info | Load File Details
*FilesApi* | [**FilesGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/FilesApi.md#filesget) | **GET** /files | List Files
*FilesApi* | [**FilesPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/FilesApi.md#filespost) | **POST** /files | Upload File
*InboundRoutesApi* | [**InboundroutesByRouteidDelete**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/InboundRoutesApi.md#inboundroutesbyrouteiddelete) | **DELETE** /inbound-routes/{routeId} | Delete Inbound Route
*InboundRoutesApi* | [**InboundroutesByRouteidGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/InboundRoutesApi.md#inboundroutesbyrouteidget) | **GET** /inbound-routes/{routeId} | Load Inbound Route
*InboundRoutesApi* | [**InboundroutesByRouteidPatch**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/InboundRoutesApi.md#inboundroutesbyrouteidpatch) | **PATCH** /inbound-routes/{routeId} | Update Inbound Route
*InboundRoutesApi* | [**InboundroutesGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/InboundRoutesApi.md#inboundroutesget) | **GET** /inbound-routes | List Inbound Routes
*InboundRoutesApi* | [**InboundroutesOrderPut**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/InboundRoutesApi.md#inboundroutesorderput) | **PUT** /inbound-routes/order | Change Inbound Route Order
*InboundRoutesApi* | [**InboundroutesPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/InboundRoutesApi.md#inboundroutespost) | **POST** /inbound-routes | Add Inbound Route
*ListsApi* | [**ListsByListnameContactsAllPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListsApi.md#listsbylistnamecontactsallpost) | **POST** /lists/{listName}/contacts/all | Add All Contacts to List
*ListsApi* | [**ListsByListnameContactsBy-rulePost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListsApi.md#listsbylistnamecontactsby-rulepost) | **POST** /lists/{listName}/contacts/by-rule | Add Contacts to List by Rule
*ListsApi* | [**ListsByListnameContactsGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListsApi.md#listsbylistnamecontactsget) | **GET** /lists/{listName}/contacts | List Contacts in List
*ListsApi* | [**ListsByListnameContactsPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListsApi.md#listsbylistnamecontactspost) | **POST** /lists/{listName}/contacts | Add Contacts to List
*ListsApi* | [**ListsByListnameContactsRemoveAllPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListsApi.md#listsbylistnamecontactsremoveallpost) | **POST** /lists/{listName}/contacts/remove/all | Remove All Contacts from List
*ListsApi* | [**ListsByListnameContactsRemoveBy-rulePost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListsApi.md#listsbylistnamecontactsremoveby-rulepost) | **POST** /lists/{listName}/contacts/remove/by-rule | Remove Contacts from List by Rule
*ListsApi* | [**ListsByListnameContactsRemovePost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListsApi.md#listsbylistnamecontactsremovepost) | **POST** /lists/{listName}/contacts/remove | Remove Contacts from List
*ListsApi* | [**ListsByListnameDelete**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListsApi.md#listsbylistnamedelete) | **DELETE** /lists/{listName} | Delete List
*ListsApi* | [**ListsByListnameGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListsApi.md#listsbylistnameget) | **GET** /lists/{listName} | Get List
*ListsApi* | [**ListsByListnamePatch**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListsApi.md#listsbylistnamepatch) | **PATCH** /lists/{listName} | Update List
*ListsApi* | [**ListsGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListsApi.md#listsget) | **GET** /lists | List Lists
*ListsApi* | [**ListsPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListsApi.md#listspost) | **POST** /lists | Add List
*SecurityApi* | [**SecurityApikeysByNameDelete**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SecurityApi.md#securityapikeysbynamedelete) | **DELETE** /security/apikeys/{name} | Delete API Key
*SecurityApi* | [**SecurityApikeysByNameGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SecurityApi.md#securityapikeysbynameget) | **GET** /security/apikeys/{name} | Load API Key
*SecurityApi* | [**SecurityApikeysByNamePatch**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SecurityApi.md#securityapikeysbynamepatch) | **PATCH** /security/apikeys/{name} | Update API Key
*SecurityApi* | [**SecurityApikeysGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SecurityApi.md#securityapikeysget) | **GET** /security/apikeys | List API Keys
*SecurityApi* | [**SecurityApikeysPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SecurityApi.md#securityapikeyspost) | **POST** /security/apikeys | Add API Key
*SecurityApi* | [**SecuritySmtpByNameDelete**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SecurityApi.md#securitysmtpbynamedelete) | **DELETE** /security/smtp/{name} | Delete SMTP Credential
*SecurityApi* | [**SecuritySmtpByNameGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SecurityApi.md#securitysmtpbynameget) | **GET** /security/smtp/{name} | Load SMTP Credential
*SecurityApi* | [**SecuritySmtpByNamePatch**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SecurityApi.md#securitysmtpbynamepatch) | **PATCH** /security/smtp/{name} | Update SMTP Credential
*SecurityApi* | [**SecuritySmtpGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SecurityApi.md#securitysmtpget) | **GET** /security/smtp | List SMTP Credentials
*SecurityApi* | [**SecuritySmtpPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SecurityApi.md#securitysmtppost) | **POST** /security/smtp | Add SMTP Credential
*SegmentsApi* | [**SegmentsBySegmentnameDelete**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SegmentsApi.md#segmentsbysegmentnamedelete) | **DELETE** /segments/{segmentName} | Delete Segment
*SegmentsApi* | [**SegmentsBySegmentnameGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SegmentsApi.md#segmentsbysegmentnameget) | **GET** /segments/{segmentName} | Get Segment
*SegmentsApi* | [**SegmentsBySegmentnamePatch**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SegmentsApi.md#segmentsbysegmentnamepatch) | **PATCH** /segments/{segmentName} | Update Segment
*SegmentsApi* | [**SegmentsGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SegmentsApi.md#segmentsget) | **GET** /segments | List Segments
*SegmentsApi* | [**SegmentsPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SegmentsApi.md#segmentspost) | **POST** /segments | Add Segment
*StatisticsApi* | [**StatisticsCampaignsByNameGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/StatisticsApi.md#statisticscampaignsbynameget) | **GET** /statistics/campaigns/{name} | Load Campaign Statistics
*StatisticsApi* | [**StatisticsCampaignsGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/StatisticsApi.md#statisticscampaignsget) | **GET** /statistics/campaigns | List Campaign Statistics
*StatisticsApi* | [**StatisticsChannelsByNameGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/StatisticsApi.md#statisticschannelsbynameget) | **GET** /statistics/channels/{name} | Load Channel Statistics
*StatisticsApi* | [**StatisticsChannelsGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/StatisticsApi.md#statisticschannelsget) | **GET** /statistics/channels | List Channel Statistics
*StatisticsApi* | [**StatisticsGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/StatisticsApi.md#statisticsget) | **GET** /statistics | Load Account Statistics
*SubAccountsApi* | [**SubaccountsByEmailCreditsPatch**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SubAccountsApi.md#subaccountsbyemailcreditspatch) | **PATCH** /subaccounts/{email}/credits | Change Subaccount Credits
*SubAccountsApi* | [**SubaccountsByEmailDelete**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SubAccountsApi.md#subaccountsbyemaildelete) | **DELETE** /subaccounts/{email} | Request Subaccount Deletion
*SubAccountsApi* | [**SubaccountsByEmailGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SubAccountsApi.md#subaccountsbyemailget) | **GET** /subaccounts/{email} | Load Subaccount
*SubAccountsApi* | [**SubaccountsByEmailSettingsEmailPatch**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SubAccountsApi.md#subaccountsbyemailsettingsemailpatch) | **PATCH** /subaccounts/{email}/settings/email | Update Subaccount Email Settings
*SubAccountsApi* | [**SubaccountsGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SubAccountsApi.md#subaccountsget) | **GET** /subaccounts | List Subaccounts
*SubAccountsApi* | [**SubaccountsPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SubAccountsApi.md#subaccountspost) | **POST** /subaccounts | Add Subaccount
*SuppressionsApi* | [**SuppressionsBouncesGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionsApi.md#suppressionsbouncesget) | **GET** /suppressions/bounces | List Bounced Suppressions
*SuppressionsApi* | [**SuppressionsBouncesImportPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionsApi.md#suppressionsbouncesimportpost) | **POST** /suppressions/bounces/import | Import Bounced Suppressions
*SuppressionsApi* | [**SuppressionsBouncesPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionsApi.md#suppressionsbouncespost) | **POST** /suppressions/bounces | Add Bounced Suppressions
*SuppressionsApi* | [**SuppressionsByEmailDelete**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionsApi.md#suppressionsbyemaildelete) | **DELETE** /suppressions/{email} | Delete Suppression
*SuppressionsApi* | [**SuppressionsByEmailGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionsApi.md#suppressionsbyemailget) | **GET** /suppressions/{email} | Get Suppression
*SuppressionsApi* | [**SuppressionsComplaintsGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionsApi.md#suppressionscomplaintsget) | **GET** /suppressions/complaints | List Complaint Suppressions
*SuppressionsApi* | [**SuppressionsComplaintsImportPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionsApi.md#suppressionscomplaintsimportpost) | **POST** /suppressions/complaints/import | Import Complaint Suppressions
*SuppressionsApi* | [**SuppressionsComplaintsPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionsApi.md#suppressionscomplaintspost) | **POST** /suppressions/complaints | Add Complaint Suppressions
*SuppressionsApi* | [**SuppressionsGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionsApi.md#suppressionsget) | **GET** /suppressions | List Suppressions
*SuppressionsApi* | [**SuppressionsPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionsApi.md#suppressionspost) | **POST** /suppressions | Add Suppressions
*SuppressionsApi* | [**SuppressionsUnsubscribesGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionsApi.md#suppressionsunsubscribesget) | **GET** /suppressions/unsubscribes | List Unsubscribed Suppressions
*SuppressionsApi* | [**SuppressionsUnsubscribesImportPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionsApi.md#suppressionsunsubscribesimportpost) | **POST** /suppressions/unsubscribes/import | Import Unsubscribed Suppressions
*SuppressionsApi* | [**SuppressionsUnsubscribesPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionsApi.md#suppressionsunsubscribespost) | **POST** /suppressions/unsubscribes | Add Unsubscribed Suppressions
*TemplatesApi* | [**TemplatesByTemplatenameDelete**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplatesApi.md#templatesbytemplatenamedelete) | **DELETE** /templates/{templateName} | Delete Template
*TemplatesApi* | [**TemplatesByTemplatenameGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplatesApi.md#templatesbytemplatenameget) | **GET** /templates/{templateName} | Get Template
*TemplatesApi* | [**TemplatesByTemplatenamePut**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplatesApi.md#templatesbytemplatenameput) | **PUT** /templates/{templateName} | Update Template
*TemplatesApi* | [**TemplatesCategoriesListGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplatesApi.md#templatescategorieslistget) | **GET** /templates/categories/list | List Templates by Category
*TemplatesApi* | [**TemplatesGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplatesApi.md#templatesget) | **GET** /templates | List Templates
*TemplatesApi* | [**TemplatesPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplatesApi.md#templatespost) | **POST** /templates | Add Template
*VerificationsApi* | [**VerificationsByEmailDelete**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationsApi.md#verificationsbyemaildelete) | **DELETE** /verifications/{email} | Delete Email Verification
*VerificationsApi* | [**VerificationsByEmailGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationsApi.md#verificationsbyemailget) | **GET** /verifications/{email} | Get Email Verification
*VerificationsApi* | [**VerificationsByEmailPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationsApi.md#verificationsbyemailpost) | **POST** /verifications/{email} | Verify Email
*VerificationsApi* | [**VerificationsFilesByIdDelete**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationsApi.md#verificationsfilesbyiddelete) | **DELETE** /verifications/files/{id} | Delete Verification File
*VerificationsApi* | [**VerificationsFilesByIdDownloadGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationsApi.md#verificationsfilesbyiddownloadget) | **GET** /verifications/files/{id}/download | Get Verification File Download
*VerificationsApi* | [**VerificationsFilesByIdGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationsApi.md#verificationsfilesbyidget) | **GET** /verifications/files/{id} | Get Verification File
*VerificationsApi* | [**VerificationsFilesByIdResultsGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationsApi.md#verificationsfilesbyidresultsget) | **GET** /verifications/files/{id}/results | List Verification File Results
*VerificationsApi* | [**VerificationsFilesByIdStartPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationsApi.md#verificationsfilesbyidstartpost) | **POST** /verifications/files/{id}/start | Start Verification File
*VerificationsApi* | [**VerificationsFilesGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationsApi.md#verificationsfilesget) | **GET** /verifications/files | List Verification Files
*VerificationsApi* | [**VerificationsFilesPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationsApi.md#verificationsfilespost) | **POST** /verifications/files | Upload Verification File
*VerificationsApi* | [**VerificationsGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationsApi.md#verificationsget) | **GET** /verifications | List Email Verifications
*WebhooksApi* | [**WebhooksByWebhookidDelete**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/WebhooksApi.md#webhooksbywebhookiddelete) | **DELETE** /webhooks/{webhookId} | Delete Webhook
*WebhooksApi* | [**WebhooksByWebhookidGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/WebhooksApi.md#webhooksbywebhookidget) | **GET** /webhooks/{webhookId} | Load Webhook
*WebhooksApi* | [**WebhooksByWebhookidPatch**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/WebhooksApi.md#webhooksbywebhookidpatch) | **PATCH** /webhooks/{webhookId} | Update Webhook
*WebhooksApi* | [**WebhooksByWebhookidSecretRotatePost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/WebhooksApi.md#webhooksbywebhookidsecretrotatepost) | **POST** /webhooks/{webhookId}/secret/rotate | Rotate Webhook Signing Secret
*WebhooksApi* | [**WebhooksGet**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/WebhooksApi.md#webhooksget) | **GET** /webhooks | List Webhooks
*WebhooksApi* | [**WebhooksPost**](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/WebhooksApi.md#webhookspost) | **POST** /webhooks | Add Webhook


</details>

## Models

<details>
<summary><strong>Show all 221 models</strong></summary>

 - [Model.AccessLevel](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/AccessLevel.md)
 - [Model.Api5Actor](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/Api5Actor.md)
 - [Model.Api5AgentNote](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/Api5AgentNote.md)
 - [Model.Api5Blocker](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/Api5Blocker.md)
 - [Model.Api5DnsRecord](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/Api5DnsRecord.md)
 - [Model.Api5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/Api5Envelope.md)
 - [Model.Api5Meta](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/Api5Meta.md)
 - [Model.Api5NextStep](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/Api5NextStep.md)
 - [Model.Api5Operation](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/Api5Operation.md)
 - [Model.Api5Page](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/Api5Page.md)
 - [Model.Api5Poll](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/Api5Poll.md)
 - [Model.Api5Problem](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/Api5Problem.md)
 - [Model.Api5RequestBody](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/Api5RequestBody.md)
 - [Model.Api5RequestPart](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/Api5RequestPart.md)
 - [Model.Api5State](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/Api5State.md)
 - [Model.ApiKeyChanges](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ApiKeyChanges.md)
 - [Model.ApiKeyDetails](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ApiKeyDetails.md)
 - [Model.ApiKeyDetailsApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ApiKeyDetailsApi5Envelope.md)
 - [Model.ApiKeyDetailsListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ApiKeyDetailsListApi5Envelope.md)
 - [Model.ApiKeyPreset](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ApiKeyPreset.md)
 - [Model.ApiKeyToAdd](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ApiKeyToAdd.md)
 - [Model.BulkEmail](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/BulkEmail.md)
 - [Model.BulkEmailRecipient](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/BulkEmailRecipient.md)
 - [Model.CampaignContent](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignContent.md)
 - [Model.CampaignDeliveryOptimization](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignDeliveryOptimization.md)
 - [Model.CampaignDetails](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignDetails.md)
 - [Model.CampaignDetailsApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignDetailsApi5Envelope.md)
 - [Model.CampaignDetailsListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignDetailsListApi5Envelope.md)
 - [Model.CampaignOptions](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignOptions.md)
 - [Model.CampaignRecipients](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignRecipients.md)
 - [Model.CampaignSplitOptimization](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignSplitOptimization.md)
 - [Model.CampaignSplitOptions](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignSplitOptions.md)
 - [Model.CampaignStatus](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignStatus.md)
 - [Model.CampaignToSave](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignToSave.md)
 - [Model.CampaignUtm](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CampaignUtm.md)
 - [Model.ChannelStatisticsSummary](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ChannelStatisticsSummary.md)
 - [Model.ChannelStatisticsSummaryApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ChannelStatisticsSummaryApi5Envelope.md)
 - [Model.ChannelStatisticsSummaryListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ChannelStatisticsSummaryListApi5Envelope.md)
 - [Model.ConsentTracking](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ConsentTracking.md)
 - [Model.ContactActivity](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactActivity.md)
 - [Model.ContactAddOutcome](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactAddOutcome.md)
 - [Model.ContactAddition](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactAddition.md)
 - [Model.ContactAdditions](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactAdditions.md)
 - [Model.ContactAdditionsApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactAdditionsApi5Envelope.md)
 - [Model.ContactChanges](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactChanges.md)
 - [Model.ContactConsent](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactConsent.md)
 - [Model.ContactCustomField](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactCustomField.md)
 - [Model.ContactDeleteOutcome](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactDeleteOutcome.md)
 - [Model.ContactDeletion](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactDeletion.md)
 - [Model.ContactDeletions](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactDeletions.md)
 - [Model.ContactDeletionsApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactDeletionsApi5Envelope.md)
 - [Model.ContactDetails](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactDetails.md)
 - [Model.ContactDetailsApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactDetailsApi5Envelope.md)
 - [Model.ContactDetailsListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactDetailsListApi5Envelope.md)
 - [Model.ContactExport](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactExport.md)
 - [Model.ContactExportApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactExportApi5Envelope.md)
 - [Model.ContactExportCompressionFormat](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactExportCompressionFormat.md)
 - [Model.ContactExportFileFormat](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactExportFileFormat.md)
 - [Model.ContactExportStatus](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactExportStatus.md)
 - [Model.ContactExportStatusApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactExportStatusApi5Envelope.md)
 - [Model.ContactHistoryEvent](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactHistoryEvent.md)
 - [Model.ContactHistoryEventListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactHistoryEventListApi5Envelope.md)
 - [Model.ContactHistoryEventType](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactHistoryEventType.md)
 - [Model.ContactImport](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactImport.md)
 - [Model.ContactImportApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactImportApi5Envelope.md)
 - [Model.ContactImportFromUrl](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactImportFromUrl.md)
 - [Model.ContactSelectionByEmails](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactSelectionByEmails.md)
 - [Model.ContactSelectionByRule](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactSelectionByRule.md)
 - [Model.ContactSource](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactSource.md)
 - [Model.ContactStatus](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactStatus.md)
 - [Model.ContactToAdd](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactToAdd.md)
 - [Model.ContactsDeleted](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsDeleted.md)
 - [Model.ContactsDeletedApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsDeletedApi5Envelope.md)
 - [Model.ContactsToAdd](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ContactsToAdd.md)
 - [Model.CreditChange](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/CreditChange.md)
 - [Model.DomainBounces](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainBounces.md)
 - [Model.DomainCertificate](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainCertificate.md)
 - [Model.DomainCertificateStatus](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainCertificateStatus.md)
 - [Model.DomainDetails](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainDetails.md)
 - [Model.DomainDetailsApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainDetailsApi5Envelope.md)
 - [Model.DomainDetailsListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainDetailsListApi5Envelope.md)
 - [Model.DomainDkimRecord](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainDkimRecord.md)
 - [Model.DomainDkimRecordApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainDkimRecordApi5Envelope.md)
 - [Model.DomainDnsChecks](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainDnsChecks.md)
 - [Model.DomainRestriction](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainRestriction.md)
 - [Model.DomainRestrictionApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainRestrictionApi5Envelope.md)
 - [Model.DomainToAdd](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainToAdd.md)
 - [Model.DomainToUpdate](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainToUpdate.md)
 - [Model.DomainTracking](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainTracking.md)
 - [Model.DomainTrackingStatus](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainTrackingStatus.md)
 - [Model.DomainTrackingType](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/DomainTrackingType.md)
 - [Model.EmailBodyPart](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailBodyPart.md)
 - [Model.EmailBodyType](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailBodyType.md)
 - [Model.EmailContent](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailContent.md)
 - [Model.EmailEncoding](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailEncoding.md)
 - [Model.EmailFailureReason](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailFailureReason.md)
 - [Model.EmailHeader](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailHeader.md)
 - [Model.EmailMergeField](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailMergeField.md)
 - [Model.EmailMessage](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailMessage.md)
 - [Model.EmailMessageApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailMessageApi5Envelope.md)
 - [Model.EmailMessageAttachment](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailMessageAttachment.md)
 - [Model.EmailMessageStatus](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailMessageStatus.md)
 - [Model.EmailOptions](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailOptions.md)
 - [Model.EmailPredictedVerificationStatus](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailPredictedVerificationStatus.md)
 - [Model.EmailRecipientFailure](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailRecipientFailure.md)
 - [Model.EmailSendResult](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailSendResult.md)
 - [Model.EmailSendResultApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailSendResultApi5Envelope.md)
 - [Model.EmailSettings](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailSettings.md)
 - [Model.EmailSettingsChanges](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailSettingsChanges.md)
 - [Model.EmailTransactionProgress](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailTransactionProgress.md)
 - [Model.EmailTransactionRecipients](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailTransactionRecipients.md)
 - [Model.EmailTransactionStatus](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailTransactionStatus.md)
 - [Model.EmailTransactionStatusApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailTransactionStatusApi5Envelope.md)
 - [Model.EmailUtm](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailUtm.md)
 - [Model.EmailVerification](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailVerification.md)
 - [Model.EmailVerificationApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailVerificationApi5Envelope.md)
 - [Model.EmailVerificationListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailVerificationListApi5Envelope.md)
 - [Model.EmailVerificationStatus](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailVerificationStatus.md)
 - [Model.EmailsToSuppress](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EmailsToSuppress.md)
 - [Model.EventDetails](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventDetails.md)
 - [Model.EventDetailsListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventDetailsListApi5Envelope.md)
 - [Model.EventExport](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventExport.md)
 - [Model.EventExportApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventExportApi5Envelope.md)
 - [Model.EventExportCompressionFormat](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventExportCompressionFormat.md)
 - [Model.EventExportFileFormat](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventExportFileFormat.md)
 - [Model.EventExportStatus](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventExportStatus.md)
 - [Model.EventExportStatusApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventExportStatusApi5Envelope.md)
 - [Model.EventHorizon](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventHorizon.md)
 - [Model.EventMessageCategory](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventMessageCategory.md)
 - [Model.EventOrderBy](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventOrderBy.md)
 - [Model.EventType](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/EventType.md)
 - [Model.InboundAction](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/InboundAction.md)
 - [Model.InboundFilterType](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/InboundFilterType.md)
 - [Model.InboundRouteChanges](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/InboundRouteChanges.md)
 - [Model.InboundRouteDetails](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/InboundRouteDetails.md)
 - [Model.InboundRouteDetailsApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/InboundRouteDetailsApi5Envelope.md)
 - [Model.InboundRouteDetailsListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/InboundRouteDetailsListApi5Envelope.md)
 - [Model.InboundRouteOrder](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/InboundRouteOrder.md)
 - [Model.InboundRouteToAdd](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/InboundRouteToAdd.md)
 - [Model.ListChanges](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListChanges.md)
 - [Model.ListContactChange](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListContactChange.md)
 - [Model.ListContactChanges](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListContactChanges.md)
 - [Model.ListContactChangesApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListContactChangesApi5Envelope.md)
 - [Model.ListContactEmails](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListContactEmails.md)
 - [Model.ListContactOutcome](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListContactOutcome.md)
 - [Model.ListContactRule](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListContactRule.md)
 - [Model.ListDetails](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListDetails.md)
 - [Model.ListDetailsApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListDetailsApi5Envelope.md)
 - [Model.ListDetailsListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListDetailsListApi5Envelope.md)
 - [Model.ListToAdd](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListToAdd.md)
 - [Model.ListedTemplateScope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/ListedTemplateScope.md)
 - [Model.MergeFileEmail](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/MergeFileEmail.md)
 - [Model.MessageEvent](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/MessageEvent.md)
 - [Model.MessageEventHistory](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/MessageEventHistory.md)
 - [Model.MessageEventHistoryApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/MessageEventHistoryApi5Envelope.md)
 - [Model.NewApiKey](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/NewApiKey.md)
 - [Model.NewApiKeyApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/NewApiKeyApi5Envelope.md)
 - [Model.NewSmtpCredential](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/NewSmtpCredential.md)
 - [Model.NewSmtpCredentialApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/NewSmtpCredentialApi5Envelope.md)
 - [Model.SegmentChanges](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SegmentChanges.md)
 - [Model.SegmentDetails](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SegmentDetails.md)
 - [Model.SegmentDetailsApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SegmentDetailsApi5Envelope.md)
 - [Model.SegmentDetailsListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SegmentDetailsListApi5Envelope.md)
 - [Model.SegmentToAdd](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SegmentToAdd.md)
 - [Model.SmtpCredentialChanges](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SmtpCredentialChanges.md)
 - [Model.SmtpCredentialDetails](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SmtpCredentialDetails.md)
 - [Model.SmtpCredentialDetailsApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SmtpCredentialDetailsApi5Envelope.md)
 - [Model.SmtpCredentialDetailsListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SmtpCredentialDetailsListApi5Envelope.md)
 - [Model.SmtpCredentialToAdd](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SmtpCredentialToAdd.md)
 - [Model.StatisticsSummary](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/StatisticsSummary.md)
 - [Model.StatisticsSummaryApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/StatisticsSummaryApi5Envelope.md)
 - [Model.StoredFile](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/StoredFile.md)
 - [Model.StoredFileApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/StoredFileApi5Envelope.md)
 - [Model.StoredFileListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/StoredFileListApi5Envelope.md)
 - [Model.SubaccountCreated](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SubaccountCreated.md)
 - [Model.SubaccountCreatedApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SubaccountCreatedApi5Envelope.md)
 - [Model.SubaccountDetails](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SubaccountDetails.md)
 - [Model.SubaccountDetailsApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SubaccountDetailsApi5Envelope.md)
 - [Model.SubaccountDetailsListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SubaccountDetailsListApi5Envelope.md)
 - [Model.SubaccountStatus](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SubaccountStatus.md)
 - [Model.SubaccountToAdd](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SubaccountToAdd.md)
 - [Model.Suppression](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/Suppression.md)
 - [Model.SuppressionApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionApi5Envelope.md)
 - [Model.SuppressionImport](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionImport.md)
 - [Model.SuppressionImportApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionImportApi5Envelope.md)
 - [Model.SuppressionListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionListApi5Envelope.md)
 - [Model.SuppressionType](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionType.md)
 - [Model.SuppressionsAdded](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionsAdded.md)
 - [Model.SuppressionsAddedApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionsAddedApi5Envelope.md)
 - [Model.SuppressionsToAdd](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/SuppressionsToAdd.md)
 - [Model.TemplateBodyPart](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplateBodyPart.md)
 - [Model.TemplateBodyType](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplateBodyType.md)
 - [Model.TemplateCategoryItem](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplateCategoryItem.md)
 - [Model.TemplateCategoryItemListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplateCategoryItemListApi5Envelope.md)
 - [Model.TemplateDetails](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplateDetails.md)
 - [Model.TemplateDetailsApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplateDetailsApi5Envelope.md)
 - [Model.TemplateDetailsListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplateDetailsListApi5Envelope.md)
 - [Model.TemplateListCategory](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplateListCategory.md)
 - [Model.TemplateScope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplateScope.md)
 - [Model.TemplateToSave](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplateToSave.md)
 - [Model.TemplateType](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TemplateType.md)
 - [Model.TransactionalEmail](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TransactionalEmail.md)
 - [Model.TransactionalEmailRecipients](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/TransactionalEmailRecipients.md)
 - [Model.VerificationFile](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationFile.md)
 - [Model.VerificationFileApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationFileApi5Envelope.md)
 - [Model.VerificationFileDownload](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationFileDownload.md)
 - [Model.VerificationFileDownloadApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationFileDownloadApi5Envelope.md)
 - [Model.VerificationFileListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationFileListApi5Envelope.md)
 - [Model.VerificationFileStart](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationFileStart.md)
 - [Model.VerificationFileStartApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationFileStartApi5Envelope.md)
 - [Model.VerificationFileState](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationFileState.md)
 - [Model.VerificationFileUpload](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/VerificationFileUpload.md)
 - [Model.WebhookChanges](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/WebhookChanges.md)
 - [Model.WebhookDelivery](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/WebhookDelivery.md)
 - [Model.WebhookDetails](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/WebhookDetails.md)
 - [Model.WebhookDetailsApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/WebhookDetailsApi5Envelope.md)
 - [Model.WebhookDetailsListApi5Envelope](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/WebhookDetailsListApi5Envelope.md)
 - [Model.WebhookEventChanges](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/WebhookEventChanges.md)
 - [Model.WebhookEvents](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/WebhookEvents.md)
 - [Model.WebhookEventsToAdd](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/WebhookEventsToAdd.md)
 - [Model.WebhookToAdd](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/docs/WebhookToAdd.md)


</details>

## Known issues

- RestSharp on .NET Core creates a new socket for each API call, which can exhaust sockets under heavy load. Reuse API client instances where you can. See [RestSharp#1406](https://github.com/restsharp/RestSharp/issues/1406).

## Versioning

The SDK follows the Elastic Email API v5. Package versions and release notes are listed on [NuGet](https://www.nuget.org/packages/ElasticEmail#versions-body-tab) and in [GitHub Releases](https://github.com/ElasticEmail/elasticemail-csharp/releases).

<details>
<summary>Build details</summary>

- API version: 5.0.0
- SDK version: 5.0.0
- Generator version: 7.27.0
- Build package: `org.openapitools.codegen.languages.CSharpClientCodegen`

</details>

## Contributing

Contributions are welcome! Most of this SDK is generated from the Elastic Email OpenAPI specification, so please read [CONTRIBUTING.md](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/CONTRIBUTING.md) before opening a pull request.

- 🐛 [Report a bug](https://github.com/ElasticEmail/elasticemail-csharp/issues/new?template=bug_report.md)
- 💡 [Request a feature](https://github.com/ElasticEmail/elasticemail-csharp/issues/new?template=feature_request.md)
- 🔒 [Report a security issue](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/SECURITY.md)

This project follows the [Contributor Covenant Code of Conduct](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/CODE_OF_CONDUCT.md).

## Support

> [!IMPORTANT]
> The fastest way to get help is the **chat widget on [elasticemail.com](https://elasticemail.com)**. Our support team can help with your account, sending, deliverability and API questions.

- 💬 [Chat with support on elasticemail.com](https://elasticemail.com) (preferred)
- 📚 [API documentation](https://docs.elasticemail.com/docs/api-reference/v5)
- 🧪 [Examples repository](https://github.com/ElasticEmail/elasticemail-examples)
- 🐛 [GitHub issues](https://github.com/ElasticEmail/elasticemail-csharp/issues), for bugs in this SDK only

## License

Released under the [MIT License](https://github.com/ElasticEmail/elasticemail-csharp/blob/master/LICENSE). Copyright © 2021–2026 Elastic Email.
