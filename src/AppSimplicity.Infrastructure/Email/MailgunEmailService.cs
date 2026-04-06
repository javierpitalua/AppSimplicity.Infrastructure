using Microsoft.Extensions.Configuration;
using RestSharp;
using RestSharp.Authenticators;

namespace Infrastructure.Email;

public class MailgunEmailService : IMailgunEmailService
{
    private readonly string _apiKey;
    private readonly string _domain;

    public MailgunEmailService(IConfiguration configuration)
    {
        _apiKey = configuration["Mailgun:ApiKey"]
            ?? throw new InvalidOperationException("Mailgun:ApiKey is not configured.");

        _domain = configuration["Mailgun:Domain"]
            ?? throw new InvalidOperationException("Mailgun:Domain is not configured.");
    }

    public void Send(RequestEmail email)
    {
        var options = new RestClientOptions("https://api.mailgun.net/v3")
        {
            Authenticator = new HttpBasicAuthenticator("api", _apiKey)
        };

        var client = new RestClient(options);

        var request = new RestRequest();
        request.AddParameter("domain", _domain, ParameterType.UrlSegment);
        request.Resource = "{domain}/messages";
        request.AddParameter("from", email.From);
        request.AddParameter("to", email.To);

        request.AddParameter("subject", email.Subject);
        request.AddParameter("text", email.Text);
        request.AddParameter("html", email.HtmlContent);
        request.Method = Method.Post;

        client.Execute(request);
    }
}
