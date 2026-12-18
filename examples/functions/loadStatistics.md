# Load Statistics

This guide shows how to load delivery statistics for your account using the Elastic Email C# library.

*Required Access Level: ViewReports*

## What do the statistics show?

Elastic Email counts what happened to your messages: recipients, deliveries, bounces, opens, clicks, unsubscribes and complaints.

## Preparation

Install the [.NET SDK](https://dotnet.microsoft.com/download) 10 or later.

Create a file named `loadStatistics.cs`. Its first line, `#:package ElasticEmail@5.0.0`, tells `dotnet run` to download the `ElasticEmail` package from NuGet, so you don't need a project file.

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

Create an instance of `StatisticsApi`:

```csharp
var statistics = new StatisticsApi(config);
```

Pick the time range. The start date is required; the end date is optional and defaults to now:

```csharp
var from = new DateTime(2026, 11, 1);
var to = new DateTime(2026, 11, 30); // optional, defaults to now
```

Call `StatisticsGetAsync` and print the totals from `Data`. Errors from the API arrive as an `ApiException`, with the HTTP status in `ErrorCode`:

```csharp
try
{
    StatisticsSummary result = (await statistics.StatisticsGetAsync(from, to)).Data;
    Console.WriteLine("Statistics from 2026-11-01 to 2026-11-30");
    Console.WriteLine($"Recipients: {result.Recipients}");
    Console.WriteLine($"Delivered: {result.Delivered}");
    Console.WriteLine($"Opened: {result.Opened}");
    Console.WriteLine($"Clicked: {result.Clicked}");
    Console.WriteLine($"Bounced: {result.Bounced}");
    Console.WriteLine($"Unsubscribed: {result.Unsubscribed}");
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

// Loads delivery statistics for your account for November 2026.
// Required API key access level: ViewReports
// Run: dotnet run loadStatistics.cs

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

var statistics = new StatisticsApi(config);

var from = new DateTime(2026, 11, 1);
var to = new DateTime(2026, 11, 30); // optional, defaults to now

try
{
    StatisticsSummary result = (await statistics.StatisticsGetAsync(from, to)).Data;
    Console.WriteLine("Statistics from 2026-11-01 to 2026-11-30");
    Console.WriteLine($"Recipients: {result.Recipients}");
    Console.WriteLine($"Delivered: {result.Delivered}");
    Console.WriteLine($"Opened: {result.Opened}");
    Console.WriteLine($"Clicked: {result.Clicked}");
    Console.WriteLine($"Bounced: {result.Bounced}");
    Console.WriteLine($"Unsubscribed: {result.Unsubscribed}");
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
dotnet run loadStatistics.cs
```
