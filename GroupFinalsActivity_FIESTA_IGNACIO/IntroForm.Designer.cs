namespace GroupFinalsActivity_FIESTA_IGNACIO
{
    partial class IntroForm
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
            btnGuest = new Button();
            btnLogin = new Button();
            panel1 = new Panel();
            crownGroupBox2 = new ReaLTaiizor.Controls.CrownGroupBox();
            crownGroupBox1 = new ReaLTaiizor.Controls.CrownGroupBox();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnGuest
            // 
            btnGuest.Location = new Point(62, 158);
            btnGuest.Margin = new Padding(3, 2, 3, 2);
            btnGuest.Name = "btnGuest";
            btnGuest.Size = new Size(207, 39);
            btnGuest.TabIndex = 0;
            btnGuest.Text = "Guest";
            btnGuest.UseVisualStyleBackColor = true;
            btnGuest.Click += button1_Click;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(62, 229);
            btnLogin.Margin = new Padding(3, 2, 3, 2);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(207, 39);
            btnLogin.TabIndex = 1;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightCoral;
            panel1.Controls.Add(crownGroupBox2);
            panel1.Controls.Add(crownGroupBox1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(1, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(330, 137);
            panel1.TabIndex = 12;
            // 
            // crownGroupBox2
            // 
            crownGroupBox2.BorderColor = Color.FromArgb(51, 51, 51);
            crownGroupBox2.Location = new Point(0, 0);
            crownGroupBox2.Name = "crownGroupBox2";
            crownGroupBox2.Size = new Size(330, 28);
            crownGroupBox2.TabIndex = 14;
            crownGroupBox2.TabStop = false;
            // 
            // crownGroupBox1
            // 
            crownGroupBox1.BorderColor = Color.FromArgb(51, 51, 51);
            crownGroupBox1.Location = new Point(0, 111);
            crownGroupBox1.Name = "crownGroupBox1";
            crownGroupBox1.Size = new Size(330, 86);
            crownGroupBox1.TabIndex = 13;
            crownGroupBox1.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.recipe_manager_logo;
            pictureBox1.InitialImage = Properties.Resources.recipe_manager_logo;
            pictureBox1.Location = new Point(0, 47);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(327, 44);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // IntroForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(334, 340);
            Controls.Add(panel1);
            Controls.Add(btnLogin);
            Controls.Add(btnGuest);
            Margin = new Padding(3, 2, 3, 2);
            Name = "IntroForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IntroForm";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnGuest;
        private Button btnLogin;
        private Panel panel1;
        private PictureBox pictureBox1;
        private ReaLTaiizor.Controls.CrownGroupBox crownGroupBox2;
        private ReaLTaiizor.Controls.CrownGroupBox crownGroupBox1;
    }
}