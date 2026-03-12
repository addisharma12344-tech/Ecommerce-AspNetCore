using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace Ecomm_Project_112.Utility
{
    public class NotificationService
    {
        private readonly TwillioSettings _twillioSettings;
        public NotificationService(IOptions <TwillioSettings> twilioOptions)
        {
            _twillioSettings = twilioOptions.Value;
        }
        public void SendLoginOTP(string userMobile, string otp)
        {
            try
            {
                var message = MessageResource.Create(
                  body: $"ADMIN ALERT: Your Login OTP is {otp}. Do not share this with anyone.",
                  from: new PhoneNumber(_twillioSettings.FromNumber),
                  to: new PhoneNumber(userMobile)
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine("Twilio Error: " + ex.Message);
            }
        }
    }
}

