#:package ElasticEmail@5.0.0

// Sends one bulk email job; each recipient gets its own {name} merge field.
// Passes an Idempotency-Key so a retry can't send the job twice.
// Required API key access level: SendHttp
// Run: dotnet run sendBulkEmails.cs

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

var emails = new EmailsApi(config);

var message = new BulkEmail(
    recipients: new List<BulkEmailRecipient>
    {
        new BulkEmailRecipient(
            email: "johnsmith@domain.com",
            fields: new List<EmailMergeField> { new EmailMergeField(name: "name", value: "John") }
        )
    },
    content: new EmailContent(
        from: "myemail@domain.com",
        replyTo: "myemail@domain.com",
        subject: "Example email",
        body: new List<EmailBodyPart>
        {
            new EmailBodyPart(EmailBodyType.Html, "<strong>Hi {name}!</strong>", "utf-8"),
            new EmailBodyPart(EmailBodyType.PlainText, "Hi {name}!", "utf-8")
        }
    )
);

var idempotencyKey = Guid.NewGuid().ToString();

try
{
    EmailSendResult result = (await emails.EmailsPostAsync(message, idempotencyKey)).Data;
    Console.WriteLine($"Sent. TransactionID: {result.TransactionId}, MessageID: {result.MessageId}, Idempotency-Key: {idempotencyKey}");
    return 0;
}
catch (ApiException e)
{
    Console.Error.WriteLine($"Elastic Email API error {e.ErrorCode}: {e.Message}");
    return 1;
}
