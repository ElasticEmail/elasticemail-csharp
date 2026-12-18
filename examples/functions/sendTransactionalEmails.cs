#:package ElasticEmail@5.0.0

// Sends a transactional email with an HTML and a plain-text body (up to 50 recipients per call).
// Passes an Idempotency-Key so a retry can't send the email twice.
// Required API key access level: SendHttp
// Run: dotnet run sendTransactionalEmails.cs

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

// README:BEGIN quickstart
var emails = new EmailsApi(config);

var message = new TransactionalEmail(
    recipients: new TransactionalEmailRecipients(to: new List<string> { "johnsmith@domain.com" }),
    content: new EmailContent(
        from: "myemail@domain.com",
        replyTo: "myemail@domain.com",
        subject: "Example transactional email",
        body: new List<EmailBodyPart>
        {
            new EmailBodyPart(EmailBodyType.Html, "<strong>Mail content.</strong>", "utf-8"),
            new EmailBodyPart(EmailBodyType.PlainText, "Mail content.", "utf-8")
        }
    )
);

var idempotencyKey = Guid.NewGuid().ToString();

try
{
    EmailSendResult result = (await emails.EmailsTransactionalPostAsync(message, idempotencyKey)).Data;
    Console.WriteLine($"Email sent. TransactionID: {result.TransactionId}");
    Console.WriteLine($"Idempotency-Key: {idempotencyKey}");
    return 0;
}
catch (ApiException e)
{
    Console.Error.WriteLine($"Elastic Email API error {e.ErrorCode}: {e.Message}");
    return 1;
}
// README:END quickstart
