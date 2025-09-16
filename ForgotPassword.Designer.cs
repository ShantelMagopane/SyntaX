namespace donation_platform
{
    partial class ForgotPassword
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
            this.label7 = new System.Windows.Forms.Label();
            this.txt_reg_email = new System.Windows.Forms.TextBox();
            this.sendResetCode_btn1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS UI Gothic", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(86)))), ((int)(((byte)(174)))));
            this.label1.Location = new System.Drawing.Point(108, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(286, 34);
            this.label1.TabIndex = 17;
            this.label1.Text = "Forgot Password?";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(82, 81);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(142, 16);
            this.label7.TabIndex = 29;
            this.label7.Text = "Enter registered Email:";
            // 
            // txt_reg_email
            // 
            this.txt_reg_email.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(231)))), ((int)(((byte)(233)))));
            this.txt_reg_email.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_reg_email.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_reg_email.Location = new System.Drawing.Point(85, 122);
            this.txt_reg_email.Multiline = true;
            this.txt_reg_email.Name = "txt_reg_email";
            this.txt_reg_email.Size = new System.Drawing.Size(373, 28);
            this.txt_reg_email.TabIndex = 30;
            // 
            // sendResetCode_btn1
            // 
            this.sendResetCode_btn1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(86)))), ((int)(((byte)(174)))));
            this.sendResetCode_btn1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.sendResetCode_btn1.FlatAppearance.BorderSize = 0;
            this.sendResetCode_btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sendResetCode_btn1.ForeColor = System.Drawing.Color.White;
            this.sendResetCode_btn1.Location = new System.Drawing.Point(150, 187);
            this.sendResetCode_btn1.Name = "sendResetCode_btn1";
            this.sendResetCode_btn1.Size = new System.Drawing.Size(216, 35);
            this.sendResetCode_btn1.TabIndex = 31;
            this.sendResetCode_btn1.Text = "SEND RESET CODE";
            this.sendResetCode_btn1.UseVisualStyleBackColor = false;
            this.sendResetCode_btn1.Click += new System.EventHandler(this.sendResetCode_btn1_Click);
            // 
            // ForgotPassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(516, 313);
            this.Controls.Add(this.sendResetCode_btn1);
            this.Controls.Add(this.txt_reg_email);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ForgotPassword";
            this.Text = "ForgotPassword";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txt_reg_email;
        private System.Windows.Forms.Button sendResetCode_btn1;
    }
}