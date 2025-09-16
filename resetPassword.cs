using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace donation_platform
{
    public partial class resetPassword : Form
    {
        private string userEmail; 
        public resetPassword(/*string Email*/)
        {
            InitializeComponent();
            //userEmail = Email;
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

        private void sendVerifyCode_btn1_Click(object sender, EventArgs e)
        {
            string email = email_txtBx1.Text.Trim();

           
          
            using (SqlConnection myConnection = new SqlConnection(Global.connectionDBS))
            {
                string query = @"
            SELECT COUNT(*) 
            FROM (
                SELECT Email_Address FROM dbo.Charity WHERE Email_Address = @Email
                UNION 
                SELECT Email_Address FROM dbo.Donors WHERE Email_Address = @Email
            ) AS Combined";

                SqlCommand cmd = new SqlCommand(query, myConnection);
                cmd.Parameters.AddWithValue("@Email", email);

                myConnection.Open();
                int userExists = (int)cmd.ExecuteScalar();

                if (userExists > 0)
                {
                    // Generate and store OTP
                    OTPmanager otpManager = new OTPmanager();
                    string otp = otpManager.GenerateAndStoreOtp(email);

                    // Send OTP via email
                    SendOtpEmail(email, otp);

                    // Open the OTP verification form
                    verifyCode otpForm = new verifyCode(email);
                    otpForm.ShowDialog();
                }
                else if (email_txtBx1.Text == "")
                {
                    MessageBox.Show("Please provide an email");
                }
                else
                {
                    MessageBox.Show("Email address not found in our system.");
                }

                
            }
        }

        private void resetPassword_Load(object sender, EventArgs e)
        {

        }

        private void email_txtBx1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
