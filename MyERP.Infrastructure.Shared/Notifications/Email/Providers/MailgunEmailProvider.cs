using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyERP.Infrastructure.Shared.Notifications.Email;

namespace MyERP.Infrastructure.Shared.Notifications.Email.Providers
{

    public sealed class MailgunEmailProvider : IEmailProvider
    {
        private readonly HttpClient _httpClient;
        private readonly MailgunOptions _options;
        private readonly ILogger<MailgunEmailProvider> _logger;

        public string ProviderName => "Mailgun";

        public MailgunEmailProvider(HttpClient httpClient, IOptions<MailgunOptions> options, ILogger<MailgunEmailProvider> logger)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;

            var credentials = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes($"api:{_options.ApiKey}"));
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);
            _httpClient.BaseAddress = new Uri($"https://api.mailgun.net/v3/{_options.Domain}/");
        }

        public async Task<EmailSendResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            try
            {
                var form = new MultipartFormDataContent
            {
                { new StringContent($"{_options.FromName} <{_options.FromEmail}>"), "from" },
                { new StringContent(message.To), "to" },
                { new StringContent(message.Subject), "subject" }
            };

                if (message.IsHtml)
                    form.Add(new StringContent(message.Body), "html");
                else
                    form.Add(new StringContent(message.Body), "text");

                if (!string.IsNullOrWhiteSpace(message.Cc))
                    form.Add(new StringContent(message.Cc), "cc");

                var response = await _httpClient.PostAsync("messages", form, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                return response.IsSuccessStatusCode
                    ? new EmailSendResult(true)
                    : new EmailSendResult(false, Error: content);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mailgun send failed to {To}", message.To);
                return new EmailSendResult(false, Error: ex.Message);
            }
        }
    }

}
