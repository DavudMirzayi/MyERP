using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyERP.Infrastructure.Shared.Notifications.Email;
using System.Text.Json;

namespace MyERP.Infrastructure.Shared.Notifications.Sms.Providers
{

    public sealed class KavenegarSmsProvider : ISmsProvider
    {
        private readonly HttpClient _httpClient;
        private readonly SmsOptions _options;
        private readonly ILogger<KavenegarSmsProvider> _logger;

        public string ProviderName => "Kavenegar";

        public KavenegarSmsProvider(HttpClient httpClient, IOptions<SmsOptions> options, ILogger<KavenegarSmsProvider> logger)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;
            _httpClient.BaseAddress = new Uri($"https://api.kavenegar.com/v1/{_options.ApiKey}/");
        }

        public async Task<SmsResult> SendAsync(string to, string message, CancellationToken cancellationToken = default)
        {
            try
            {
                var url = $"sms/send.json?receptor={Uri.EscapeDataString(to)}&message={Uri.EscapeDataString(message)}&sender={_options.Sender}";
                var response = await _httpClient.GetAsync(url, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonSerializer.Deserialize<KavenegarResponse>(content);

                return result?.Return?.Status == 200
                    ? new SmsResult(true, result.Entries?.FirstOrDefault()?.Messageid.ToString())
                    : new SmsResult(false, Error: result?.Return?.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kavenegar send failed to {To}", to);
                return new SmsResult(false, Error: ex.Message);
            }
        }

        public async Task<SmsResult> SendOtpAsync(string to, string token, string? template = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var tmpl = template ?? _options.OtpTemplate;
                var url = $"verify/lookup.json?receptor={Uri.EscapeDataString(to)}&token={Uri.EscapeDataString(token)}&template={tmpl}";
                var response = await _httpClient.GetAsync(url, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonSerializer.Deserialize<KavenegarResponse>(content);

                return result?.Return?.Status == 200
                    ? new SmsResult(true)
                    : new SmsResult(false, Error: result?.Return?.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kavenegar OTP failed to {To}", to);
                return new SmsResult(false, Error: ex.Message);
            }
        }

        public async Task<IEnumerable<SmsResult>> SendBulkAsync(
            IEnumerable<(string To, string Message)> messages,
            CancellationToken cancellationToken = default)
        {
            var tasks = messages.Select(m => SendAsync(m.To, m.Message, cancellationToken));
            return await Task.WhenAll(tasks);
        }

        // مدل پاسخ Kavenegar
        private record KavenegarResponse(KavenegarReturn? Return, List<KavenegarEntry>? Entries);
        private record KavenegarReturn(int Status, string? Message);
        private record KavenegarEntry(long Messageid, string? Status);
    }

}
