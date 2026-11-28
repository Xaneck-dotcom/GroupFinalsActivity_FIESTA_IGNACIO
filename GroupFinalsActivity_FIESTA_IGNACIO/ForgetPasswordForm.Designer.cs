namespace GroupFinalsActivity_FIESTA_IGNACIO
{
    partial class frmForgetPassword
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
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btn_Change_Password = new Button();
            btn_return = new Button();
            label2 = new Label();
            label1 = new Label();
            panel1 = new Panel();
            crownGroupBox2 = new ReaLTaiizor.Controls.CrownGroupBox();
            pbxLogo = new PictureBox();
            crownGroupBox1 = new ReaLTaiizor.Controls.CrownGroupBox();
            txtConfirm_Password = new TextBox();
            label3 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbxLogo).BeginInit();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(237, 167);
            txtUsername.Margin = new Padding(3, 2, 3, 2);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(279, 23);
            txtUsername.TabIndex = 15;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(237, 251);
            txtPassword.Margin = new Padding(3, 2, 3, 2);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(285, 23);
            txtPassword.TabIndex = 16;
            // 
            // btn_Change_Password
            // 
            btn_Change_Password.Location = new Point(231, 297);
            btn_Change_Password.Margin = new Padding(3, 2, 3, 2);
            btn_Change_Password.Name = "btn_Change_Password";
            btn_Change_Password.Size = new Size(174, 45);
            btn_Change_Password.TabIndex = 21;
            btn_Change_Password.Text = "Change Password";
            btn_Change_Password.UseVisualStyleBackColor = true;
            // 
            // btn_return
            // 
            btn_return.Location = new Point(434, 297);
            btn_return.Margin = new Padding(3, 2, 3, 2);
            btn_return.Name = "btn_return";
            btn_return.Size = new Size(82, 45);
            btn_return.TabIndex = 22;
            btn_return.Text = "Return";
            btn_return.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(144, 170);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 23;
            label2.Text = "Username:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(144, 254);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 24;
            label1.Text = "Password:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightCoral;
            panel1.Controls.Add(crownGroupBox2);
            panel1.Controls.Add(pbxLogo);
            panel1.Controls.Add(crownGroupBox1);
            panel1.Location = new Point(187, 11);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(342, 139);
            panel1.TabIndex = 25;
            // 
            // crownGroupBox2
            // 
            crownGroupBox2.BorderColor = Color.FromArgb(51, 51, 51);
            crownGroupBox2.Location = new Point(-186, -3);
            crownGroupBox2.Name = "crownGroupBox2";
            crownGroupBox2.Size = new Size(735, 28);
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
            crownGroupBox1.Location = new Point(-186, 108);
            crownGroupBox1.Name = "crownGroupBox1";
            crownGroupBox1.Size = new Size(735, 86);
            crownGroupBox1.TabIndex = 22;
            crownGroupBox1.TabStop = false;
            // 
            // txtConfirm_Password
            // 
            txtConfirm_Password.Location = new Point(237, 210);
            txtConfirm_Password.Margin = new Padding(3, 2, 3, 2);
            txtConfirm_Password.Name = "txtConfirm_Password";
            txtConfirm_Password.Size = new Size(285, 23);
            txtConfirm_Password.TabIndex = 26;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(97, 213);
            label3.Name = "label3";
            label3.Size = new Size(107, 15);
            label3.TabIndex = 27;
            label3.Text = "Confirm Password:";
            // 
            // frmForgetPassword
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(735, 402);
            Controls.Add(label3);
            Controls.Add(txtConfirm_Password);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(btn_return);
            Controls.Add(btn_Change_Password);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Name = "frmForgetPassword";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Forget Password?";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbxLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btn_Change_Password;
        private Button btn_return;
        private Label label2;
        private Label label1;
        private Panel panel1;
        private ReaLTaiizor.Controls.CrownGroupBox crownGroupBox2;
        private PictureBox pbxLogo;
        private ReaLTaiizor.Controls.CrownGroupBox crownGroupBox1;
        private TextBox txtConfirm_Password;
        private Label label3;
    }
}