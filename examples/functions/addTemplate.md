# Add Template

This guide shows how to add an email template using the Elastic Email C# library.

*Required Access Level: ModifyTemplates*

## What's a template?

A template is a saved subject and body that you can reuse in campaigns and sends.

## Preparation

Install the [.NET SDK](https://dotnet.microsoft.com/download) 10 or later.

Create a file named `addTemplate.cs`. Its first line, `#:package ElasticEmail@5.0.0`, tells `dotnet run` to download the `ElasticEmail` package from NuGet, so you don't need a project file.

Set your API key in the `ELASTICEMAIL_API_KEY` environment variable. Create the key in your [API settings](https://docs.elasticemail.com/docs/create-api-key) with the access level above:

```bash
export ELASTICEMAIL_API_KEY="your-api-key"
```

## Let's dig into the code

Load the library's namespaces:

```csharp
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;
```

Read the API key from the environment, and stop with a clear message if it isn't set:

```csharp
var apiKey = Environment.GetEnvironmentVariable("ELASTICEMAIL_API_KEY");
if (string.IsNullOrEmpty(apiKey))
{
    Console.Error.WriteLine("Set the ELASTICEMAIL_API_KEY environment variable to your Elastic Email API key.");
    return 1;
}
```

Configure the client. `BasePath` is optional and defaults to `https://api.elasticemail.com/v5`:

```csharp
var config = new Configuration();
config.BasePath = "https://api.elasticemail.com/v5";
config.ApiKey.Add("X-Auth-Token", apiKey);
```

Create an instance of `TemplatesApi`:

```csharp
var templates = new TemplatesApi(config);
```

Describe the template: name, default subject, an HTML and a plain-text body, and the scope (`TemplateScope.Personal` or `TemplateScope.Global`):

```csharp
var templatePayload = new TemplateToSave(
    name: "My new template",
    subject: "Default subject",
    body: new List<TemplateBodyPart>
    {
        new TemplateBodyPart(TemplateBodyType.HTML, "<p>My template</p>", "utf-8"),
        new TemplateBodyPart(TemplateBodyType.PlainText, "My template", "utf-8")
    },
    templateScope: TemplateScope.Personal
);
```

Call `TemplatesPostAsync` and print the new template from `Data`. Errors from the API arrive as an `ApiException`, with the HTTP status in `ErrorCode`:

```csharp
try
{
    TemplateDetailsApi5Envelope result = await templates.TemplatesPostAsync(templatePayload);
    Console.WriteLine(result.Data.ToJson());
    return 0;
}
catch (ApiException e)
{
    Console.Error.WriteLine($"Elastic Email API error {e.ErrorCode}: {e.Message}");
    return 1;
}
```

## The whole code to copy and paste

```csharp
#:package ElasticEmail@5.0.0

// Adds the template "My new template" with an HTML and a plain-text body.
// Required API key access level: ModifyTemplates
// Run: dotnet run addTemplate.cs

using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

var apiKey = Environment.GetEnvironmentVariable("ELASTICEMAIL_API_KEY");
if (string.IsNullOrEmpty(apiKey))
{
    Console.Error.WriteLine("Set the ELASTICEMAIL_API_KEY environment variable to your Elastic Email API key.");
    return 1;
}

var config = new Configuration();
config.BasePath = "https://api.elasticemail.com/v5";
config.ApiKey.Add("X-Auth-Token", apiKey);

var templates = new TemplatesApi(config);

var templatePayload = new TemplateToSave(
    name: "My new template",
    subject: "Default subject",
    body: new List<TemplateBodyPart>
    {
        new TemplateBodyPart(TemplateBodyType.HTML, "<p>My template</p>", "utf-8"),
        new TemplateBodyPart(TemplateBodyType.PlainText, "My template", "utf-8")
    },
    templateScope: TemplateScope.Personal
);

try
{
    TemplateDetailsApi5Envelope result = await templates.TemplatesPostAsync(templatePayload);
    Console.WriteLine(result.Data.ToJson());
    return 0;
}
catch (ApiException e)
{
    Console.Error.WriteLine($"Elastic Email API error {e.ErrorCode}: {e.Message}");
    return 1;
}
```

## Run the code

```bash
dotnet run addTemplate.cs
```
