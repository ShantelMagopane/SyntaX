using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace donation_platform
{
    public partial class verifyCode : Form
    {
        private string userEmail;

        public verifyCode(string Email)
        {
            InitializeComponent();
            this.userEmail = Email;
        }

        private void verify_btn1_Click(object sender, EventArgs e)
        {

            //if (txtcode.Text == "1234")
            //{
            //    MessageBox.Show("Code verified.");


            //    passwordResetMainPage reset = new passwordResetMainPage();
            //    reset.Show();
            //    this.Hide();
            //}
            //else
            //{
            //    MessageBox.Show("Invalid code. Try again.");
            //}
            string enteredOtp = txtcode.Text.Trim();
            OTPmanager otpManager = new OTPmanager();
            if (otpManager.ValidateOtp(userEmail, enteredOtp))
            {
                // Disable the button to prevent multiple clicks
                verify_btn1.Enabled = false;

                // Redirect to Change Password form
                passwordResetMainPage newPass = new passwordResetMainPage(userEmail);
                this.Hide(); // Hide the OTP form
                newPass.ShowDialog();
                this.Close(); // Close OTP form after password change
            }
            //if (otpManager.ValidateOtp(userEmail, enteredOtp))
            //{
            //    passwordResetMainPage newPass = new passwordResetMainPage();
            //    verify_btn1.Enabled = false; // Disable the verify button

            //    MessageBox.Show("OTP verified successfully");
            //}
            else
            {
                MessageBox.Show("Invalid or expired OTP. Please try again.");
            }

        }

        private void verifyCode_Load(object sender, EventArgs e)
        {

        }

        private void resend_linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            resetPassword resetPassword = new resetPassword();
            resetPassword.Show();
        }
    }
}
