namespace GroupFinalsActivity_FIESTA_IGNACIO
{
    partial class LoginForm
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
            panel1 = new Panel();
            crownGroupBox2 = new ReaLTaiizor.Controls.CrownGroupBox();
            pbxLogo = new PictureBox();
            crownGroupBox1 = new ReaLTaiizor.Controls.CrownGroupBox();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btn_return = new Button();
            label1 = new Label();
            label2 = new Label();
            lbl_password_forget = new Label();
            btn_login = new Button();
            lblClick_Here = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbxLogo).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightCoral;
            panel1.Controls.Add(crownGroupBox2);
            panel1.Controls.Add(pbxLogo);
            panel1.Controls.Add(crownGroupBox1);
            panel1.Location = new Point(0, 1);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(342, 139);
            panel1.TabIndex = 13;
            // 
            // crownGroupBox2
            // 
            crownGroupBox2.BorderColor = Color.FromArgb(51, 51, 51);
            crownGroupBox2.Location = new Point(3, -3);
            crownGroupBox2.Name = "crownGroupBox2";
            crownGroupBox2.Size = new Size(342, 28);
            crownGroupBox2.TabIndex = 23;
            crownGroupBox2.TabStop = false;
            // 
            // pbxLogo
            // 
            pbxLogo.Image = Properties.Resources.recipe_manager_logo;
            pbxLogo.InitialImage = Properties.Resources.recipe_manager_logo;
            pbxLogo.Location = new Point(0, 44);
            pbxLogo.Name = "pbxLogo";
            pbxLogo.Size = new Size(342, 44);
            pbxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbxLogo.TabIndex = 21;
            pbxLogo.TabStop = false;
            // 
            // crownGroupBox1
            // 
            crownGroupBox1.BorderColor = Color.FromArgb(51, 51, 51);
            crownGroupBox1.Location = new Point(3, 108);
            crownGroupBox1.Name = "crownGroupBox1";
            crownGroupBox1.Size = new Size(342, 86);
            crownGroupBox1.TabIndex = 22;
            crownGroupBox1.TabStop = false;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(66, 166);
            txtUsername.Margin = new Padding(3, 2, 3, 2);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(210, 23);
            txtUsername.TabIndex = 14;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(66, 211);
            txtPassword.Margin = new Padding(3, 2, 3, 2);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(210, 23);
            txtPassword.TabIndex = 15;
            // 
            // btn_return
            // 
            btn_return.Location = new Point(180, 291);
            btn_return.Margin = new Padding(3, 2, 3, 2);
            btn_return.Name = "btn_return";
            btn_return.Size = new Size(82, 22);
            btn_return.TabIndex = 16;
            btn_return.Text = "Return";
            btn_return.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(66, 194);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 17;
            label1.Text = "Password:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(66, 149);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 18;
            label2.Text = "Username:";
            // 
            // lbl_password_forget
            // 
            lbl_password_forget.AutoSize = true;
            lbl_password_forget.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_password_forget.Location = new Point(81, 248);
            lbl_password_forget.Name = "lbl_password_forget";
            lbl_password_forget.Size = new Size(107, 15);
            lbl_password_forget.TabIndex = 19;
            lbl_password_forget.Text = "Forget Password? ";
            // 
            // btn_login
            // 
            btn_login.Location = new Point(81, 291);
            btn_login.Margin = new Padding(3, 2, 3, 2);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(82, 22);
            btn_login.TabIndex = 20;
            btn_login.Text = "Login";
            btn_login.UseVisualStyleBackColor = true;
            // 
            // lblClick_Here
            // 
            lblClick_Here.AutoSize = true;
            lblClick_Here.Cursor = Cursors.Hand;
            lblClick_Here.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblClick_Here.ForeColor = SystemColors.HotTrack;
            lblClick_Here.Location = new Point(194, 248);
            lblClick_Here.Name = "lblClick_Here";
            lblClick_Here.Size = new Size(68, 15);
            lblClick_Here.TabIndex = 21;
            lblClick_Here.Text = "Click Here!";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(342, 340);
            Controls.Add(lblClick_Here);
            Controls.Add(btn_login);
            Controls.Add(lbl_password_forget);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btn_return);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(panel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LoginForm";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbxLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btn_return;
        private Label label1;
        private Label label2;
        private Label lbl_password_forget;
        private Button btn_login;
        private ReaLTaiizor.Controls.CrownGroupBox crownGroupBox2;
        private PictureBox pbxLogo;
        private ReaLTaiizor.Controls.CrownGroupBox crownGroupBox1;
        private Label lblClick_Here;
    }
}