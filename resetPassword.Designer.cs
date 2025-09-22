namespace donation_platform
{
    partial class resetPassword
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
            this.email_lbl = new System.Windows.Forms.Label();
            this.email_txtBx1 = new System.Windows.Forms.TextBox();
            this.sendVerifyCode_btn1 = new System.Windows.Forms.Button();
            this.next_btn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS UI Gothic", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(86)))), ((int)(((byte)(174)))));
            this.label1.Location = new System.Drawing.Point(89, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(286, 34);
            this.label1.TabIndex = 17;
            this.label1.Text = "Forgot Password?";
            // 
            // email_lbl
            // 
            this.email_lbl.AutoSize = true;
            this.email_lbl.ForeColor = System.Drawing.Color.Black;
            this.email_lbl.Location = new System.Drawing.Point(92, 81);
            this.email_lbl.Name = "email_lbl";
            this.email_lbl.Size = new System.Drawing.Size(95, 16);
            this.email_lbl.TabIndex = 29;
            this.email_lbl.Text = "Email Address";
            // 
            // email_txtBx1
            // 
            this.email_txtBx1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(231)))), ((int)(((byte)(233)))));
            this.email_txtBx1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.email_txtBx1.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email_txtBx1.Location = new System.Drawing.Point(95, 110);
            this.email_txtBx1.Multiline = true;
            this.email_txtBx1.Name = "email_txtBx1";
            this.email_txtBx1.Size = new System.Drawing.Size(280, 28);
            this.email_txtBx1.TabIndex = 30;
            this.email_txtBx1.TextChanged += new System.EventHandler(this.email_txtBx1_TextChanged);
            // 
            // sendVerifyCode_btn1
            // 
            this.sendVerifyCode_btn1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(86)))), ((int)(((byte)(174)))));
            this.sendVerifyCode_btn1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.sendVerifyCode_btn1.FlatAppearance.BorderSize = 0;
            this.sendVerifyCode_btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sendVerifyCode_btn1.ForeColor = System.Drawing.Color.White;
            this.sendVerifyCode_btn1.Location = new System.Drawing.Point(124, 176);
            this.sendVerifyCode_btn1.Name = "sendVerifyCode_btn1";
            this.sendVerifyCode_btn1.Size = new System.Drawing.Size(216, 35);
            this.sendVerifyCode_btn1.TabIndex = 31;
            this.sendVerifyCode_btn1.Text = "SEND VERIFICATION CODE";
            this.sendVerifyCode_btn1.UseVisualStyleBackColor = false;
            this.sendVerifyCode_btn1.Click += new System.EventHandler(this.sendVerifyCode_btn1_Click);
            // 
            // next_btn
            // 
            this.next_btn.BackColor = System.Drawing.Color.White;
            this.next_btn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.next_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.next_btn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(86)))), ((int)(((byte)(174)))));
            this.next_btn.Location = new System.Drawing.Point(124, 217);
            this.next_btn.Name = "next_btn";
            this.next_btn.Size = new System.Drawing.Size(216, 35);
            this.next_btn.TabIndex = 32;
            this.next_btn.Text = "NEXT";
            this.next_btn.UseVisualStyleBackColor = false;
            // 
            // resetPassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(471, 303);
            this.Controls.Add(this.next_btn);
            this.Controls.Add(this.sendVerifyCode_btn1);
            this.Controls.Add(this.email_txtBx1);
            this.Controls.Add(this.email_lbl);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "resetPassword";
            this.Text = "resetPassword";
            this.Load += new System.EventHandler(this.resetPassword_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label email_lbl;
        private System.Windows.Forms.TextBox email_txtBx1;
        private System.Windows.Forms.Button sendVerifyCode_btn1;
        private System.Windows.Forms.Button next_btn;
    }
}