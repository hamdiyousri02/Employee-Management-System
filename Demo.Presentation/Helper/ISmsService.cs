using Demo.Presentation.Utilities;
using Twilio.Rest.Api.V2010.Account;

namespace Demo.Presentation.Helper
{
    public interface ISmsService 
    {
        Task<MessageResource> SendSms(SmsMessage smsMessage);
    }
}
