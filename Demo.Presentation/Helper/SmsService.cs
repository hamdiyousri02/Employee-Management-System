using Demo.Presentation.Settings;
using Demo.Presentation.Utilities;
using Microsoft.Extensions.Options;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace Demo.Presentation.Helper
{
    public class SmsService(IOptions<SmsSettings> _options) : ISmsService
    {
        public async Task<MessageResource> SendSms(SmsMessage smsMessage)
        {
            TwilioClient.Init(_options.Value.AccountSid, _options.Value.AuthToken);

            var message = await MessageResource.CreateAsync(
                body: smsMessage.Body,
                from: new Twilio.Types.PhoneNumber(_options.Value.TwilioPhoneNumber),
                to: new Twilio.Types.PhoneNumber(smsMessage.PhoneNumber)
            );

            return message;
        }
    }
}