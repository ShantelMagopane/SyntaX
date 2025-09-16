namespace donation_platform
{
    partial class verifyCode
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
            this.verify_label2 = new System.Windows.Forms.Label();
            this.txtcode = new System.Windows.Forms.TextBox();
            this.verify_btn1 = new System.Windows.Forms.Button();
            this.resend_linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS UI Gothic", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(86)))), ((int)(((byte)(174)))));
            this.label1.Location = new System.Drawing.Point(134, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(194, 34);
            this.label1.TabIndex = 17;
            this.label1.Text = "Verify Code";
            // 
            // verify_label2
            // 
            this.verify_label2.AutoSize = true;
            this.verify_label2.ForeColor = System.Drawing.Color.Black;
            this.verify_label2.Location = new System.Drawing.Point(173, 82);
            this.verify_label2.Name = "verify_label2";
            this.verify_label2.Size = new System.Drawing.Size(109, 16);
            this.verify_label2.TabIndex = 18;
            this.verify_label2.Text = "Verificaion Code:";
            // 
            // txtcode
            // 
            this.txtcode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(231)))), ((int)(((byte)(233)))));
            this.txtcode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtcode.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcode.Location = new System.Drawing.Point(48, 118);
            this.txtcode.Multiline = true;
            this.txtcode.Name = "txtcode";
            this.txtcode.Size = new System.Drawing.Size(386, 28);
            this.txtcode.TabIndex = 19;
            // 
            // verify_btn1
            // 
            this.verify_btn1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(86)))), ((int)(((byte)(174)))));
            this.verify_btn1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.verify_btn1.FlatAppearance.BorderSize = 0;
            this.verify_btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.verify_btn1.ForeColor = System.Drawing.Color.White;
            this.verify_btn1.Location = new System.Drawing.Point(114, 178);
            this.verify_btn1.Name = "verify_btn1";
            this.verify_btn1.Size = new System.Drawing.Size(214, 35);
            this.verify_btn1.TabIndex = 25;
            this.verify_btn1.Text = "VERIFY";
            this.verify_btn1.UseVisualStyleBackColor = false;
            this.verify_btn1.Click += new System.EventHandler(this.verify_btn1_Click);
            // 
            // resend_linkLabel1
            // 
            this.resend_linkLabel1.AutoSize = true;
            this.resend_linkLabel1.Location = new System.Drawing.Point(111, 244);
            this.resend_linkLabel1.Name = "resend_linkLabel1";
            this.resend_linkLabel1.Size = new System.Drawing.Size(217, 16);
            this.resend_linkLabel1.TabIndex = 34;
            this.resend_linkLabel1.TabStop = true;
            this.resend_linkLabel1.Text = "Did not recieve one? Resend Code";
            this.resend_linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.resend_linkLabel1_LinkClicked);
            // 
            // verifyCode
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(471, 303);
            this.Controls.Add(this.resend_linkLabel1);
            this.Controls.Add(this.verify_btn1);
            this.Controls.Add(this.txtcode);
            this.Controls.Add(this.verify_label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "verifyCode";
            this.Text = "verifyCode";
            this.Load += new System.EventHandler(this.verifyCode_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label verify_label2;
        private System.Windows.Forms.TextBox txtcode;
        private System.Windows.Forms.Button verify_btn1;
        private System.Windows.Forms.LinkLabel resend_linkLabel1;
    }
}