using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;


namespace donation_platform
{
    public partial class Register : Form
    {
        SqlConnection myConnection = new SqlConnection(Global.connectionDBS);
        
       public Register()
        {
            InitializeComponent();
            // Use bullet character for password masking
            txtpassword.PasswordChar = '•';
            txtComPassword.PasswordChar = '•';
            CheckbxShowPas.Checked = false;

            this.Show();

            
 
        }

        private void clear_btn_Load(object sender, EventArgs e)
        {

        }





        private void createAcc_btn1_Click(object sender, EventArgs e)
        {
            try
            {
                string firstName = txtUsername.Text.Trim();
                string email = email_txtBx1.Text.Trim();
                string password = txtpassword.Text.Trim();         // main password field
                string checkPassword = txtComPassword.Text.Trim(); // confirm password field

                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(email) ||
                    string.IsNullOrEmpty(password) || string.IsNullOrEmpty(checkPassword))
                {
                    MessageBox.Show("Please fill in all fields.");
                    return;
                }

                // Lana sicheka i email Domain
                string[] allowedDomains = { "@gmail.com", "@yahoo.com", "@outlook.com" };
                if (!allowedDomains.Any(d => email.EndsWith(d, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("Email domain not allowed. Please use Gmail, Yahoo, or Outlook.");
                    return;
                }

                // bese sicheka ukuthi iqinile yini ipassword
                if (password.Length < 8 ||
                    !Regex.IsMatch(password, "[A-Z]") ||   // Uppercase
                    !Regex.IsMatch(password, "[a-z]") ||   // Lowercase
                    !Regex.IsMatch(password, "[0-9]") ||   // Number
                    !Regex.IsMatch(password, "[^a-zA-Z0-9]")) // Special character
                {
                    MessageBox.Show("Password must be at least 8 characters long and contain an uppercase letter, lowercase letter, number, and special character.");
                    return;
                }

                if (password == checkPassword)
                {
                    string accountType = userType_cmbBx1.Text.Trim();
                    if (string.IsNullOrEmpty(accountType))
                    {
                        MessageBox.Show("Please select an account type.");
                        return;
                    }

                    using (SqlConnection myConnection = new SqlConnection(Global.connectionDBS))
                    {
                        string tableName = "";

                        if (accountType == "Charity")
                        {
                            tableName = "Charity";
                        }
                        else if (accountType == "Donor")
                        {
                            tableName = "Donors";
                        }
                        else
                        {
                            MessageBox.Show("Invalid account type selected.");
                            return;
                        }

                        // Ikhona i email yini? siya checker
                        string checkQuery = $"SELECT COUNT(*) FROM dbo.{tableName} WHERE Email_Address = @Email";
                        SqlCommand checkCmd = new SqlCommand(checkQuery, myConnection);
                        checkCmd.Parameters.AddWithValue("@Email", email);

                        myConnection.Open();
                        int emailExists = (int)checkCmd.ExecuteScalar();
                        myConnection.Close();

                        if (emailExists > 0)
                        {
                            MessageBox.Show("This email is already registered. Please use another email.");
                            return;
                        }

                        // mayingekho siyayi faka
                        string insertQuery = $@"INSERT INTO dbo.{tableName} (Name, Email_Address, Password) 
                                        VALUES (@Name, @Email_Address, @Password)";
                        SqlCommand insertCmd = new SqlCommand(insertQuery, myConnection);
                        insertCmd.Parameters.AddWithValue("@Name", firstName);
                        insertCmd.Parameters.AddWithValue("@Email_Address", email);
                        insertCmd.Parameters.AddWithValue("@Password", password);

                        myConnection.Open();
                        int rows = insertCmd.ExecuteNonQuery();
                        myConnection.Close();

                        if (rows > 0)
                        {
                            MessageBox.Show("Account created successfully");

                            // lana Siyaklerisha!!!!!
                            txtUsername.Clear();
                            email_txtBx1.Clear();
                            txtpassword.Clear();
                            txtComPassword.Clear();
                            userType_cmbBx1.SelectedIndex = -1;
                        }
                        else
                        {
                            MessageBox.Show("No row inserted.");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("The passwords do not match.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void CheckbxShowPas_CheckedChanged(object sender, EventArgs e)
        {
          
            if (CheckbxShowPas.Checked)
            {
                // Show plain text
                txtpassword.PasswordChar = '\0';
                txtComPassword.PasswordChar = '\0';
            }
            else
            {
                // Hide with bullet character
                txtpassword.PasswordChar = '•';
                txtComPassword.PasswordChar = '•';
            }
        }

        private void back_to_login_linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login login = new Login();
            login.Show();

            this.Hide();
        }

        private void clear_btn_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtpassword.Clear();
            email_txtBx1.Clear();
            txtComPassword.Clear();


            txtUsername.Focus();

        }
    }
}
