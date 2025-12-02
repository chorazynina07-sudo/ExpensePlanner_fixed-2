using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace ExpensePlanner.Services
{
    public class TwilioSmsSender : ISmsSender
    {
        private readonly TwilioSettings _settings;

        public TwilioSmsSender(IOptions<TwilioSettings> settings)
        {
            _settings = settings.Value;
            TwilioClient.Init(_settings.AccountSid, _settings.AuthToken);
        }

        public async Task SendSmsAsync(string number, string message)
        {
            await MessageResource.CreateAsync(
                body: message,
                from: new Twilio.Types.PhoneNumber(_settings.FromNumber),
                to: new Twilio.Types.PhoneNumber(number)
            );
        }
    }
}
