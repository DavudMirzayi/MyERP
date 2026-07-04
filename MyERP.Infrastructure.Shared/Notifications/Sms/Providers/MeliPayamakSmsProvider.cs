using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyERP.Infrastructure.Shared.Notifications.Email;
using System.Net.Http.Json;
using System.Text.Json;

namespace MyERP.Infrastructure.Shared.Notifications.Sms.Providers
{

    public sealed class MeliPayamakSmsProvider : ISmsProvider
    {
        private readonly HttpClient _httpClient;
        private readonly SmsOptions _options;
        private readonly ILogger<MeliPayamakSmsProvider> _logger;

        public string ProviderName => "MeliPayamak";

        public MeliPayamakSmsProvider(HttpClient httpClient, IOptions<SmsOptions> options, ILogger<MeliPayamakSmsProvider> logger)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;
            _httpClient.BaseAddress = new Uri("https://rest.payamak-panel.com/api/SendSMS/");
        }

        public async Task<SmsResult> SendAsync(string to, string message, CancellationToken cancellationToken = default)
        {
            try
            {
                var payload = new
                {
                    username = _options.Username,
                    password = _options.Password,
                    to,
                    from = _options.Sender,
                    text = message,
                    isFlash = false
                };

                var response = await _httpClient.PostAsJsonAsync("SendSMS", payload, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonSerializer.Deserialize<MeliPayamakResponse>(content);

                return result?.Value == "1" || result?.RetStatus == 1
                    ? new SmsResult(true, result.StrRetStatus)
                    : new SmsResult(false, Error: result?.StrRetStatus);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "MeliPayamak send failed to {To}", to);
                return new SmsResult(false, Error: ex.Message);
            }
        }

        public async Task<SmsResult> SendOtpAsync(string to, string token, string? template = null, CancellationToken cancellationToken = default)
        {
            // MeliPayamak از پترن مشابه استفاده می‌کند
            var message = $"کد تایید شما: {token}";
            return await SendAsync(to, message, cancellationToken);
        }

        public async Task<IEnumerable<SmsResult>> SendBulkAsync(
            IEnumerable<(string To, string Message)> messages,
            CancellationToken cancellationToken = default)
        {
            var tasks = messages.Select(m => SendAsync(m.To, m.Message, cancellationToken));
            return await Task.WhenAll(tasks);
        }

        private record MeliPayamakResponse(string? Value, int RetStatus, string? StrRetStatus);
    }

}
