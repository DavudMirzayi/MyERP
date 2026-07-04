using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyERP.Infrastructure.Shared.Notifications.Email;
using System.Net.Http.Json;
using System.Text.Json;

namespace MyERP.Infrastructure.Shared.Notifications.Sms.Providers
{

    public sealed class FarazSmsProvider : ISmsProvider
    {
        private readonly HttpClient _httpClient;
        private readonly SmsOptions _options;
        private readonly ILogger<FarazSmsProvider> _logger;

        public string ProviderName => "FarazSms";

        public FarazSmsProvider(HttpClient httpClient, IOptions<SmsOptions> options, ILogger<FarazSmsProvider> logger)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;
            _httpClient.BaseAddress = new Uri("https://ippanel.com/api/select");
            _httpClient.DefaultRequestHeaders.Add("apikey", _options.ApiKey);
        }

        public async Task<SmsResult> SendAsync(string to, string message, CancellationToken cancellationToken = default)
        {
            try
            {
                var payload = new
                {
                    op = "send",
                    uname = _options.Username,
                    pass = _options.Password,
                    from = _options.Sender,
                    to = new[] { to },
                    msg = message
                };

                var response = await _httpClient.PostAsJsonAsync("", payload, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonSerializer.Deserialize<FarazSmsResponse>(content);

                return result?.Status == 0
                    ? new SmsResult(true, result.Data?.Bid)
                    : new SmsResult(false, Error: result?.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "FarazSms send failed to {To}", to);
                return new SmsResult(false, Error: ex.Message);
            }
        }

        public async Task<SmsResult> SendOtpAsync(string to, string token, string? template = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var payload = new
                {
                    op = "pattern",
                    uname = _options.Username,
                    pass = _options.Password,
                    fromNum = _options.Sender,
                    toNum = to,
                    patternCode = template ?? _options.OtpTemplate,
                    inputData = new[] { new { token } }
                };

                var response = await _httpClient.PostAsJsonAsync("", payload, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonSerializer.Deserialize<FarazSmsResponse>(content);

                return result?.Status == 0
                    ? new SmsResult(true)
                    : new SmsResult(false, Error: result?.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "FarazSms OTP failed to {To}", to);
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

        private record FarazSmsResponse(int Status, string? Message, FarazSmsData? Data);
        private record FarazSmsData(string? Bid);
    }

}
