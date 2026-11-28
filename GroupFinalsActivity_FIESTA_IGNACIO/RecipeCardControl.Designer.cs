namespace GroupFinalsActivity_FIESTA_IGNACIO
{
    partial class RecipeCardControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pbx_recipe_img = new PictureBox();
            lbl_recipe_name = new Label();
            lbl_serving = new Label();
            lbl_author_name = new Label();
            lbl_prep_time = new Label();
            lbl_category = new Label();
            lbl_difficulty = new Label();
            flow_diet_tag = new FlowLayoutPanel();
            lbl_cuisine = new Label();
            ((System.ComponentModel.ISupportInitialize)pbx_recipe_img).BeginInit();
            flow_diet_tag.SuspendLayout();
            SuspendLayout();
            // 
            // pbx_recipe_img
            // 
            pbx_recipe_img.BackColor = SystemColors.ControlDarkDark;
            pbx_recipe_img.Location = new Point(10, 11);
            pbx_recipe_img.Name = "pbx_recipe_img";
            pbx_recipe_img.Size = new Size(280, 157);
            pbx_recipe_img.SizeMode = PictureBoxSizeMode.StretchImage;
            pbx_recipe_img.TabIndex = 20;
            pbx_recipe_img.TabStop = false;
            // 
            // lbl_recipe_name
            // 
            lbl_recipe_name.AutoSize = true;
            lbl_recipe_name.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_recipe_name.Location = new Point(10, 171);
            lbl_recipe_name.Name = "lbl_recipe_name";
            lbl_recipe_name.Size = new Size(137, 28);
            lbl_recipe_name.TabIndex = 21;
            lbl_recipe_name.Text = "Recipe Name";
            // 
            // lbl_serving
            // 
            lbl_serving.AutoSize = true;
            lbl_serving.Location = new Point(13, 315);
            lbl_serving.Name = "lbl_serving";
            lbl_serving.Size = new Size(67, 20);
            lbl_serving.TabIndex = 33;
            lbl_serving.Text = "Servings:";
            lbl_serving.Click += lbl_serving_Click;
            // 
            // lbl_author_name
            // 
            lbl_author_name.AutoSize = true;
            lbl_author_name.Location = new Point(13, 209);
            lbl_author_name.Name = "lbl_author_name";
            lbl_author_name.Size = new Size(70, 20);
            lbl_author_name.TabIndex = 32;
            lbl_author_name.Text = "Made By:";
            lbl_author_name.Click += lbl_author_name_Click;
            // 
            // lbl_prep_time
            // 
            lbl_prep_time.AutoSize = true;
            lbl_prep_time.Location = new Point(13, 288);
            lbl_prep_time.Name = "lbl_prep_time";
            lbl_prep_time.Size = new Size(79, 20);
            lbl_prep_time.TabIndex = 31;
            lbl_prep_time.Text = "Prep Time:";
            lbl_prep_time.Click += lbl_prep_time_Click;
            // 
            // lbl_category
            // 
            lbl_category.AutoSize = true;
            lbl_category.Location = new Point(13, 236);
            lbl_category.Name = "lbl_category";
            lbl_category.Size = new Size(72, 20);
            lbl_category.TabIndex = 29;
            lbl_category.Text = "Category:";
            lbl_category.Click += lbl_category_Click;
            // 
            // lbl_difficulty
            // 
            lbl_difficulty.AutoSize = true;
            lbl_difficulty.Location = new Point(13, 262);
            lbl_difficulty.Name = "lbl_difficulty";
            lbl_difficulty.Size = new Size(72, 20);
            lbl_difficulty.TabIndex = 30;
            lbl_difficulty.Text = "Difficulty:";
            lbl_difficulty.Click += lbl_difficulty_Click;
            // 
            // flow_diet_tag
            // 
            flow_diet_tag.Controls.Add(lbl_cuisine);
            flow_diet_tag.Location = new Point(13, 343);
            flow_diet_tag.Name = "flow_diet_tag";
            flow_diet_tag.Size = new Size(271, 67);
            flow_diet_tag.TabIndex = 34;
            // 
            // lbl_cuisine
            // 
            lbl_cuisine.AutoSize = true;
            lbl_cuisine.BackColor = Color.NavajoWhite;
            lbl_cuisine.Location = new Point(3, 0);
            lbl_cuisine.Name = "lbl_cuisine";
            lbl_cuisine.Size = new Size(56, 20);
            lbl_cuisine.TabIndex = 24;
            lbl_cuisine.Text = "Cuisine";
            // 
            // RecipeCardControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(flow_diet_tag);
            Controls.Add(lbl_serving);
            Controls.Add(lbl_author_name);
            Controls.Add(lbl_prep_time);
            Controls.Add(lbl_category);
            Controls.Add(lbl_difficulty);
            Controls.Add(lbl_recipe_name);
            Controls.Add(pbx_recipe_img);
            Name = "RecipeCardControl";
            Size = new Size(300, 420);
            ((System.ComponentModel.ISupportInitialize)pbx_recipe_img).EndInit();
            flow_diet_tag.ResumeLayout(false);
            flow_diet_tag.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void lbl_prep_time_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void lbl_difficulty_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void lbl_category_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void lbl_serving_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private PictureBox pbx_recipe_img;
        private Label lbl_recipe_name;
        private Label lbl_serving;
        private Label lbl_author_name;
        private Label lbl_prep_time;
        private Label lbl_category;
        private Label lbl_difficulty;
        private FlowLayoutPanel flow_diet_tag;
        private Label lbl_cuisine;
    }
}
