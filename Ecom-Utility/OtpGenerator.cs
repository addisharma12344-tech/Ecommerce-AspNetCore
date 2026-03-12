using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_112.Utility
{
    public class OtpGenerator
    {
        public static string GenerateOtp(int length = 6)
        {
            var random = new byte[length];
            using (var rng = new System.Security.Cryptography.RNGCryptoServiceProvider())
            {
                rng.GetBytes(random);
            }
            var otp = "";
            foreach (var byteValue in random)
            {
                otp += (byteValue % 10);   // each digit 0to9
            }

            return otp;
        }
    }
}
