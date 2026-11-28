namespace GroupFinalsActivity_FIESTA_IGNACIO
{
    partial class RecipeEditorForm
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
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            menuStrip1 = new MenuStrip();
            helpToolStripMenuItem = new ToolStripMenuItem();
            browseRecipesToolStripMenuItem = new ToolStripMenuItem();
            addRecipesToolStripMenuItem = new ToolStripMenuItem();
            manageRecipesToolStripMenuItem = new ToolStripMenuItem();
            fileToolStripMenuItem = new ToolStripMenuItem();
            logoutToolStripMenuItem = new ToolStripMenuItem();
            quitToolStripMenuItem = new ToolStripMenuItem();
            settingsToolStripMenuItem = new ToolStripMenuItem();
            manageCategoriesToolStripMenuItem = new ToolStripMenuItem();
            accountSettingsToolStripMenuItem = new ToolStripMenuItem();
            categoriesToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem1 = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            grp_pic_form = new GroupBox();
            pbx_recipe_pic = new PictureBox();
            btn_remove_pic = new Button();
            btn_browse_pic = new Button();
            grp_recipe_form = new GroupBox();
            txt_prep_time = new TextBox();
            txt_author_name = new TextBox();
            lbl_serving = new Label();
            lst_serving = new ListBox();
            lbl_author_name = new Label();
            lbl_prep_time = new Label();
            lbl_difficulty = new Label();
            lbl_category = new Label();
            lbl_cuisine = new Label();
            lbl_recipe_name = new Label();
            cmb_difficulty = new ComboBox();
            cmb_category = new ComboBox();
            cmb_cuisine = new ComboBox();
            txt_recipe_name = new TextBox();
            grp_instruction_form = new GroupBox();
            textBox3 = new TextBox();
            grp_ingredient_form = new GroupBox();
            textBox2 = new TextBox();
            statusStrip1 = new StatusStrip();
            btn_save = new Button();
            btn_remove = new Button();
            btn_cancel = new Button();
            grp_diet_tag_form = new GroupBox();
            chk_low_carb = new CheckBox();
            chk_dairy_free = new CheckBox();
            chk_low_sodium = new CheckBox();
            chk_gluten_free = new CheckBox();
            chk_vegan = new CheckBox();
            chk_vegetarian = new CheckBox();
            error_check = new ErrorProvider(components);
            pbx_logo = new PictureBox();
            panel1.SuspendLayout();
            menuStrip1.SuspendLayout();
            grp_pic_form.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbx_recipe_pic).BeginInit();
            grp_recipe_form.SuspendLayout();
            grp_instruction_form.SuspendLayout();
            grp_ingredient_form.SuspendLayout();
            grp_diet_tag_form.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)error_check).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbx_logo).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightCoral;
            panel1.Controls.Add(pbx_logo);
            panel1.Location = new Point(0, 31);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 53);
            panel1.TabIndex = 10;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { helpToolStripMenuItem, fileToolStripMenuItem, settingsToolStripMenuItem, helpToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 9;
            menuStrip1.Text = "menuStrip1";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { browseRecipesToolStripMenuItem, addRecipesToolStripMenuItem, manageRecipesToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(74, 24);
            helpToolStripMenuItem.Text = "Recipes";
            // 
            // browseRecipesToolStripMenuItem
            // 
            browseRecipesToolStripMenuItem.Name = "browseRecipesToolStripMenuItem";
            browseRecipesToolStripMenuItem.Size = new Size(201, 26);
            browseRecipesToolStripMenuItem.Text = "Browse Recipes";
            // 
            // addRecipesToolStripMenuItem
            // 
            addRecipesToolStripMenuItem.Name = "addRecipesToolStripMenuItem";
            addRecipesToolStripMenuItem.Size = new Size(201, 26);
            addRecipesToolStripMenuItem.Text = "Add Recipes";
            // 
            // manageRecipesToolStripMenuItem
            // 
            manageRecipesToolStripMenuItem.Name = "manageRecipesToolStripMenuItem";
            manageRecipesToolStripMenuItem.Size = new Size(201, 26);
            manageRecipesToolStripMenuItem.Text = "Manage Recipes";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { logoutToolStripMenuItem, quitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(46, 24);
            fileToolStripMenuItem.Text = "File";
            // 
            // logoutToolStripMenuItem
            // 
            logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            logoutToolStripMenuItem.Size = new Size(139, 26);
            logoutToolStripMenuItem.Text = "Logout";
            // 
            // quitToolStripMenuItem
            // 
            quitToolStripMenuItem.Name = "quitToolStripMenuItem";
            quitToolStripMenuItem.Size = new Size(139, 26);
            quitToolStripMenuItem.Text = "Exit";
            // 
            // settingsToolStripMenuItem
            // 
            settingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { manageCategoriesToolStripMenuItem, accountSettingsToolStripMenuItem, categoriesToolStripMenuItem });
            settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            settingsToolStripMenuItem.Size = new Size(55, 24);
            settingsToolStripMenuItem.Text = "View";
            // 
            // manageCategoriesToolStripMenuItem
            // 
            manageCategoriesToolStripMenuItem.Name = "manageCategoriesToolStripMenuItem";
            manageCategoriesToolStripMenuItem.Size = new Size(165, 26);
            manageCategoriesToolStripMenuItem.Text = "All Recipes";
            // 
            // accountSettingsToolStripMenuItem
            // 
            accountSettingsToolStripMenuItem.Name = "accountSettingsToolStripMenuItem";
            accountSettingsToolStripMenuItem.Size = new Size(165, 26);
            accountSettingsToolStripMenuItem.Text = "Favorites";
            // 
            // categoriesToolStripMenuItem
            // 
            categoriesToolStripMenuItem.Name = "categoriesToolStripMenuItem";
            categoriesToolStripMenuItem.Size = new Size(165, 26);
            categoriesToolStripMenuItem.Text = "Categories";
            // 
            // helpToolStripMenuItem1
            // 
            helpToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem1.Name = "helpToolStripMenuItem1";
            helpToolStripMenuItem1.Size = new Size(55, 24);
            helpToolStripMenuItem1.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(133, 26);
            aboutToolStripMenuItem.Text = "About";
            // 
            // grp_pic_form
            // 
            grp_pic_form.Controls.Add(pbx_recipe_pic);
            grp_pic_form.Controls.Add(btn_remove_pic);
            grp_pic_form.Controls.Add(btn_browse_pic);
            grp_pic_form.Location = new Point(12, 91);
            grp_pic_form.Name = "grp_pic_form";
            grp_pic_form.Size = new Size(221, 211);
            grp_pic_form.TabIndex = 11;
            grp_pic_form.TabStop = false;
            grp_pic_form.Text = "Picture";
            // 
            // pbx_recipe_pic
            // 
            pbx_recipe_pic.BackColor = SystemColors.ControlDarkDark;
            pbx_recipe_pic.Location = new Point(29, 29);
            pbx_recipe_pic.Name = "pbx_recipe_pic";
            pbx_recipe_pic.Size = new Size(160, 90);
            pbx_recipe_pic.SizeMode = PictureBoxSizeMode.StretchImage;
            pbx_recipe_pic.TabIndex = 2;
            pbx_recipe_pic.TabStop = false;
            // 
            // btn_remove_pic
            // 
            btn_remove_pic.Location = new Point(42, 165);
            btn_remove_pic.Name = "btn_remove_pic";
            btn_remove_pic.Size = new Size(135, 29);
            btn_remove_pic.TabIndex = 1;
            btn_remove_pic.Text = "Remove";
            btn_remove_pic.UseVisualStyleBackColor = true;
            btn_remove_pic.Click += btn_remove_pic_Click;
            // 
            // btn_browse_pic
            // 
            btn_browse_pic.Location = new Point(42, 130);
            btn_browse_pic.Name = "btn_browse_pic";
            btn_browse_pic.Size = new Size(135, 29);
            btn_browse_pic.TabIndex = 0;
            btn_browse_pic.Text = "Browse";
            btn_browse_pic.UseVisualStyleBackColor = true;
            btn_browse_pic.Click += btn_browse_pic_Click;
            // 
            // grp_recipe_form
            // 
            grp_recipe_form.Controls.Add(txt_prep_time);
            grp_recipe_form.Controls.Add(txt_author_name);
            grp_recipe_form.Controls.Add(lbl_serving);
            grp_recipe_form.Controls.Add(lst_serving);
            grp_recipe_form.Controls.Add(lbl_author_name);
            grp_recipe_form.Controls.Add(lbl_prep_time);
            grp_recipe_form.Controls.Add(lbl_difficulty);
            grp_recipe_form.Controls.Add(lbl_category);
            grp_recipe_form.Controls.Add(lbl_cuisine);
            grp_recipe_form.Controls.Add(lbl_recipe_name);
            grp_recipe_form.Controls.Add(cmb_difficulty);
            grp_recipe_form.Controls.Add(cmb_category);
            grp_recipe_form.Controls.Add(cmb_cuisine);
            grp_recipe_form.Controls.Add(txt_recipe_name);
            grp_recipe_form.Location = new Point(239, 91);
            grp_recipe_form.Name = "grp_recipe_form";
            grp_recipe_form.Size = new Size(549, 211);
            grp_recipe_form.TabIndex = 12;
            grp_recipe_form.TabStop = false;
            grp_recipe_form.Text = "Recipe";
            // 
            // txt_prep_time
            // 
            txt_prep_time.Location = new Point(417, 166);
            txt_prep_time.Name = "txt_prep_time";
            txt_prep_time.Size = new Size(89, 27);
            txt_prep_time.TabIndex = 16;
            txt_prep_time.Text = "0";
            // 
            // txt_author_name
            // 
            txt_author_name.Location = new Point(89, 70);
            txt_author_name.Name = "txt_author_name";
            txt_author_name.Size = new Size(174, 27);
            txt_author_name.TabIndex = 15;
            // 
            // lbl_serving
            // 
            lbl_serving.AutoSize = true;
            lbl_serving.Location = new Point(292, 120);
            lbl_serving.Name = "lbl_serving";
            lbl_serving.Size = new Size(73, 20);
            lbl_serving.TabIndex = 14;
            lbl_serving.Text = "Serving/s:";
            // 
            // lst_serving
            // 
            lst_serving.FormattingEnabled = true;
            lst_serving.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20" });
            lst_serving.Location = new Point(371, 120);
            lst_serving.Name = "lst_serving";
            lst_serving.Size = new Size(135, 24);
            lst_serving.TabIndex = 13;
            lst_serving.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // lbl_author_name
            // 
            lbl_author_name.AutoSize = true;
            lbl_author_name.Location = new Point(13, 73);
            lbl_author_name.Name = "lbl_author_name";
            lbl_author_name.Size = new Size(70, 20);
            lbl_author_name.TabIndex = 12;
            lbl_author_name.Text = "Made By:";
            // 
            // lbl_prep_time
            // 
            lbl_prep_time.AutoSize = true;
            lbl_prep_time.Location = new Point(281, 169);
            lbl_prep_time.Name = "lbl_prep_time";
            lbl_prep_time.Size = new Size(130, 20);
            lbl_prep_time.TabIndex = 11;
            lbl_prep_time.Text = "Prep Time (min/s):";
            // 
            // lbl_difficulty
            // 
            lbl_difficulty.AutoSize = true;
            lbl_difficulty.Location = new Point(11, 166);
            lbl_difficulty.Name = "lbl_difficulty";
            lbl_difficulty.Size = new Size(72, 20);
            lbl_difficulty.TabIndex = 7;
            lbl_difficulty.Text = "Difficulty:";
            // 
            // lbl_category
            // 
            lbl_category.AutoSize = true;
            lbl_category.Location = new Point(11, 120);
            lbl_category.Name = "lbl_category";
            lbl_category.Size = new Size(72, 20);
            lbl_category.TabIndex = 6;
            lbl_category.Text = "Category:";
            // 
            // lbl_cuisine
            // 
            lbl_cuisine.AutoSize = true;
            lbl_cuisine.Location = new Point(303, 72);
            lbl_cuisine.Name = "lbl_cuisine";
            lbl_cuisine.Size = new Size(59, 20);
            lbl_cuisine.TabIndex = 5;
            lbl_cuisine.Text = "Cuisine:";
            // 
            // lbl_recipe_name
            // 
            lbl_recipe_name.AutoSize = true;
            lbl_recipe_name.Location = new Point(7, 29);
            lbl_recipe_name.Name = "lbl_recipe_name";
            lbl_recipe_name.Size = new Size(101, 20);
            lbl_recipe_name.TabIndex = 4;
            lbl_recipe_name.Text = "Recipe Name:";
            // 
            // cmb_difficulty
            // 
            cmb_difficulty.FormattingEnabled = true;
            cmb_difficulty.Items.AddRange(new object[] { "Easy", "Medium", "Hard" });
            cmb_difficulty.Location = new Point(89, 163);
            cmb_difficulty.Name = "cmb_difficulty";
            cmb_difficulty.Size = new Size(151, 28);
            cmb_difficulty.TabIndex = 3;
            // 
            // cmb_category
            // 
            cmb_category.FormattingEnabled = true;
            cmb_category.Items.AddRange(new object[] { "Breakfast", "Lunch", "Dinner", "Snack", "Other" });
            cmb_category.Location = new Point(89, 117);
            cmb_category.Name = "cmb_category";
            cmb_category.Size = new Size(151, 28);
            cmb_category.TabIndex = 2;
            // 
            // cmb_cuisine
            // 
            cmb_cuisine.FormattingEnabled = true;
            cmb_cuisine.Items.AddRange(new object[] { "American", "Filipino", "Mexican", "Spanish", "French", "Italian", "Greek", "Thai", "Mediterranean", "Middle Eastern", "Japanese", "Chinese", "Korean" });
            cmb_cuisine.Location = new Point(368, 69);
            cmb_cuisine.Name = "cmb_cuisine";
            cmb_cuisine.Size = new Size(138, 28);
            cmb_cuisine.TabIndex = 1;
            // 
            // txt_recipe_name
            // 
            txt_recipe_name.Location = new Point(114, 26);
            txt_recipe_name.Name = "txt_recipe_name";
            txt_recipe_name.Size = new Size(392, 27);
            txt_recipe_name.TabIndex = 0;
            // 
            // grp_instruction_form
            // 
            grp_instruction_form.Controls.Add(textBox3);
            grp_instruction_form.Location = new Point(403, 376);
            grp_instruction_form.Name = "grp_instruction_form";
            grp_instruction_form.Size = new Size(385, 253);
            grp_instruction_form.TabIndex = 14;
            grp_instruction_form.TabStop = false;
            grp_instruction_form.Text = "Instructions";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(22, 26);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.ScrollBars = ScrollBars.Vertical;
            textBox3.Size = new Size(347, 204);
            textBox3.TabIndex = 1;
            // 
            // grp_ingredient_form
            // 
            grp_ingredient_form.Controls.Add(textBox2);
            grp_ingredient_form.Location = new Point(12, 376);
            grp_ingredient_form.Name = "grp_ingredient_form";
            grp_ingredient_form.Size = new Size(385, 253);
            grp_ingredient_form.TabIndex = 15;
            grp_ingredient_form.TabStop = false;
            grp_ingredient_form.Text = "Ingredients";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(18, 26);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.ScrollBars = ScrollBars.Vertical;
            textBox2.Size = new Size(347, 204);
            textBox2.TabIndex = 0;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Location = new Point(0, 671);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 17;
            statusStrip1.Text = "statusStrip1";
            // 
            // btn_save
            // 
            btn_save.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_save.Location = new Point(644, 635);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(144, 29);
            btn_save.TabIndex = 18;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_Click;
            // 
            // btn_remove
            // 
            btn_remove.Location = new Point(344, 635);
            btn_remove.Name = "btn_remove";
            btn_remove.Size = new Size(144, 29);
            btn_remove.TabIndex = 19;
            btn_remove.Text = "Remove";
            btn_remove.UseVisualStyleBackColor = true;
            btn_remove.Click += btn_remove_Click;
            // 
            // btn_cancel
            // 
            btn_cancel.Location = new Point(494, 635);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(144, 29);
            btn_cancel.TabIndex = 20;
            btn_cancel.Text = "Cancel";
            btn_cancel.UseVisualStyleBackColor = true;
            btn_cancel.Click += btn_cancel_Click;
            // 
            // grp_diet_tag_form
            // 
            grp_diet_tag_form.Controls.Add(chk_low_carb);
            grp_diet_tag_form.Controls.Add(chk_dairy_free);
            grp_diet_tag_form.Controls.Add(chk_low_sodium);
            grp_diet_tag_form.Controls.Add(chk_gluten_free);
            grp_diet_tag_form.Controls.Add(chk_vegan);
            grp_diet_tag_form.Controls.Add(chk_vegetarian);
            grp_diet_tag_form.Location = new Point(12, 308);
            grp_diet_tag_form.Name = "grp_diet_tag_form";
            grp_diet_tag_form.Size = new Size(776, 62);
            grp_diet_tag_form.TabIndex = 21;
            grp_diet_tag_form.TabStop = false;
            grp_diet_tag_form.Text = "Dietary Tags";
            // 
            // chk_low_carb
            // 
            chk_low_carb.AutoSize = true;
            chk_low_carb.Location = new Point(359, 26);
            chk_low_carb.Name = "chk_low_carb";
            chk_low_carb.Size = new Size(93, 24);
            chk_low_carb.TabIndex = 8;
            chk_low_carb.Text = "Low Carb";
            chk_low_carb.UseVisualStyleBackColor = true;
            // 
            // chk_dairy_free
            // 
            chk_dairy_free.AutoSize = true;
            chk_dairy_free.Location = new Point(253, 26);
            chk_dairy_free.Name = "chk_dairy_free";
            chk_dairy_free.Size = new Size(100, 24);
            chk_dairy_free.TabIndex = 7;
            chk_dairy_free.Text = "Dairy-Free";
            chk_dairy_free.UseVisualStyleBackColor = true;
            // 
            // chk_low_sodium
            // 
            chk_low_sodium.AutoSize = true;
            chk_low_sodium.BackColor = SystemColors.Control;
            chk_low_sodium.ForeColor = SystemColors.ControlText;
            chk_low_sodium.Location = new Point(582, 26);
            chk_low_sodium.Name = "chk_low_sodium";
            chk_low_sodium.Size = new Size(113, 24);
            chk_low_sodium.TabIndex = 6;
            chk_low_sodium.Text = "Low Sodium";
            chk_low_sodium.UseVisualStyleBackColor = false;
            // 
            // chk_gluten_free
            // 
            chk_gluten_free.AutoSize = true;
            chk_gluten_free.Location = new Point(468, 26);
            chk_gluten_free.Name = "chk_gluten_free";
            chk_gluten_free.Size = new Size(108, 24);
            chk_gluten_free.TabIndex = 5;
            chk_gluten_free.Text = "Gluten-Free";
            chk_gluten_free.UseVisualStyleBackColor = true;
            // 
            // chk_vegan
            // 
            chk_vegan.AutoSize = true;
            chk_vegan.Location = new Point(183, 26);
            chk_vegan.Name = "chk_vegan";
            chk_vegan.Size = new Size(72, 24);
            chk_vegan.TabIndex = 2;
            chk_vegan.Text = "Vegan";
            chk_vegan.UseVisualStyleBackColor = true;
            // 
            // chk_vegetarian
            // 
            chk_vegetarian.AutoSize = true;
            chk_vegetarian.Location = new Point(75, 26);
            chk_vegetarian.Name = "chk_vegetarian";
            chk_vegetarian.Size = new Size(102, 24);
            chk_vegetarian.TabIndex = 1;
            chk_vegetarian.Text = "Vegetarian";
            chk_vegetarian.UseVisualStyleBackColor = true;
            // 
            // error_check
            // 
            error_check.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            error_check.ContainerControl = this;
            // 
            // pbx_logo
            // 
            pbx_logo.Image = Properties.Resources.recipe_manager_logo;
            pbx_logo.Location = new Point(0, 0);
            pbx_logo.Name = "pbx_logo";
            pbx_logo.Size = new Size(377, 54);
            pbx_logo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbx_logo.TabIndex = 0;
            pbx_logo.TabStop = false;
            // 
            // RecipeEditorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 693);
            Controls.Add(grp_diet_tag_form);
            Controls.Add(btn_cancel);
            Controls.Add(btn_save);
            Controls.Add(btn_remove);
            Controls.Add(statusStrip1);
            Controls.Add(grp_ingredient_form);
            Controls.Add(grp_instruction_form);
            Controls.Add(grp_recipe_form);
            Controls.Add(grp_pic_form);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "RecipeEditorForm";
            Text = "Recipe Editor";
            panel1.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            grp_pic_form.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbx_recipe_pic).EndInit();
            grp_recipe_form.ResumeLayout(false);
            grp_recipe_form.PerformLayout();
            grp_instruction_form.ResumeLayout(false);
            grp_instruction_form.PerformLayout();
            grp_ingredient_form.ResumeLayout(false);
            grp_ingredient_form.PerformLayout();
            grp_diet_tag_form.ResumeLayout(false);
            grp_diet_tag_form.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)error_check).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbx_logo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem logoutToolStripMenuItem;
        private ToolStripMenuItem quitToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem browseRecipesToolStripMenuItem;
        private ToolStripMenuItem addRecipesToolStripMenuItem;
        private ToolStripMenuItem manageRecipesToolStripMenuItem;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStripMenuItem manageCategoriesToolStripMenuItem;
        private ToolStripMenuItem accountSettingsToolStripMenuItem;
        private ToolStripMenuItem categoriesToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem1;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private GroupBox grp_pic_form;
        private GroupBox grp_recipe_form;
        private GroupBox grp_instruction_form;
        private GroupBox grp_ingredient_form;
        private StatusStrip statusStrip1;
        private Button btn_remove_pic;
        private Button btn_browse_pic;
        private TextBox txt_recipe_name;
        private PictureBox pbx_recipe_pic;
        private ComboBox cmb_difficulty;
        private ComboBox cmb_category;
        private ComboBox cmb_cuisine;
        private Label lbl_recipe_name;
        private Label lbl_difficulty;
        private Label lbl_category;
        private Label lbl_cuisine;
        private TextBox textBox3;
        private TextBox textBox2;
        private Button btn_save;
        private Button btn_remove;
        private Button btn_cancel;
        private Label lbl_author_name;
        private Label lbl_prep_time;
        private Label lbl_serving;
        private ListBox lst_serving;
        private GroupBox grp_diet_tag_form;
        private CheckBox checkBox7;
        private CheckBox chk_low_sodium;
        private CheckBox chk_gluten_free;
        private CheckBox checkBox4;
        private CheckBox checkBox3;
        private CheckBox chk_vegan;
        private CheckBox chk_vegetarian;
        private TextBox txt_author_name;
        private TextBox txt_prep_time;
        private CheckBox chk_low_carb;
        private CheckBox chk_dairy_free;
        private ErrorProvider error_check;
        private PictureBox pbx_logo;
    }
}