using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Net.Mail;
using System.Net;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace donation_platform
{
    public partial class ForgotPassword : Form
    {
        public ForgotPassword()
        {
            InitializeComponent();
        }


        public void SendOtpEmail(string recipientEmail, string otp)
        {
            try
            {
                MailMessage mail = new MailMessage();
                SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com"); // Example for Gmail

                mail.From = new MailAddress("malulekelucas04@gmail.com");
                mail.To.Add(recipientEmail);
                mail.Subject = "Your Password Reset OTP";
                mail.Body = $"Your One-Time Password (OTP) for password reset is: **{otp}**. This code is valid for 5 minutes.";

                SmtpServer.Port = 587;
                SmtpServer.Credentials = new NetworkCredential("malulekelucas04@gmail.com", "bnce dfls enan dzfu"); // Use an App Password for security
                SmtpServer.EnableSsl = true;

                SmtpServer.Send(mail);
                MessageBox.Show("OTP has been sent to your email address.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to send email: {ex.Message}");
            }
        }

        private void sendResetCode_btn1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Verification code sent to your email");
  
            ForgotPassword validation = new ForgotPassword();

            validation.Show();
            this.Hide(); 
        }

    }
}
