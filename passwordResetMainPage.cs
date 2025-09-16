using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace donation_platform
{
    public partial class passwordResetMainPage : Form
    {
        private string userEmail;
        public passwordResetMainPage(string Email)
        {
            InitializeComponent();
            //ChckbxShowPasswrd.PasswordChar = '•';
            //ChckbxShowPasswrd.PasswordChar = '•';
            ChckbxShowPasswrd.Checked = false;

            userEmail = Email;
        }
         
        private void reset_btn1_Click(object sender, EventArgs e)
        {
            //if (txtPassword.Text == txtconfirmPassword.Text && txtPassword.Text != "")
            //{
                
            //    MessageBox.Show("Password updated successfully.");

            //    // Login Form
            //    Login login = new Login();
            //    login.Show();
            //    this.Hide();
            //}
            string newPassword = txtPassword.Text.Trim();
            string confirmPassword = txtconfirmPassword.Text.Trim();

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            if (newPassword.Length < 8 ||
                    !Regex.IsMatch(newPassword, "[A-Z]") ||   // Uppercase
                    !Regex.IsMatch(newPassword, "[a-z]") ||   // Lowercase
                    !Regex.IsMatch(newPassword, "[0-9]") ||   // Number
                    !Regex.IsMatch(newPassword, "[^a-zA-Z0-9]")) // Special character
            {
                MessageBox.Show("Password must be at least 8 characters long and contain an uppercase letter, lowercase letter, number, and special character.");
                return;
            }

            using (SqlConnection myConnection = new SqlConnection(Global.connectionDBS))
            {
                myConnection.Open();

                // Try updating Charity table
                string query = @"UPDATE dbo.Charity SET Password = @Password WHERE Email_Address = @Email";

                SqlCommand cmd = new SqlCommand(query, myConnection);
                cmd.Parameters.AddWithValue("@Password", newPassword);
                cmd.Parameters.AddWithValue("@Email", userEmail);

                int rowsAffected = cmd.ExecuteNonQuery();

                // If no rows updated in Charity, try Donors
                if (rowsAffected == 0)
                {
                    query = @"UPDATE dbo.Donors SET Password = @Password WHERE Email_Address = @Email";
                    cmd = new SqlCommand(query, myConnection);
                    cmd.Parameters.AddWithValue("@Password", newPassword);
                    cmd.Parameters.AddWithValue("@Email", userEmail);
                    rowsAffected = cmd.ExecuteNonQuery();
                }

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Password has been successfully reset.");
                    this.Close();

                    Login login = new Login();
                    login.Show();

                }
                else
                {
                    MessageBox.Show("Error: Email not found. Password not reset.");
                }
            }

        }

        private void passwordResetMainPage_Load(object sender, EventArgs e)
        {

        }

        private void ChckbxShowPasswrd_CheckedChanged(object sender, EventArgs e)
        {
            if (ChckbxShowPasswrd.Checked)
            {
                // Show the password
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                // Hide the password
                txtPassword.UseSystemPasswordChar = true;
            }
        }
    }
}
