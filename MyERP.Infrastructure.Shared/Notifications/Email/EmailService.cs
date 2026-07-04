using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyERP.BuildingBlocks.Application.Abstractions.Notifications;
using MyERP.Infrastructure.Shared.Abstractions;
using MyERP.Infrastructure.Shared.Notifications.Email.Providers;

namespace MyERP.Infrastructure.Shared.Notifications.Email
{

    public sealed class EmailService : IEmailService
    {
        private readonly IEmailProvider _provider;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            IEnumerable<IEmailProvider> providers,
            IOptions<EmailOptions> options,
            ILogger<EmailService> logger)
        {
            _logger = logger;

            // انتخاب پروایدر بر اساس تنظیمات
            _provider = providers.FirstOrDefault(p => p.ProviderName == options.Value.Provider)
                ?? throw new InvalidOperationException($"Email provider '{options.Value.Provider}' not found.");
        }

        public async Task<EmailSendResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Sending email via {Provider} to {To}", _provider.ProviderName, message.To);
            return await _provider.SendAsync(message, cancellationToken);
        }

        public Task SendAsync(string to, string subject, string body, bool isHtml = false, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<EmailSendResult>> SendBulkAsync(
            IEnumerable<EmailMessage> messages,
            CancellationToken cancellationToken = default)
        {
            var tasks = messages.Select(m => _provider.SendAsync(m, cancellationToken));
            return await Task.WhenAll(tasks);
        }

        public Task SendTemplatedAsync(string to, string templateId, object templateData, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }

}
