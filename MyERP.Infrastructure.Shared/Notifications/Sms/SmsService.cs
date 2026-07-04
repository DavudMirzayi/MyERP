using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyERP.BuildingBlocks.Application.Abstractions.Notifications;
using MyERP.Infrastructure.Shared.Notifications.Email;
using MyERP.Infrastructure.Shared.Notifications.Sms.Providers;

namespace MyERP.Infrastructure.Shared.Notifications.Sms
{

    public sealed class SmsService : ISmsService
    {
        private readonly ISmsProvider _provider;
        private readonly ILogger<SmsService> _logger;

        public SmsService(
            IEnumerable<ISmsProvider> providers,
            IOptions<SmsOptions> options,
            ILogger<SmsService> logger)
        {
            _logger = logger;
            _provider = providers.FirstOrDefault(p => p.ProviderName == options.Value.Provider)
                ?? throw new InvalidOperationException($"SMS provider '{options.Value.Provider}' not found.");
        }

        public Task<SmsResult> SendAsync(string to, string message, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Sending SMS via {Provider} to {To}", _provider.ProviderName, to);
            return _provider.SendAsync(to, message, cancellationToken);
        }

        public Task<SmsResult> SendOtpAsync(string to, string token, string? template = null, CancellationToken cancellationToken = default)
            => _provider.SendOtpAsync(to, token, template, cancellationToken);

        public Task<IEnumerable<SmsResult>> SendBulkAsync(
            IEnumerable<(string To, string Message)> messages,
            CancellationToken cancellationToken = default)
            => _provider.SendBulkAsync(messages, cancellationToken);

        Task ISmsService.SendAsync(string phoneNumber, string message, CancellationToken cancellationToken)
        {
            return SendAsync(phoneNumber, message, cancellationToken);
        }

        public Task SendOtpAsync(string phoneNumber, string otp, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }

}
