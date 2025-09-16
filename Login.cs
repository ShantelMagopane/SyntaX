using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace donation_platform
{
    public partial class Login : Form
    {
        public Login()

        {
            InitializeComponent();

            password_txtBx2.PasswordChar = '•';
            
            CheckbxShowPas.Checked = false;
        }
        private void Login_Load(object sender, EventArgs e)
        {
           

        }

        private void resgister_btn2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Register register = new Register();

            
        }

        private void logi_btn1_Click(object sender, EventArgs e)
        {
            try
            {
                string email = email_txtBx1.Text.Trim();
                string password = password_txtBx2.Text.Trim();
                string accountType = role_cmbBx1.Text.Trim(); // ComboBox for "Charity" / "Donor"

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(accountType))
                {
                    MessageBox.Show("Please fill in all fields.");
                    return;
                }

                using (SqlConnection myConnection = new SqlConnection(Global.connectionDBS))
                {
                    string query = "";

                    if (accountType == "Charity")
                    {
                        query = @"SELECT Name FROM dbo.Charity 
                          WHERE Email_Address = @Email AND Password = @Password";
                    }
                    else if (accountType == "Donor")
                    {
                        query = @"SELECT Name FROM dbo.Donors 
                          WHERE Email_Address = @Email AND Password = @Password";
                    }
                    else
                    {
                        MessageBox.Show("Invalid account type selected.");
                        return;
                    }

                    SqlCommand cmd = new SqlCommand(query, myConnection);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);

                    myConnection.Open();
                    object result = cmd.ExecuteScalar();
                    myConnection.Close();

                    if (result != null)
                    {
                        string personName = result.ToString();
                        MessageBox.Show("Login successful! Welcome " + personName);

                        // ✅ TODO: redirect to next form/dashboard
                    }
                    else
                    {
                        MessageBox.Show("Invalid email or password.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void email_txtBx1_TextChanged(object sender, EventArgs e)
        {

        }

        private void CheckbxShowPas_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckbxShowPas.Checked)
            {
                // Show plain text
                
                password_txtBx2.PasswordChar = '\0';
            }
            else
            {
                // Hide with bullet character
                password_txtBx2.PasswordChar = '•';
                
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Hide the login form
            this.Hide();

            // Open the Forgot Password form
            resetPassword forgot = new resetPassword();
            forgot.Show();
        }
    }
}
