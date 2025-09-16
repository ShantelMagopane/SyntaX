namespace donation_platform
{
    partial class passwordResetMainPage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtconfirmPassword = new System.Windows.Forms.TextBox();
            this.reset_btn1 = new System.Windows.Forms.Button();
            this.ChckbxShowPasswrd = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS UI Gothic", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(86)))), ((int)(((byte)(174)))));
            this.label1.Location = new System.Drawing.Point(103, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(259, 34);
            this.label1.TabIndex = 17;
            this.label1.Text = "Password Reset";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(106, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 16);
            this.label2.TabIndex = 18;
            this.label2.Text = "New Password";
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(231)))), ((int)(((byte)(233)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.Location = new System.Drawing.Point(109, 107);
            this.txtPassword.Multiline = true;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(253, 28);
            this.txtPassword.TabIndex = 19;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(106, 156);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 16);
            this.label3.TabIndex = 20;
            this.label3.Text = "Confirm password";
            // 
            // txtconfirmPassword
            // 
            this.txtconfirmPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(231)))), ((int)(((byte)(233)))));
            this.txtconfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtconfirmPassword.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtconfirmPassword.Location = new System.Drawing.Point(109, 186);
            this.txtconfirmPassword.Multiline = true;
            this.txtconfirmPassword.Name = "txtconfirmPassword";
            this.txtconfirmPassword.Size = new System.Drawing.Size(253, 28);
            this.txtconfirmPassword.TabIndex = 21;
            // 
            // reset_btn1
            // 
            this.reset_btn1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(86)))), ((int)(((byte)(174)))));
            this.reset_btn1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.reset_btn1.FlatAppearance.BorderSize = 0;
            this.reset_btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.reset_btn1.ForeColor = System.Drawing.Color.White;
            this.reset_btn1.Location = new System.Drawing.Point(130, 256);
            this.reset_btn1.Name = "reset_btn1";
            this.reset_btn1.Size = new System.Drawing.Size(216, 35);
            this.reset_btn1.TabIndex = 25;
            this.reset_btn1.Text = "RESET PASSWORD";
            this.reset_btn1.UseVisualStyleBackColor = false;
            this.reset_btn1.Click += new System.EventHandler(this.reset_btn1_Click);
            // 
            // ChckbxShowPasswrd
            // 
            this.ChckbxShowPasswrd.AutoSize = true;
            this.ChckbxShowPasswrd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ChckbxShowPasswrd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ChckbxShowPasswrd.ForeColor = System.Drawing.Color.Black;
            this.ChckbxShowPasswrd.Location = new System.Drawing.Point(109, 220);
            this.ChckbxShowPasswrd.Name = "ChckbxShowPasswrd";
            this.ChckbxShowPasswrd.Size = new System.Drawing.Size(121, 20);
            this.ChckbxShowPasswrd.TabIndex = 26;
            this.ChckbxShowPasswrd.Text = "Show Password";
            this.ChckbxShowPasswrd.UseVisualStyleBackColor = true;
            this.ChckbxShowPasswrd.CheckedChanged += new System.EventHandler(this.ChckbxShowPasswrd_CheckedChanged);
            // 
            // passwordResetMainPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(471, 303);
            this.Controls.Add(this.ChckbxShowPasswrd);
            this.Controls.Add(this.reset_btn1);
            this.Controls.Add(this.txtconfirmPassword);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "passwordResetMainPage";
            this.Text = "passwordResetMainPage";
            this.Load += new System.EventHandler(this.passwordResetMainPage_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtconfirmPassword;
        private System.Windows.Forms.Button reset_btn1;
        private System.Windows.Forms.CheckBox ChckbxShowPasswrd;
    }
}