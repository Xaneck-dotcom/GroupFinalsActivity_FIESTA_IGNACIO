namespace GroupFinalsActivity_FIESTA_IGNACIO
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            logoutToolStripMenuItem = new ToolStripMenuItem();
            quitToolStripMenuItem = new ToolStripMenuItem();
            settingsToolStripMenuItem = new ToolStripMenuItem();
            manageCategoriesToolStripMenuItem = new ToolStripMenuItem();
            accountSettingsToolStripMenuItem = new ToolStripMenuItem();
            categoriesToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            browseRecipesToolStripMenuItem = new ToolStripMenuItem();
            manageRecipesToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem1 = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            panel1 = new Panel();
            pbx_logo = new PictureBox();
            btn_search_box = new Button();
            txt_search_box = new TextBox();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            flow_recipes_list = new FlowLayoutPanel();
            grp_search = new GroupBox();
            btn_clear_filters = new Button();
            lbl_diet_tag_filter = new Label();
            cm_diet_tag_filter = new ComboBox();
            lbl_difficulty_filter = new Label();
            cmb_difficulty_filter = new ComboBox();
            lbl_meal_type_filter = new Label();
            cmb_meal_type_filter = new ComboBox();
            lbl_cuisine_filter = new Label();
            cmb_cuisine_filter = new ComboBox();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbx_logo).BeginInit();
            statusStrip1.SuspendLayout();
            grp_search.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, settingsToolStripMenuItem, helpToolStripMenuItem, helpToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(1034, 24);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { logoutToolStripMenuItem, quitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(50, 20);
            fileToolStripMenuItem.Text = "Menu";
            // 
            // logoutToolStripMenuItem
            // 
            logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            logoutToolStripMenuItem.Size = new Size(180, 22);
            logoutToolStripMenuItem.Text = "Logout";
            // 
            // quitToolStripMenuItem
            // 
            quitToolStripMenuItem.Name = "quitToolStripMenuItem";
            quitToolStripMenuItem.Size = new Size(180, 22);
            quitToolStripMenuItem.Text = "Exit";
            quitToolStripMenuItem.Click += quitToolStripMenuItem_Click;
            // 
            // settingsToolStripMenuItem
            // 
            settingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { manageCategoriesToolStripMenuItem, accountSettingsToolStripMenuItem, categoriesToolStripMenuItem });
            settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            settingsToolStripMenuItem.Size = new Size(44, 20);
            settingsToolStripMenuItem.Text = "View";
            // 
            // manageCategoriesToolStripMenuItem
            // 
            manageCategoriesToolStripMenuItem.Name = "manageCategoriesToolStripMenuItem";
            manageCategoriesToolStripMenuItem.Size = new Size(180, 22);
            manageCategoriesToolStripMenuItem.Text = "All Recipes";
            // 
            // accountSettingsToolStripMenuItem
            // 
            accountSettingsToolStripMenuItem.Name = "accountSettingsToolStripMenuItem";
            accountSettingsToolStripMenuItem.Size = new Size(180, 22);
            accountSettingsToolStripMenuItem.Text = "Favorites";
            // 
            // categoriesToolStripMenuItem
            // 
            categoriesToolStripMenuItem.Name = "categoriesToolStripMenuItem";
            categoriesToolStripMenuItem.Size = new Size(180, 22);
            categoriesToolStripMenuItem.Text = "Categories";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { browseRecipesToolStripMenuItem, manageRecipesToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(62, 20);
            helpToolStripMenuItem.Text = "Manage";
            helpToolStripMenuItem.Click += helpToolStripMenuItem_Click;
            // 
            // browseRecipesToolStripMenuItem
            // 
            browseRecipesToolStripMenuItem.Name = "browseRecipesToolStripMenuItem";
            browseRecipesToolStripMenuItem.Size = new Size(206, 22);
            browseRecipesToolStripMenuItem.Text = "Browse Database Recipes";
            // 
            // manageRecipesToolStripMenuItem
            // 
            manageRecipesToolStripMenuItem.Name = "manageRecipesToolStripMenuItem";
            manageRecipesToolStripMenuItem.Size = new Size(206, 22);
            manageRecipesToolStripMenuItem.Text = "Manage Recipes";
            // 
            // helpToolStripMenuItem1
            // 
            helpToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem1.Name = "helpToolStripMenuItem1";
            helpToolStripMenuItem1.Size = new Size(44, 20);
            helpToolStripMenuItem1.Text = "Help";
            helpToolStripMenuItem1.Click += helpToolStripMenuItem1_Click;
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(180, 22);
            aboutToolStripMenuItem.Text = "About";
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightCoral;
            panel1.Controls.Add(pbx_logo);
            panel1.Location = new Point(0, 23);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1034, 40);
            panel1.TabIndex = 8;
            // 
            // pbx_logo
            // 
            pbx_logo.Image = Properties.Resources.recipe_manager_logo;
            pbx_logo.Location = new Point(0, 0);
            pbx_logo.Margin = new Padding(3, 2, 3, 2);
            pbx_logo.Name = "pbx_logo";
            pbx_logo.Size = new Size(330, 40);
            pbx_logo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbx_logo.TabIndex = 30;
            pbx_logo.TabStop = false;
            pbx_logo.Click += pbx_logo_Click;
            // 
            // btn_search_box
            // 
            btn_search_box.Location = new Point(75, 44);
            btn_search_box.Margin = new Padding(3, 2, 3, 2);
            btn_search_box.Name = "btn_search_box";
            btn_search_box.Size = new Size(83, 22);
            btn_search_box.TabIndex = 13;
            btn_search_box.Text = "Search";
            btn_search_box.UseVisualStyleBackColor = true;
            // 
            // txt_search_box
            // 
            txt_search_box.Location = new Point(5, 20);
            txt_search_box.Margin = new Padding(3, 2, 3, 2);
            txt_search_box.Name = "txt_search_box";
            txt_search_box.Size = new Size(225, 23);
            txt_search_box.TabIndex = 12;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripStatusLabel2 });
            statusStrip1.Location = new Point(0, 415);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 12, 0);
            statusStrip1.Size = new Size(1034, 22);
            statusStrip1.TabIndex = 10;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(101, 17);
            toolStripStatusLabel1.Text = "User Status: Guest";
            toolStripStatusLabel1.Click += toolStripStatusLabel1_Click;
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(42, 17);
            toolStripStatusLabel2.Text = "Search";
            // 
            // flow_recipes_list
            // 
            flow_recipes_list.AutoScroll = true;
            flow_recipes_list.Location = new Point(251, 75);
            flow_recipes_list.Margin = new Padding(3, 2, 3, 2);
            flow_recipes_list.Name = "flow_recipes_list";
            flow_recipes_list.Size = new Size(773, 336);
            flow_recipes_list.TabIndex = 11;
            flow_recipes_list.WrapContents = false;
            // 
            // grp_search
            // 
            grp_search.Controls.Add(btn_clear_filters);
            grp_search.Controls.Add(lbl_diet_tag_filter);
            grp_search.Controls.Add(cm_diet_tag_filter);
            grp_search.Controls.Add(lbl_difficulty_filter);
            grp_search.Controls.Add(cmb_difficulty_filter);
            grp_search.Controls.Add(lbl_meal_type_filter);
            grp_search.Controls.Add(cmb_meal_type_filter);
            grp_search.Controls.Add(lbl_cuisine_filter);
            grp_search.Controls.Add(cmb_cuisine_filter);
            grp_search.Controls.Add(btn_search_box);
            grp_search.Controls.Add(txt_search_box);
            grp_search.Location = new Point(10, 68);
            grp_search.Margin = new Padding(3, 2, 3, 2);
            grp_search.Name = "grp_search";
            grp_search.Padding = new Padding(3, 2, 3, 2);
            grp_search.Size = new Size(235, 344);
            grp_search.TabIndex = 12;
            grp_search.TabStop = false;
            grp_search.Text = "Search";
            // 
            // btn_clear_filters
            // 
            btn_clear_filters.Location = new Point(63, 302);
            btn_clear_filters.Margin = new Padding(3, 2, 3, 2);
            btn_clear_filters.Name = "btn_clear_filters";
            btn_clear_filters.Size = new Size(116, 22);
            btn_clear_filters.TabIndex = 22;
            btn_clear_filters.Text = "Clear Filters";
            btn_clear_filters.UseVisualStyleBackColor = true;
            // 
            // lbl_diet_tag_filter
            // 
            lbl_diet_tag_filter.AutoSize = true;
            lbl_diet_tag_filter.Location = new Point(5, 241);
            lbl_diet_tag_filter.Name = "lbl_diet_tag_filter";
            lbl_diet_tag_filter.Size = new Size(79, 15);
            lbl_diet_tag_filter.TabIndex = 21;
            lbl_diet_tag_filter.Text = "Dietary Tag/s:";
            // 
            // cm_diet_tag_filter
            // 
            cm_diet_tag_filter.DropDownStyle = ComboBoxStyle.DropDownList;
            cm_diet_tag_filter.FormattingEnabled = true;
            cm_diet_tag_filter.Location = new Point(5, 265);
            cm_diet_tag_filter.Margin = new Padding(3, 2, 3, 2);
            cm_diet_tag_filter.Name = "cm_diet_tag_filter";
            cm_diet_tag_filter.Size = new Size(133, 23);
            cm_diet_tag_filter.TabIndex = 20;
            // 
            // lbl_difficulty_filter
            // 
            lbl_difficulty_filter.AutoSize = true;
            lbl_difficulty_filter.Location = new Point(5, 187);
            lbl_difficulty_filter.Name = "lbl_difficulty_filter";
            lbl_difficulty_filter.Size = new Size(58, 15);
            lbl_difficulty_filter.TabIndex = 19;
            lbl_difficulty_filter.Text = "Difficulty:";
            // 
            // cmb_difficulty_filter
            // 
            cmb_difficulty_filter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_difficulty_filter.FormattingEnabled = true;
            cmb_difficulty_filter.Location = new Point(5, 211);
            cmb_difficulty_filter.Margin = new Padding(3, 2, 3, 2);
            cmb_difficulty_filter.Name = "cmb_difficulty_filter";
            cmb_difficulty_filter.Size = new Size(133, 23);
            cmb_difficulty_filter.TabIndex = 18;
            // 
            // lbl_meal_type_filter
            // 
            lbl_meal_type_filter.AutoSize = true;
            lbl_meal_type_filter.Location = new Point(5, 130);
            lbl_meal_type_filter.Name = "lbl_meal_type_filter";
            lbl_meal_type_filter.Size = new Size(64, 15);
            lbl_meal_type_filter.TabIndex = 17;
            lbl_meal_type_filter.Text = "Meal Type:";
            // 
            // cmb_meal_type_filter
            // 
            cmb_meal_type_filter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_meal_type_filter.FormattingEnabled = true;
            cmb_meal_type_filter.Location = new Point(5, 154);
            cmb_meal_type_filter.Margin = new Padding(3, 2, 3, 2);
            cmb_meal_type_filter.Name = "cmb_meal_type_filter";
            cmb_meal_type_filter.Size = new Size(133, 23);
            cmb_meal_type_filter.TabIndex = 16;
            // 
            // lbl_cuisine_filter
            // 
            lbl_cuisine_filter.AutoSize = true;
            lbl_cuisine_filter.Location = new Point(5, 74);
            lbl_cuisine_filter.Name = "lbl_cuisine_filter";
            lbl_cuisine_filter.Size = new Size(49, 15);
            lbl_cuisine_filter.TabIndex = 15;
            lbl_cuisine_filter.Text = "Cuisine:";
            // 
            // cmb_cuisine_filter
            // 
            cmb_cuisine_filter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_cuisine_filter.FormattingEnabled = true;
            cmb_cuisine_filter.Location = new Point(5, 98);
            cmb_cuisine_filter.Margin = new Padding(3, 2, 3, 2);
            cmb_cuisine_filter.Name = "cmb_cuisine_filter";
            cmb_cuisine_filter.Size = new Size(133, 23);
            cmb_cuisine_filter.TabIndex = 14;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1034, 437);
            Controls.Add(grp_search);
            Controls.Add(flow_recipes_list);
            Controls.Add(statusStrip1);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Recipe Manager";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbx_logo).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            grp_search.ResumeLayout(false);
            grp_search.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private Panel panel1;
        private ToolStripMenuItem helpToolStripMenuItem1;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private StatusStrip statusStrip1;
        private FlowLayoutPanel flow_recipes_list;
        private TextBox txt_search_box;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private GroupBox grp_search;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private Button btn_search_box;
        private ToolStripMenuItem quitToolStripMenuItem;
        private ToolStripMenuItem logoutToolStripMenuItem;
        private ToolStripMenuItem manageCategoriesToolStripMenuItem;
        private ToolStripMenuItem accountSettingsToolStripMenuItem;
        private ToolStripMenuItem browseRecipesToolStripMenuItem;
        private ToolStripMenuItem manageRecipesToolStripMenuItem;
        private ToolStripMenuItem categoriesToolStripMenuItem;
        private ComboBox cmb_cuisine_filter;
        private Label lbl_diet_tag_filter;
        private ComboBox cm_diet_tag_filter;
        private Label lbl_difficulty_filter;
        private ComboBox cmb_difficulty_filter;
        private Label lbl_meal_type_filter;
        private ComboBox cmb_meal_type_filter;
        private Label lbl_cuisine_filter;
        private Button btn_clear_filters;
        private PictureBox pbx_logo;
    }
}
