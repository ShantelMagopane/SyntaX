using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace donation_platform
{
    public class OTPmanager
    {
        private static Dictionary<string, (string Otp, DateTime ExpiryTime)> _otpStore = new Dictionary<string, (string, DateTime)>();

        public string GenerateAndStoreOtp(string email)
        {
            // Generate a random 6-digit number
            Random random = new Random();
            string otp = random.Next(100000, 999999).ToString();

            // Set OTP expiry time (e.g., 5 minutes from now)
            DateTime expiryTime = DateTime.Now.AddMinutes(5);

            // Store the OTP and its expiry time with the email as key
            _otpStore[email] = (otp, expiryTime);

            return otp;
        }

        public bool ValidateOtp(string email, string otp)
        {
            if (_otpStore.ContainsKey(email))
            {
                var storedOtpData = _otpStore[email];
                // Check if OTP matches and has not expired
                if (storedOtpData.Otp == otp && DateTime.Now <= storedOtpData.ExpiryTime)
                {
                    // Clear the OTP after successful validation to prevent reuse
                    _otpStore.Remove(email);
                    return true;
                }
            }
            return false;
        }
    }
}
